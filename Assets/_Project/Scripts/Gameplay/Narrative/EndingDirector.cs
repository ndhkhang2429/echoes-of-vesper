using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// The ending of 3-F (task 3.8, 02_Story 5): plays when Wren reaches the core, instead of the results screen
    /// (LevelDataSO.IsFinale). One straight sequence, each step waiting for the one before:
    /// camera into the core room → Iris and Wren talk → the letter goes to Iris → Iris reads it → the core flickers
    /// off and the music stops → the clock turns 19:47 → 19:48 → the camera rises to the sky while the dawn comes
    /// (DawnLighting) → back to the room, the last lines → Wren and every echo fade out → EVT_EndingFinished, and
    /// the ending card (UI) shows "ARC: Post Office 9 — Delivered." then returns to the main menu.
    /// Runs on unscaled time: the dialogue box sets the time scale to 0 while it is open. Built by the level builder
    /// (EndingSceneBuilder) into the scene's Ending object. Only runs after the level is completed, so it cannot
    /// affect echo playback; it never touches physics.
    /// </summary>
    public class EndingDirector : MonoBehaviour
    {
        private enum Step
        {
            Idle,
            Waiting,
            CameraIn,
            Meeting,
            Letter,
            Reading,
            CoreOff,
            Clock,
            Dawn,
            CameraBack,
            Farewell,
            Fade,
            Hold,
            Done,
        }

        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [Tooltip("Cinemachine camera framing the core room, inactive until the ending. Higher priority than the follow camera.")]
        [SerializeField] private GameObject _coreCamera;
        [Tooltip("Cinemachine camera looking at the sky above the core room, used while the dawn comes.")]
        [SerializeField] private GameObject _skyCamera;
        [SerializeField] private Transform _iris;
        [Tooltip("The sealed letter, hidden until Wren hands it over.")]
        [SerializeField] private SpriteRenderer _letter;
        [SerializeField] private GameObject _coreOn;
        [SerializeField] private GameObject _coreOff;
        [SerializeField] private GameObject _clockBefore;
        [SerializeField] private GameObject _clockAfter;
        [SerializeField] private DawnLighting _dawn;

        [Header("Story")]
        [Tooltip("Iris and Wren meet (DLG_3-F_Meeting).")]
        [SerializeField] private DialogueSO _meeting;
        [Tooltip("Iris reads the letter (DLG_3-F_Letter).")]
        [SerializeField] private DialogueSO _reading;
        [Tooltip("The last lines, at dawn (DLG_3-F_Farewell).")]
        [SerializeField] private DialogueSO _farewell;

        [Header("Listening to")]
        [SerializeField] private LevelDataEventChannelSO _levelCompleted;
        [SerializeField] private BoolEventChannelSO _dialogueToggled;

        [Header("Broadcasting on")]
        [SerializeField] private DialogueEventChannelSO _dialogueRequested;
        [Tooltip("Optional. EVT_EndingStarted: the ending card hides the HUD.")]
        [SerializeField] private VoidEventChannelSO _endingStarted;
        [Tooltip("EVT_EndingFinished: the ending card takes over.")]
        [SerializeField] private VoidEventChannelSO _endingFinished;

        [Header("Timing (seconds, unscaled)")]
        [SerializeField, Min(0f)] private float _startDelay = 1f;
        [Tooltip("Match the CinemachineBrain's default blend (2 s in LevelRig).")]
        [SerializeField, Min(0f)] private float _cameraBlend = 2.2f;
        [SerializeField, Min(0.1f)] private float _letterTime = 1.2f;
        [SerializeField, Min(0f)] private float _letterArc = 0.5f;
        [SerializeField, Min(0.1f)] private float _coreOffTime = 1.6f;
        [SerializeField, Min(0)] private int _coreBlinks = 4;
        [SerializeField, Min(0.1f)] private float _clockTime = 1.2f;
        [SerializeField, Min(0)] private int _clockBlinks = 3;
        [SerializeField, Min(0.1f)] private float _dawnTime = 6f;
        [Tooltip("Seconds the sky stays on screen after the dawn is full.")]
        [SerializeField, Min(0f)] private float _skyHold = 1.5f;
        [SerializeField, Min(0.1f)] private float _fadeTime = 3f;
        [SerializeField, Min(0f)] private float _endHold = 1.5f;

        [Header("Audio")]
        [Tooltip("Optional. Played when the core starts to switch off (the music stops with it).")]
        [SerializeField] private AudioCueSO _coreOffCue;
        [Tooltip("Optional. Played when the clock reaches 19:48.")]
        [SerializeField] private AudioCueSO _clockCue;
        [Tooltip("Optional. Played as the dawn starts to rise.")]
        [SerializeField] private AudioCueSO _dawnCue;
        [Tooltip("Optional. Music that starts with the dawn and plays on through the ending card.")]
        [SerializeField] private AudioCueSO _endingMusic;

        private readonly List<SpriteRenderer> _fadeRenderers = new List<SpriteRenderer>(32);
        private readonly List<Color> _fadeColors = new List<Color>(32);
        private readonly List<SpriteRenderer> _scratch = new List<SpriteRenderer>(16);
        private IAudioService _audio;
        private Step _step;
        private float _elapsed;
        private Vector2 _letterFrom;
        private Vector2 _letterTo;

        /// <summary>True from the moment Wren reaches the core until the ending card takes over.</summary>
        public bool IsPlaying => _step != Step.Idle && _step != Step.Done;

        private void Awake()
        {
            if (_levelManager == null || _levelCompleted == null || _dialogueToggled == null || _dialogueRequested == null
                || _endingFinished == null)
            {
                Debug.LogError($"{nameof(EndingDirector)} needs the Level Manager, EVT_LevelCompleted, EVT_DialogueToggled, "
                    + "EVT_DialogueRequested and EVT_EndingFinished.", this);
                enabled = false;
                return;
            }

            SetActive(_coreCamera, false);
            SetActive(_skyCamera, false);
            SetActive(_coreOn, true);
            SetActive(_coreOff, false);
            SetActive(_clockBefore, true);
            SetActive(_clockAfter, false);
            if (_letter != null)
            {
                _letter.enabled = false;
            }
        }

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _audio);
            _levelCompleted.OnRaised += HandleLevelCompleted;
            _dialogueToggled.OnRaised += HandleDialogueToggled;
        }

        private void OnDisable()
        {
            _levelCompleted.OnRaised -= HandleLevelCompleted;
            _dialogueToggled.OnRaised -= HandleDialogueToggled;
        }

        private void Update()
        {
            if (_step == Step.Idle || _step == Step.Done)
            {
                return;
            }

            _elapsed += Time.unscaledDeltaTime;
            switch (_step)
            {
                case Step.Waiting:
                    if (_elapsed >= _startDelay)
                    {
                        Begin(Step.CameraIn);
                    }

                    break;
                case Step.CameraIn:
                    if (_elapsed >= _cameraBlend)
                    {
                        Begin(Step.Meeting);
                    }

                    break;
                case Step.Letter:
                    UpdateLetter();
                    break;
                case Step.CoreOff:
                    UpdateCoreOff();
                    break;
                case Step.Clock:
                    UpdateClock();
                    break;
                case Step.Dawn:
                    if (_dawn != null)
                    {
                        _dawn.SetProgress(EndingMath.Progress(_elapsed, _dawnTime));
                    }

                    if (_elapsed >= _dawnTime + _skyHold)
                    {
                        Begin(Step.CameraBack);
                    }

                    break;
                case Step.CameraBack:
                    if (_elapsed >= _cameraBlend)
                    {
                        Begin(Step.Farewell);
                    }

                    break;
                case Step.Fade:
                    UpdateFade();
                    break;
                case Step.Hold:
                    if (_elapsed >= _endHold)
                    {
                        _step = Step.Done;
                        _endingFinished.Raise();
                    }

                    break;
            }
        }

        private void HandleLevelCompleted(LevelDataSO level)
        {
            if (_step != Step.Idle || level == null || !level.IsFinale)
            {
                return;
            }

            Begin(Step.Waiting);
        }

        // The dialogue box raises false one frame after it closes, so its last key press is already handled.
        private void HandleDialogueToggled(bool isOpen)
        {
            if (isOpen)
            {
                return;
            }

            switch (_step)
            {
                case Step.Meeting:
                    Begin(Step.Letter);
                    break;
                case Step.Reading:
                    Begin(Step.CoreOff);
                    break;
                case Step.Farewell:
                    Begin(Step.Fade);
                    break;
            }
        }

        private void Begin(Step step)
        {
            _step = step;
            _elapsed = 0f;
            switch (step)
            {
                case Step.CameraIn:
                    if (_endingStarted != null)
                    {
                        _endingStarted.Raise();
                    }

                    SetActive(_coreCamera, true);
                    break;
                case Step.Meeting:
                    PlayDialogueOrSkip(_meeting, Step.Letter);
                    break;
                case Step.Letter:
                    StartLetter();
                    break;
                case Step.Reading:
                    PlayDialogueOrSkip(_reading, Step.CoreOff);
                    break;
                case Step.CoreOff:
                    if (_audio != null)
                    {
                        _audio.StopMusic();
                        // The ending is no longer about echoes: the dawn music plays unfiltered (task 4.2).
                        _audio.SetMusicLayer(-1);
                        if (_coreOffCue != null)
                        {
                            _audio.Play(_coreOffCue);
                        }
                    }

                    break;
                case Step.Dawn:
                    SetActive(_skyCamera, true);
                    if (_audio != null)
                    {
                        if (_dawnCue != null)
                        {
                            _audio.Play(_dawnCue);
                        }

                        _audio.PlayMusic(_endingMusic);
                    }

                    break;
                case Step.CameraBack:
                    SetActive(_skyCamera, false);
                    break;
                case Step.Farewell:
                    PlayDialogueOrSkip(_farewell, Step.Fade);
                    break;
                case Step.Fade:
                    CollectFadeRenderers();
                    break;
            }
        }

        private void PlayDialogueOrSkip(DialogueSO dialogue, Step next)
        {
            if (dialogue != null && dialogue.LineCount > 0)
            {
                _dialogueRequested.Raise(dialogue);
            }
            else
            {
                Begin(next);
            }
        }

        // From Wren's hand to Iris's, both a little above the waist.
        private void StartLetter()
        {
            if (_letter == null || _iris == null)
            {
                Begin(Step.Reading);
                return;
            }

            Vector2 wren = _levelManager.PlayerPosition;
            Vector2 iris = _iris.position;
            float side = Mathf.Sign(iris.x - wren.x);
            _letterFrom = new Vector2(wren.x + side * 0.4f, wren.y + 0.2f);
            _letterTo = new Vector2(iris.x - side * 0.4f, iris.y + 1.6f);
            _letter.transform.position = _letterFrom;
            _letter.enabled = true;
        }

        private void UpdateLetter()
        {
            float progress = EndingMath.Progress(_elapsed, _letterTime);
            _letter.transform.position = EndingMath.LetterPosition(_letterFrom, _letterTo, progress, _letterArc);
            if (progress >= 1f)
            {
                Begin(Step.Reading);
            }
        }

        private void UpdateCoreOff()
        {
            float progress = EndingMath.Progress(_elapsed, _coreOffTime);
            bool isOn = EndingMath.IsFlickerOn(progress, _coreBlinks);
            SetActive(_coreOn, isOn);
            SetActive(_coreOff, !isOn);
            if (progress >= 1f)
            {
                Begin(Step.Clock);
            }
        }

        private void UpdateClock()
        {
            float progress = EndingMath.Progress(_elapsed, _clockTime);
            bool showsBefore = EndingMath.IsFlickerOn(progress, _clockBlinks);
            SetActive(_clockBefore, showsBefore);
            SetActive(_clockAfter, !showsBefore);
            if (progress >= 1f)
            {
                if (_audio != null && _clockCue != null)
                {
                    _audio.Play(_clockCue);
                }

                Begin(Step.Dawn);
            }
        }

        // Wren and every echo fade out together; read once, when the fade starts.
        private void CollectFadeRenderers()
        {
            _fadeRenderers.Clear();
            _fadeColors.Clear();
            AddRenderers(_levelManager.Player.transform);
            if (_levelManager.Echoes != null)
            {
                for (int i = 0; i < _levelManager.Echoes.Count; i++)
                {
                    AddRenderers(_levelManager.Echoes.GetEcho(i).transform);
                }
            }
        }

        private void AddRenderers(Transform root)
        {
            root.GetComponentsInChildren(true, _scratch);
            foreach (SpriteRenderer renderer in _scratch)
            {
                _fadeRenderers.Add(renderer);
                _fadeColors.Add(renderer.color);
            }
        }

        private void UpdateFade()
        {
            float progress = EndingMath.Progress(_elapsed, _fadeTime);
            float alpha = 1f - EndingMath.Smooth(progress);
            for (int i = 0; i < _fadeRenderers.Count; i++)
            {
                if (_fadeRenderers[i] == null)
                {
                    continue;
                }

                Color color = _fadeColors[i];
                color.a *= alpha;
                _fadeRenderers[i].color = color;
            }

            if (progress >= 1f)
            {
                Begin(Step.Hold);
            }
        }

        private static void SetActive(GameObject target, bool isActive)
        {
            if (target != null && target.activeSelf != isActive)
            {
                target.SetActive(isActive);
            }
        }
    }
}
