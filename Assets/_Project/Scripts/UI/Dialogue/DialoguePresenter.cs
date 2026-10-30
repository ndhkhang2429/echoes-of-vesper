using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Narrative;
using UnityEngine;

namespace EchoGame.UI.Dialogue
{
    /// <summary>
    /// Presenter of the dialogue box (MVP). Opens on EVT_DialogueRequested (ARC terminal, level intro),
    /// types each line out letter by letter with short pauses after punctuation, and steps through the
    /// lines with the Dialogue input map (E / Space / Enter: first press shows the whole line, next
    /// press goes on). Raises EVT_DialogueToggled so LevelManager pauses the level while it is open.
    /// Runs on unscaled time because the level is paused. Never changes gameplay itself.
    /// </summary>
    public class DialoguePresenter : MonoBehaviour
    {
        // Typing speed when a line has no speaker.
        private const float DefaultCharactersPerSecond = 40f;
        // Longest frame step the typewriter accepts, so a hitch does not dump half a line at once.
        private const float MaxFrameStep = 0.1f;
        private const int MaxBodyLines = 3;

        [Header("References")]
        [SerializeField] private DialogueView _view;
        [SerializeField] private InputReaderSO _inputReader;

        [Header("Listening to")]
        [SerializeField] private DialogueEventChannelSO _dialogueRequested;

        [Header("Broadcasting on")]
        [Tooltip("True when the box opens, false the frame after it closes. LevelManager pauses on it.")]
        [SerializeField] private BoolEventChannelSO _dialogueToggled;

        [Header("Feel")]
        [Tooltip("Seconds between a line appearing and its first letter.")]
        [SerializeField, Min(0f)] private float _lineStartDelay = 0.1f;
        [Tooltip("Portrait frames per second while a line types.")]
        [SerializeField, Min(1f)] private float _portraitFramesPerSecond = 8f;
        [Tooltip("Optional. Played when the box opens.")]
        [SerializeField] private AudioCueSO _openCue;

        private IAudioService _audio;
        private DialogueSO _dialogue;
        private SpeakerSO _speaker;
        private int _lineIndex;
        private int _characterCount;
        private int _visibleCount;
        private int _voicedCount;
        private float _nextLetterTimer;
        private bool _isOpen;
        private bool _isResumePending;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_view == null || _inputReader == null || _dialogueRequested == null || _dialogueToggled == null)
            {
                Debug.LogError($"{nameof(DialoguePresenter)} needs the View, the Input Reader, EVT_DialogueRequested and EVT_DialogueToggled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off, then the box is silent.
            ServiceLocator.TryGet(out _audio);
            _dialogueRequested.OnRaised += HandleDialogueRequested;
            _inputReader.OnAdvanceDialoguePressed += HandleAdvancePressed;
        }

        private void OnDisable()
        {
            _dialogueRequested.OnRaised -= HandleDialogueRequested;
            _inputReader.OnAdvanceDialoguePressed -= HandleAdvancePressed;
            if (_isOpen)
            {
                // The level is going away; LevelManager restores the time scale itself.
                _inputReader.DisableDialogueInput();
                _isOpen = false;
            }

            _isResumePending = false;
        }

        private void Update()
        {
            if (_isResumePending)
            {
                // One frame after closing: the key press that closed the box has been fully handled,
                // so turning gameplay input back on cannot make Wren jump or press E with it.
                _isResumePending = false;
                _dialogueToggled.Raise(false);
                return;
            }

            if (!_isOpen || _visibleCount >= _characterCount)
            {
                return;
            }

            TypeLetters(Mathf.Min(Time.unscaledDeltaTime, MaxFrameStep));
            UpdatePortrait();
        }

        private void HandleDialogueRequested(DialogueSO dialogue)
        {
            if (dialogue == null || dialogue.LineCount == 0)
            {
                return;
            }

            if (_isOpen || _isResumePending)
            {
                Debug.LogWarning($"{nameof(DialoguePresenter)}: {dialogue.name} asked to open while another dialogue is showing; ignored.", this);
                return;
            }

            _dialogue = dialogue;
            _isOpen = true;
            // Pause first: gameplay input goes off before the dialogue map comes on.
            _dialogueToggled.Raise(true);
            _inputReader.EnableDialogueInput();
            _view.Show();
            PlayCue(_openCue);
            ShowLine(0);
        }

        private void HandleAdvancePressed()
        {
            if (!_isOpen)
            {
                return;
            }

            // First press while typing: show the whole line at once.
            if (_visibleCount < _characterCount)
            {
                _visibleCount = _characterCount;
                _view.SetVisibleCharacters(_visibleCount);
                FinishLine();
                return;
            }

            if (_lineIndex + 1 < _dialogue.LineCount)
            {
                ShowLine(_lineIndex + 1);
            }
            else
            {
                Close();
            }
        }

        private void ShowLine(int index)
        {
            _lineIndex = index;
            DialogueLine line = _dialogue.GetLine(index);
            _speaker = line.Speaker;
            if (_speaker != null)
            {
                _view.SetSpeaker(_speaker.DisplayName, _speaker.NameColor, _speaker.HasPortrait);
            }
            else
            {
                _view.SetSpeaker(string.Empty, Color.white, false);
            }

            _characterCount = _view.SetBody(line.Text);
            if (_view.BodyLineCount > MaxBodyLines)
            {
                Debug.LogWarning($"{_dialogue.name}: line {index + 1} wraps to {_view.BodyLineCount} lines; the box shows {MaxBodyLines}. Split it.", _dialogue);
            }

            _visibleCount = 0;
            _voicedCount = 0;
            _nextLetterTimer = _lineStartDelay;
            _view.SetNextMark(false);
            UpdatePortrait();
            if (_characterCount == 0)
            {
                FinishLine();
            }
        }

        private void TypeLetters(float deltaTime)
        {
            float charactersPerSecond = _speaker != null ? _speaker.CharactersPerSecond : DefaultCharactersPerSecond;
            _nextLetterTimer -= deltaTime;
            while (_nextLetterTimer <= 0f && _visibleCount < _characterCount)
            {
                char current = _view.GetBodyCharacter(_visibleCount);
                _visibleCount++;
                char next = _visibleCount < _characterCount ? _view.GetBodyCharacter(_visibleCount) : '\0';
                _nextLetterTimer += DialogueMath.DelayAfter(current, next, charactersPerSecond);
                PlayVoice(current);
            }

            _view.SetVisibleCharacters(_visibleCount);
            if (_visibleCount >= _characterCount)
            {
                FinishLine();
            }
        }

        private void FinishLine()
        {
            _view.SetNextMark(true);
            UpdatePortrait();
        }

        private void Close()
        {
            _isOpen = false;
            _dialogue = null;
            _speaker = null;
            _view.Hide();
            _inputReader.DisableDialogueInput();
            _isResumePending = true;
        }

        // The portrait talks (loops its frames) while the line types, and rests on frame 0 after.
        private void UpdatePortrait()
        {
            if (_speaker == null || !_speaker.HasPortrait)
            {
                return;
            }

            bool isTyping = _visibleCount < _characterCount;
            int frame = isTyping ? Mathf.FloorToInt(Time.unscaledTime * _portraitFramesPerSecond) : 0;
            _view.SetPortrait(_speaker.GetPortraitFrame(frame));
        }

        private void PlayVoice(char letter)
        {
            if (_speaker == null || _speaker.VoiceCue == null || !DialogueMath.IsVoiced(letter))
            {
                return;
            }

            // Blip on the 1st, (N+1)th, (2N+1)th... letter, so a line always starts with a sound.
            if (_voicedCount % _speaker.VoiceEveryLetters == 0)
            {
                PlayCue(_speaker.VoiceCue);
            }

            _voicedCount++;
        }

        private void PlayCue(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.Play(cue);
            }
        }
    }
}
