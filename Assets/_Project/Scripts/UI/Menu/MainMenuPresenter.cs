using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Save;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Level;
using EchoGame.UI.Journal;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The title screen in the MainMenu scene (GDD 10): New Game / Continue, Levels, Journal, Settings, Controls, Quit.
    /// Continue starts the first open level not completed yet (LevelProgress). Esc / Backspace go back from
    /// the level select and the settings. Starts the area music so it carries on into the first level.
    /// Gameplay input stays off here; only the menu keys and the EventSystem (Boot scene) are used.
    /// </summary>
    public class MainMenuPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private LevelCatalogSO _catalog;
        [SerializeField] private MenuScreen _titleScreen;
        [SerializeField] private Button _playButton;
        [Tooltip("Label of the first button: NEW GAME on a fresh save, CONTINUE after that.")]
        [SerializeField] private TMP_Text _playLabel;
        [SerializeField] private Button _levelsButton;
        [SerializeField] private Button _journalButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private LevelSelectMenu _levelSelect;
        [SerializeField] private SettingsMenu _settings;
        [Tooltip("Optional. Row and screen listing every key (EchoGame → UI → Add Controls Screen).")]
        [SerializeField] private Button _controlsButton;
        [SerializeField] private ControlsMenu _controls;
        [Tooltip("Optional. The Journal prefab in this scene. Without it the Journal row does nothing.")]
        [SerializeField] private JournalPresenter _journal;

        [Header("Listening to")]
        [Tooltip("Optional. EVT_JournalToggled: the title comes back when the journal closes.")]
        [SerializeField] private BoolEventChannelSO _journalToggled;

        [Header("Feel")]
        [Tooltip("Optional. Music of the first area, so it keeps playing into the first level.")]
        [SerializeField] private AudioCueSO _music;
        [Tooltip("Optional. Played when going back a screen.")]
        [SerializeField] private AudioCueSO _backCue;

        private ISaveService _save;
        private ISceneService _sceneService;
        private IAudioService _audio;
        private MenuRow _levelsRow;
        private MenuRow _journalRow;
        private MenuRow _settingsRow;
        private MenuRow _controlsRow;
        private bool _isInJournal;
        private bool _isLeaving;

        private SaveData Save => _save != null ? _save.Data : null;

        private void Awake()
        {
            if (_inputReader == null || _catalog == null || _titleScreen == null || _levelSelect == null || _settings == null
                || _playButton == null || _levelsButton == null || _journalButton == null || _settingsButton == null || _quitButton == null)
            {
                Debug.LogError($"{nameof(MainMenuPresenter)} needs the Input Reader, Level Catalog, Title Screen, Level Select, Settings and the five buttons.", this);
                enabled = false;
                return;
            }

            _levelsRow = _levelsButton.GetComponent<MenuRow>();
            _journalRow = _journalButton.GetComponent<MenuRow>();
            _settingsRow = _settingsButton.GetComponent<MenuRow>();
            _playButton.onClick.AddListener(Continue);
            _levelsButton.onClick.AddListener(OpenLevelSelect);
            _journalButton.onClick.AddListener(OpenJournal);
            _settingsButton.onClick.AddListener(OpenSettings);
            _quitButton.onClick.AddListener(Quit);
            if (_controlsButton != null && _controls != null)
            {
                _controlsRow = _controlsButton.GetComponent<MenuRow>();
                _controlsButton.onClick.AddListener(OpenControls);
            }
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _sceneService);
            ServiceLocator.TryGet(out _audio);
            _inputReader.DisableGameplayInput();
            _inputReader.EnableMenuInput();
            _inputReader.OnMenuBackPressed += HandleBackPressed;
            _levelSelect.Closed += HandleLevelSelectClosed;
            _levelSelect.LevelChosen += Load;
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
            _inputReader.DisableMenuInput();
            _inputReader.OnMenuBackPressed -= HandleBackPressed;
            _levelSelect.Closed -= HandleLevelSelectClosed;
            _levelSelect.LevelChosen -= Load;
            _settings.Closed -= HandleSettingsClosed;
            if (_controls != null)
            {
                _controls.Closed -= HandleControlsClosed;
            }

            if (_journalToggled != null)
            {
                _journalToggled.OnRaised -= HandleJournalToggled;
            }

            _isInJournal = false;
        }

        private void Start()
        {
            if (_playLabel != null)
            {
                _playLabel.text = LevelProgress.HasProgress(Save) ? "CONTINUE" : "NEW GAME";
            }

            if (_audio != null && _music != null)
            {
                _audio.PlayMusic(_music);
            }

            _titleScreen.Show();
        }

        private void Update()
        {
            if (!_isInJournal && !_isLeaving)
            {
                _titleScreen.KeepSelection();
            }
        }

        private void Continue()
        {
            int index = LevelProgress.ContinueIndex(_catalog.LevelIds, Save);
            if (index < 0)
            {
                Debug.LogWarning($"{nameof(MainMenuPresenter)}: the Level Catalog is empty.", this);
                return;
            }

            Load(_catalog.Get(index));
        }

        private void OpenLevelSelect()
        {
            _titleScreen.Hide();
            _levelSelect.Open();
        }

        private void HandleLevelSelectClosed()
        {
            if (!_isLeaving)
            {
                _titleScreen.Show(_levelsRow);
            }
        }

        private void OpenSettings()
        {
            _titleScreen.Hide();
            _settings.Open();
        }

        private void HandleSettingsClosed()
        {
            if (!_isLeaving)
            {
                _titleScreen.Show(_settingsRow);
            }
        }

        private void OpenControls()
        {
            _titleScreen.Hide();
            _controls.Open();
        }

        private void HandleControlsClosed()
        {
            if (!_isLeaving)
            {
                _titleScreen.Show(_controlsRow);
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
            _titleScreen.Hide();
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
            _inputReader.EnableMenuInput();
            _titleScreen.Show(_journalRow);
        }

        private void HandleBackPressed()
        {
            if (_isInJournal || _isLeaving)
            {
                return;
            }

            if (_levelSelect.IsOpen)
            {
                PlayCue(_backCue);
                _levelSelect.Close();
            }
            else if (_settings.IsOpen)
            {
                PlayCue(_backCue);
                _settings.Close();
            }
            else if (_controls != null && _controls.IsOpen)
            {
                PlayCue(_backCue);
                _controls.Close();
            }
        }

        private void Load(LevelDataSO level)
        {
            if (_isLeaving || level == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(level.SceneName))
            {
                Debug.LogWarning($"{level.name} has no Scene Name. Set it on the Level Data asset.", level);
                return;
            }

            _isLeaving = true;
            _inputReader.DisableMenuInput();
            _titleScreen.Lock();
            _levelSelect.Lock();
            if (_sceneService != null)
            {
                _sceneService.LoadScene(level.SceneName);
            }
            else
            {
                SceneManager.LoadScene(level.SceneName);
            }
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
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
