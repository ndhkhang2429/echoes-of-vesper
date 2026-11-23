using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Input;
using EchoGame.UI.Menu;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.UI.Ending
{
    /// <summary>
    /// The ending card (task 3.8; Presenter in MVP, EndingCardView draws it), part of 3-F's Ending object.
    /// EVT_EndingStarted hides the HUD. EVT_EndingFinished (EndingDirector, after Wren and the echoes have faded)
    /// fades the screen to black, types ARC's line "ARC: Post Office 9 — Delivered." like a terminal, shows
    /// "THE END", then waits for the advance key (E, Space, Enter: the dialogue map) and loads the main menu,
    /// which opens the credits first when the Credits Request is set (task 4.4).
    /// Runs on unscaled time.
    /// </summary>
    public class EndingCardPresenter : MonoBehaviour
    {
        private enum Phase
        {
            Idle,
            FadingIn,
            Typing,
            Pausing,
            ShowingEnd,
            WaitingKey,
            Leaving,
        }

        [Header("References")]
        [SerializeField] private EndingCardView _view;
        [SerializeField] private InputReaderSO _inputReader;
        [Tooltip("Optional. Canvases hidden when the ending starts (the HUD).")]
        [SerializeField] private Canvas[] _hiddenDuringEnding = new Canvas[0];

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _endingStarted;
        [SerializeField] private VoidEventChannelSO _endingFinished;

        [Header("Flow (seconds, unscaled)")]
        [SerializeField, Min(0.1f)] private float _fadeTime = 2f;
        [SerializeField, Min(1f)] private float _lettersPerSecond = 14f;
        [SerializeField, Min(0f)] private float _pauseAfterLine = 1.5f;
        [SerializeField, Min(0.1f)] private float _endFadeTime = 1.5f;
        [Tooltip("Scene loaded at the end, by name.")]
        [SerializeField] private string _mainMenuScene = "MainMenu";
        [Tooltip("Optional. CreditsRequest: the main menu opens the credits after the ending (task 4.4).")]
        [SerializeField] private CreditsRequestSO _creditsRequest;

        [Header("Feel")]
        [Tooltip("Optional. Blip played every few letters while ARC's line types (Cue_VoiceArc).")]
        [SerializeField] private AudioCueSO _typeCue;
        [SerializeField, Range(1, 8)] private int _typeCueEveryLetters = 2;

        private ISceneService _sceneService;
        private IAudioService _audio;
        private Phase _phase;
        private float _elapsed;
        private int _visible;

        private void Awake()
        {
            if (_view == null || _inputReader == null || _endingFinished == null)
            {
                Debug.LogError($"{nameof(EndingCardPresenter)} needs the View, the Input Reader and EVT_EndingFinished.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _sceneService);
            ServiceLocator.TryGet(out _audio);
            _endingFinished.OnRaised += HandleEndingFinished;
            _inputReader.OnAdvanceDialoguePressed += HandleAdvancePressed;
            if (_endingStarted != null)
            {
                _endingStarted.OnRaised += HandleEndingStarted;
            }
        }

        private void OnDisable()
        {
            _endingFinished.OnRaised -= HandleEndingFinished;
            _inputReader.OnAdvanceDialoguePressed -= HandleAdvancePressed;
            if (_endingStarted != null)
            {
                _endingStarted.OnRaised -= HandleEndingStarted;
            }

            if (_phase == Phase.WaitingKey)
            {
                _inputReader.DisableDialogueInput();
            }

            _phase = Phase.Idle;
        }

        private void Update()
        {
            if (_phase == Phase.Idle || _phase == Phase.WaitingKey || _phase == Phase.Leaving)
            {
                return;
            }

            _elapsed += Time.unscaledDeltaTime;
            switch (_phase)
            {
                case Phase.FadingIn:
                    _view.SetBlack(Mathf.Clamp01(_elapsed / _fadeTime));
                    if (_elapsed >= _fadeTime)
                    {
                        Begin(Phase.Typing);
                    }

                    break;
                case Phase.Typing:
                    UpdateTyping();
                    break;
                case Phase.Pausing:
                    if (_elapsed >= _pauseAfterLine)
                    {
                        Begin(Phase.ShowingEnd);
                    }

                    break;
                case Phase.ShowingEnd:
                    _view.SetEndAlpha(Mathf.Clamp01(_elapsed / _endFadeTime));
                    if (_elapsed >= _endFadeTime)
                    {
                        Begin(Phase.WaitingKey);
                    }

                    break;
            }
        }

        private void HandleEndingStarted()
        {
            foreach (Canvas canvas in _hiddenDuringEnding)
            {
                if (canvas != null)
                {
                    canvas.enabled = false;
                }
            }
        }

        private void HandleEndingFinished()
        {
            if (_phase == Phase.Idle)
            {
                Begin(Phase.FadingIn);
            }
        }

        private void HandleAdvancePressed()
        {
            if (_phase != Phase.WaitingKey)
            {
                return;
            }

            _phase = Phase.Leaving;
            _inputReader.DisableDialogueInput();
            if (_creditsRequest != null)
            {
                _creditsRequest.Request();
            }

            if (_sceneService != null)
            {
                _sceneService.LoadScene(_mainMenuScene);
            }
            else
            {
                SceneManager.LoadScene(_mainMenuScene);
            }
        }

        private void Begin(Phase phase)
        {
            _phase = phase;
            _elapsed = 0f;
            switch (phase)
            {
                case Phase.Typing:
                    _visible = 0;
                    break;
                case Phase.WaitingKey:
                    _view.SetHint(true);
                    _inputReader.EnableDialogueInput();
                    break;
            }
        }

        private void UpdateTyping()
        {
            int target = Mathf.Min(_view.LineLength, Mathf.FloorToInt(_elapsed * _lettersPerSecond));
            while (_visible < target)
            {
                _visible++;
                if (_audio != null && _typeCue != null && _visible % _typeCueEveryLetters == 0)
                {
                    _audio.Play(_typeCue);
                }
            }

            _view.SetVisibleLetters(_visible);
            if (_visible >= _view.LineLength)
            {
                Begin(Phase.Pausing);
            }
        }
    }
}
