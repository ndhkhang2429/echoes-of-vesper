using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.UI.Hud
{
    /// <summary>
    /// Presenter of the in-level HUD (MVP). Listens to the level's event channels, reads the
    /// LevelManager (read-only) and tells HudView what to show. It never changes gameplay state,
    /// so it cannot cause echo desync. Also drives the star timer (task 4.4b) from LevelManager.SolveTime.
    /// </summary>
    public class HudPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private HudView _view;
        [Tooltip("The level's LevelManager (in LevelRig). Gives the level data and the run's time left.")]
        [SerializeField] private LevelManager _levelManager;

        [Tooltip("Optional (task 4.4b). The star timer, top right.")]
        [SerializeField] private StarTimerView _starTimer;
        [Tooltip("Optional. Played when the clock passes a star time and that star is lost.")]
        [SerializeField] private AudioCueSO _starLostCue;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _runStarted;
        [SerializeField] private VoidEventChannelSO _runEnded;
        [SerializeField] private IntEventChannelSO _echoCountChanged;
        [Tooltip("Optional. Freezes the time bar when the level is completed.")]
        [SerializeField] private LevelDataEventChannelSO _levelCompleted;

        [Header("Settings")]
        [Tooltip("The time bar turns red and blinks when this many seconds are left.")]
        [SerializeField, Min(0f)] private float _lowTimeSeconds = 10f;

        private LevelDataSO _levelData;
        private int _echoCount;
        private bool _isRunActive;
        private bool _hasShownLevelName;
        private bool _isSkipHintShown;
        private IAudioService _audio;

        private void Awake()
        {
            if (_view == null || _levelManager == null || _levelManager.LevelData == null
                || _runStarted == null || _runEnded == null || _echoCountChanged == null)
            {
                Debug.LogError($"{nameof(HudPresenter)} needs the View, the Level Manager (with Level Data) and the three run event channels.", this);
                enabled = false;
                return;
            }

            _levelData = _levelManager.LevelData;
        }

        private void OnEnable()
        {
            _runStarted.OnRaised += HandleRunStarted;
            _runEnded.OnRaised += HandleRunEnded;
            _echoCountChanged.OnRaised += HandleEchoCountChanged;
            if (_levelCompleted != null)
            {
                _levelCompleted.OnRaised += HandleLevelCompleted;
            }
        }

        private void Start()
        {
            _view.SetSlotCount(_levelData.MaxEchoes);
            _view.SetEchoCount(_echoCount);
            _view.SetTimeLeft(1f, false);
            _view.SetTimeBarVisible(_levelData.UsesEchoes);
            _view.SetKeyHintVisible(_levelData.UsesEchoes);
            RefreshSkipHint();
            if (_starTimer != null)
            {
                // Optional: missing when Play From Boot is off.
                ServiceLocator.TryGet(out _audio);
                _starTimer.Setup(_levelData.GoldTime, _levelData.SilverTime, _levelData.BronzeTime);
                _starTimer.SetTime(0f, _levelData.RateStars(0f), false);
            }
        }

        // LateUpdate runs after this frame's physics steps, so the tick read here is final.
        private void LateUpdate()
        {
            RefreshSkipHint();
            RefreshStarTimer();
            if (!_isRunActive || !_levelData.UsesEchoes)
            {
                return;
            }

            float timeLeft = _levelManager.RunTimeLeft;
            _view.SetTimeLeft(timeLeft / _levelData.MaxRunDuration, timeLeft <= _lowTimeSeconds);
        }

        private void OnDisable()
        {
            _runStarted.OnRaised -= HandleRunStarted;
            _runEnded.OnRaised -= HandleRunEnded;
            _echoCountChanged.OnRaised -= HandleEchoCountChanged;
            if (_levelCompleted != null)
            {
                _levelCompleted.OnRaised -= HandleLevelCompleted;
            }
        }

        private void HandleRunStarted()
        {
            _isRunActive = true;
            // The first run starts once the screen has faded in: the right moment for the name.
            if (!_hasShownLevelName)
            {
                _hasShownLevelName = true;
                _view.ShowLevelName(_levelData.DisplayName);
            }

            RefreshReplaceWarning();
        }

        private void HandleRunEnded()
        {
            _isRunActive = false;
            RefreshReplaceWarning();
        }

        private void HandleEchoCountChanged(int count)
        {
            _echoCount = count;
            _view.SetEchoCount(count);
            RefreshReplaceWarning();
        }

        private void HandleLevelCompleted(LevelDataSO level)
        {
            // The winning run never becomes an echo, so nothing will be replaced.
            _isRunActive = false;
            RefreshReplaceWarning();
        }

        // Reads the solve clock every frame; the view only changes what moved. A Replay sets the clock back to 0,
        // which brings the stars back without the "lost" blink.
        private void RefreshStarTimer()
        {
            if (_starTimer == null)
            {
                return;
            }

            float solveTime = _levelManager.SolveTime;
            bool isLost = _starTimer.SetTime(solveTime, _levelData.RateStars(solveTime), true);
            if (isLost && _audio != null && _starLostCue != null)
            {
                _audio.Play(_starLostCue);
            }
        }

        // The level preview (task 4.1b) runs with time scale 0, so this is polled each frame, not ticked.
        private void RefreshSkipHint()
        {
            bool isPreviewing = _levelManager.IsPreviewing;
            if (isPreviewing != _isSkipHintShown)
            {
                _isSkipHintShown = isPreviewing;
                _view.SetSkipHintVisible(isPreviewing);
            }
        }

        // When every slot is full, this run's end will push out the oldest echo (FIFO).
        private void RefreshReplaceWarning()
        {
            _view.SetReplaceWarning(_isRunActive && _levelData.UsesEchoes && _echoCount >= _levelData.MaxEchoes);
        }
    }
}
