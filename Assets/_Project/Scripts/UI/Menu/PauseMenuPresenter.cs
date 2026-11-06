using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Input;
using EchoGame.UI.Journal;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The pause menu (GDD 10), part of LevelRig. Esc (gamepad Start) during play opens it: Resume, Journal,
    /// Settings, Controls, Main Menu. Raises EVT_PauseToggled so LevelManager pauses the level the same way as for the
    /// dialogue box and the journal (no tick runs, so echoes cannot drift). Esc / Backspace go back one screen;
    /// from the first screen they resume. Like the journal, the "closed" event is raised one frame after the
    /// menu hides, so the key that closed it never reaches Wren. Never changes gameplay itself.
    /// </summary>
    public class PauseMenuPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;
        [Tooltip("Dims the level behind the menu.")]
        [SerializeField] private CanvasGroup _backdrop;
        [SerializeField] private MenuScreen _mainScreen;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _journalButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private SettingsMenu _settings;
        [Tooltip("Optional. Row and screen listing every key (EchoGame → UI → Add Controls Screen).")]
        [SerializeField] private Button _controlsButton;
        [SerializeField] private ControlsMenu _controls;
        [Tooltip("Optional. The level's Journal (in LevelRig). Without it the Journal row does nothing.")]
        [SerializeField] private JournalPresenter _journal;

        [Header("Listening to")]
        [Tooltip("Optional. EVT_JournalToggled: the menu comes back when the journal closes.")]
        [SerializeField] private BoolEventChannelSO _journalToggled;

        [Header("Broadcasting on")]
        [Tooltip("True when the menu opens, false the frame after it closes. LevelManager pauses on it.")]
        [SerializeField] private BoolEventChannelSO _pauseToggled;

        [Header("Flow")]
        [Tooltip("Scene loaded by Main Menu, by name.")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        [Header("Feel")]
        [Tooltip("Optional. Played when the menu opens.")]
        [SerializeField] private AudioCueSO _openCue;
        [Tooltip("Optional. Played when going back or resuming.")]
        [SerializeField] private AudioCueSO _backCue;

        private ISceneService _sceneService;
        private IAudioService _audio;
        private MenuRow _resumeRow;
        private MenuRow _journalRow;
        private MenuRow _settingsRow;
        private MenuRow _controlsRow;
        private bool _isOpen;
        private bool _isResumePending;
        private bool _isInJournal;
        private bool _isLeaving;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_inputReader == null || _backdrop == null || _mainScreen == null || _settings == null || _pauseToggled == null
                || _resumeButton == null || _journalButton == null || _settingsButton == null || _mainMenuButton == null)
            {
                Debug.LogError($"{nameof(PauseMenuPresenter)} needs the Input Reader, Backdrop, Main Screen, Settings, the four buttons and EVT_PauseToggled.", this);
                enabled = false;
                return;
            }

            _resumeRow = _resumeButton.GetComponent<MenuRow>();
            _journalRow = _journalButton.GetComponent<MenuRow>();
            _settingsRow = _settingsButton.GetComponent<MenuRow>();
            _resumeButton.onClick.AddListener(Close);
            _journalButton.onClick.AddListener(OpenJournal);
            _settingsButton.onClick.AddListener(OpenSettings);
            _mainMenuButton.onClick.AddListener(GoToMainMenu);
            if (_controlsButton != null && _controls != null)
            {
                _controlsRow = _controlsButton.GetComponent<MenuRow>();
                _controlsButton.onClick.AddListener(OpenControls);
            }

            SetBackdrop(false);
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off.
            ServiceLocator.TryGet(out _sceneService);
            ServiceLocator.TryGet(out _audio);
            _inputReader.OnPausePressed += Open;
            _inputReader.OnMenuBackPressed += HandleBackPressed;
            _settings.Closed += HandleSettingsClosed;
            if (_controls != null)
            {
                _controls.Closed += HandleControlsClosed;
            }

            if (_journalToggled != null)
            {
                _journalToggled.OnRaised += HandleJournalToggled;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnPausePressed -= Open;
            _inputReader.OnMenuBackPressed -= HandleBackPressed;
            _settings.Closed -= HandleSettingsClosed;
            if (_controls != null)
            {
                _controls.Closed -= HandleControlsClosed;
            }

            if (_journalToggled != null)
            {
                _journalToggled.OnRaised -= HandleJournalToggled;
            }

            if (_isOpen)
            {
                // The level is going away (F5, or Main Menu); LevelManager restores the time scale itself.
                _inputReader.DisableMenuInput();
                _isOpen = false;
            }

            _isResumePending = false;
            _isInJournal = false;
        }

        private void Update()
        {
            if (_isResumePending)
            {
                // One frame after closing: the key that closed the menu has been handled.
                _isResumePending = false;
                _pauseToggled.Raise(false);
            }

            if (_isOpen && !_isInJournal && !_isLeaving)
            {
                _mainScreen.KeepSelection();
            }
        }

        /// <summary>Opens the menu on Resume. Does nothing if it is already open.</summary>
        public void Open()
        {
            if (_isOpen || _isResumePending || _isLeaving)
            {
                return;
            }

            _isOpen = true;
            // Pause first: gameplay input goes off before the menu map comes on.
            _pauseToggled.Raise(true);
            _inputReader.EnableMenuInput();
            SetBackdrop(true);
            _mainScreen.Show(_resumeRow);
            PlayCue(_openCue);
        }

        /// <summary>Hides the menu. The level resumes one frame later.</summary>
        public void Close()
        {
            if (!_isOpen || _isInJournal || _isLeaving)
            {
                return;
            }

            _isOpen = false;
            _settings.Close();
            if (_controls != null)
            {
                _controls.Close();
            }

            _mainScreen.Hide();
            SetBackdrop(false);
            _inputReader.DisableMenuInput();
            _isResumePending = true;
            PlayCue(_backCue);
        }

        private void HandleBackPressed()
        {
            if (!_isOpen || _isInJournal || _isLeaving)
            {
                return;
            }

            if (_settings.IsOpen)
            {
                PlayCue(_backCue);
                _settings.Close();
                return;
            }

            if (_controls != null && _controls.IsOpen)
            {
                PlayCue(_backCue);
                _controls.Close();
                return;
            }

            Close();
        }

        private void OpenSettings()
        {
            _mainScreen.Hide();
            _settings.Open();
        }

        private void HandleSettingsClosed()
        {
            if (_isOpen && !_isLeaving)
            {
                _mainScreen.Show(_settingsRow);
            }
        }

        private void OpenControls()
        {
            _mainScreen.Hide();
            _controls.Open();
        }

        private void HandleControlsClosed()
        {
            if (_isOpen && !_isLeaving)
            {
                _mainScreen.Show(_controlsRow);
            }
        }

        private void OpenJournal()
        {
            if (_journal == null)
            {
                return;
            }

            // The journal has its own keys (and its own Esc); ours stay off until it closes.
            _isInJournal = true;
            _inputReader.DisableMenuInput();
            _mainScreen.Hide();
            SetBackdrop(false);
            _journal.Open();
        }

        // The journal raises false one frame after it closes, so its Esc is already handled here.
        private void HandleJournalToggled(bool isOpen)
        {
            if (isOpen || !_isInJournal)
            {
                return;
            }

            _isInJournal = false;
            if (!_isOpen || _isLeaving)
            {
                return;
            }

            _inputReader.EnableMenuInput();
            SetBackdrop(true);
            _mainScreen.Show(_journalRow);
        }

        private void GoToMainMenu()
        {
            if (_sceneService == null)
            {
                Debug.LogWarning($"{nameof(PauseMenuPresenter)}: no scene service (Play From Boot is off), cannot load {_mainMenuScene}.", this);
                return;
            }

            // Stay paused behind the fade; LevelManager puts the time scale back when the level unloads.
            _isLeaving = true;
            _inputReader.DisableMenuInput();
            _mainScreen.Lock();
            _sceneService.LoadScene(_mainMenuScene);
        }

        private void SetBackdrop(bool isVisible)
        {
            _backdrop.alpha = isVisible ? 1f : 0f;
            _backdrop.blocksRaycasts = isVisible;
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
