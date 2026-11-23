using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Save;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.UI.Results
{
    /// <summary>
    /// The results screen (GDD 4.6, 10), part of LevelRig (Presenter in MVP; ResultsView draws it).
    /// When EVT_LevelCompleted comes in it waits a moment (Wren stands at the gate, echoes keep replaying),
    /// plays the level's closing lines if it has any, then shows the stars and solve time (task 4.4b), echoes used against par, the best result,
    /// the level's Memory Fragment and Next Level / Replay / Main Menu. The echoes keep replaying behind it.
    /// Gameplay input is already off in the Completed state, so nothing else reacts to the keys meanwhile.
    /// </summary>
    public class ResultsPresenter : MonoBehaviour
    {
        private enum Phase
        {
            Idle,
            Waiting,
            Outro,
            Shown,
            Leaving,
        }

        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [SerializeField] private ResultsView _view;
        [Tooltip("Optional. Data/Levels/LevelCatalog: area name and the next level. Without it there is no Next Level.")]
        [SerializeField] private LevelCatalogSO _catalog;
        [Tooltip("Optional. Data/Fragments/FragmentCatalog: the level's Memory Fragment.")]
        [SerializeField] private MemoryFragmentCatalogSO _fragments;

        [Header("Listening to")]
        [SerializeField] private LevelDataEventChannelSO _levelCompleted;
        [Tooltip("Optional. EVT_DialogueToggled: the results show once the closing lines are closed.")]
        [SerializeField] private BoolEventChannelSO _dialogueToggled;

        [Header("Broadcasting on")]
        [Tooltip("Optional. EVT_DialogueRequested: plays the level's Outro Dialogue.")]
        [SerializeField] private DialogueEventChannelSO _dialogueRequested;

        [Header("Flow")]
        [Tooltip("Seconds between Wren reaching the gate and the closing lines / results, on unscaled time.")]
        [SerializeField, Min(0f)] private float _showDelay = 1.2f;
        [Tooltip("Scene loaded by Main Menu, by name.")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        [Header("Feel")]
        [Tooltip("Optional. Played when the panel appears.")]
        [SerializeField] private AudioCueSO _showCue;
        [Tooltip("Optional (task 4.4b). Played as each star lights up: first, second, third (rising pitch).")]
        [SerializeField] private AudioCueSO[] _starCues = new AudioCueSO[0];

        private ISceneService _sceneService;
        private ISaveService _save;
        private IAudioService _audio;
        private Phase _phase;
        private float _timer;
        private LevelDataSO _level;
        private bool _isRestartPending;

        private void Awake()
        {
            if (_levelManager == null || _view == null || _levelCompleted == null)
            {
                Debug.LogError($"{nameof(ResultsPresenter)} needs the Level Manager, the View and EVT_LevelCompleted.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off.
            ServiceLocator.TryGet(out _sceneService);
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
            _levelCompleted.OnRaised += HandleLevelCompleted;
            _view.NextPressed += HandleNextPressed;
            _view.ReplayPressed += HandleReplayPressed;
            _view.MainMenuPressed += HandleMainMenuPressed;
            _view.StarLit += HandleStarLit;
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised += HandleDialogueToggled;
            }
        }

        private void OnDisable()
        {
            _levelCompleted.OnRaised -= HandleLevelCompleted;
            _view.NextPressed -= HandleNextPressed;
            _view.ReplayPressed -= HandleReplayPressed;
            _view.MainMenuPressed -= HandleMainMenuPressed;
            _view.StarLit -= HandleStarLit;
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised -= HandleDialogueToggled;
            }

            _phase = Phase.Idle;
            _isRestartPending = false;
        }

        private void Update()
        {
            if (_isRestartPending)
            {
                // One frame after Replay: the key that pressed it has been handled, so it never reaches Wren.
                _isRestartPending = false;
                _levelManager.RequestRestart();
                return;
            }

            switch (_phase)
            {
                case Phase.Waiting:
                    _timer -= Time.unscaledDeltaTime;
                    if (_timer <= 0f)
                    {
                        PlayOutroOrShow();
                    }

                    break;
                case Phase.Shown:
                    _view.KeepSelection();
                    _view.Tick(Time.unscaledDeltaTime);
                    break;
            }
        }

        private void HandleLevelCompleted(LevelDataSO level)
        {
            // The last level (3-F) ends with the ending instead (EndingDirector, task 3.8).
            if (_phase != Phase.Idle || (level != null && level.IsFinale))
            {
                return;
            }

            _level = level;
            _timer = _showDelay;
            _phase = Phase.Waiting;
        }

        private void PlayOutroOrShow()
        {
            DialogueSO outro = _level != null ? _level.OutroDialogue : null;
            // Both channels are needed: without the "closed" event the results would never show.
            if (outro != null && _dialogueRequested != null && _dialogueToggled != null)
            {
                _phase = Phase.Outro;
                _dialogueRequested.Raise(outro);
                return;
            }

            Show();
        }

        // The dialogue box raises false one frame after it closes, so its last key press is already handled.
        private void HandleDialogueToggled(bool isOpen)
        {
            if (!isOpen && _phase == Phase.Outro)
            {
                Show();
            }
        }

        private void Show()
        {
            _phase = Phase.Shown;
            _view.Show(BuildInfo());
            if (_audio != null && _showCue != null)
            {
                _audio.Play(_showCue);
            }
        }

        private ResultsInfo BuildInfo()
        {
            var info = new ResultsInfo
            {
                LevelName = _level != null ? _level.DisplayName.ToUpperInvariant() : string.Empty,
                UsesEchoes = _level == null || _level.UsesEchoes,
                Echoes = _levelManager.CompletedEchoes,
                Par = _level != null ? _level.Par : 0,
                BestEchoes = _levelManager.BestEchoes,
                IsNewBest = _levelManager.IsNewBest,
                Time = _levelManager.CompletedTime,
                Stars = _levelManager.CompletedStars,
                BestTime = _levelManager.BestTime,
                IsNewBestTime = _levelManager.IsNewBestTime,
                GoldTime = _level != null ? _level.GoldTime : 0f,
                SilverTime = _level != null ? _level.SilverTime : 0f,
                BronzeTime = _level != null ? _level.BronzeTime : 0f,
                FragmentTitle = string.Empty,
            };

            int index = _catalog != null ? _catalog.IndexOf(_level) : -1;
            info.AreaName = index >= 0 ? _catalog.AreaNameOf(index).ToUpperInvariant() : string.Empty;
            info.HasNextLevel = NextLevel() != null;

            MemoryFragmentSO fragment = FindFragment();
            if (fragment != null)
            {
                info.HasFragment = true;
                info.IsFragmentFound = _save != null && _save.Data.HasFragment(fragment.Id);
                info.FragmentTitle = fragment.Title.ToUpperInvariant();
            }

            return info;
        }

        private LevelDataSO NextLevel()
        {
            if (_catalog == null)
            {
                return null;
            }

            int next = ResultsMath.NextLevelIndex(_catalog.IndexOf(_level), _catalog.Count);
            return next >= 0 ? _catalog.Get(next) : null;
        }

        private MemoryFragmentSO FindFragment()
        {
            if (_fragments == null || _level == null)
            {
                return null;
            }

            for (int i = 0; i < _fragments.Count; i++)
            {
                MemoryFragmentSO fragment = _fragments.Get(i);
                if (fragment != null && fragment.LevelId == _level.LevelId)
                {
                    return fragment;
                }
            }

            return null;
        }

        private void HandleStarLit(int index)
        {
            if (_audio == null || _starCues.Length == 0)
            {
                return;
            }

            AudioCueSO cue = _starCues[Mathf.Clamp(index, 0, _starCues.Length - 1)];
            if (cue != null)
            {
                _audio.Play(cue);
            }
        }

        private void HandleNextPressed()
        {
            LevelDataSO next = NextLevel();
            if (_phase != Phase.Shown || next == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(next.SceneName))
            {
                Debug.LogWarning($"{next.name} has no Scene Name. Set it on the Level Data asset.", next);
                return;
            }

            Leave(next.SceneName);
        }

        private void HandleReplayPressed()
        {
            if (_phase != Phase.Shown)
            {
                return;
            }

            _phase = Phase.Idle;
            _view.Hide();
            _isRestartPending = true;
        }

        private void HandleMainMenuPressed()
        {
            if (_phase == Phase.Shown)
            {
                Leave(_mainMenuScene);
            }
        }

        // The echoes keep replaying behind the fade; the panel stays on screen but takes no more input.
        private void Leave(string scene)
        {
            _phase = Phase.Leaving;
            _view.Lock();
            if (_sceneService != null)
            {
                _sceneService.LoadScene(scene);
            }
            else
            {
                SceneManager.LoadScene(scene);
            }
        }
    }
}
