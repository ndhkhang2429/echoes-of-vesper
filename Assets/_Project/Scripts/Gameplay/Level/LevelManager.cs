using System;
using EchoGame.Core.Events;
using EchoGame.Core.Save;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Runs the level's run cycle as a state machine:
    /// Loading → Ready → Running → EndingRun → Resetting → Running ...
    /// Running → Completed when Wren reaches the exit gate.
    /// Runs first in every physics step (order -100), so a run always ends, resets and
    /// starts on a tick boundary: the recording's last tick is the last fully simulated step,
    /// and the new run's tick 0 is the very next step for the player and every echo alike.
    /// Also owns pausing: while the dialogue box, the journal or the pause menu is open, time scale is 0
    /// (no ticks run, so the run timer, recording and every echo freeze together) and gameplay input is off.
    /// Before run 1 it plays the level preview flyover (task 4.1b) from the Ready state with the world frozen
    /// (time scale 0), so run 1 still starts on tick 0 exactly like every later run; any button skips it.
    /// Saves the level as completed (with the fewest echoes used) when Wren reaches the exit gate,
    /// and keeps that result (echoes used, best, new best) for the results screen.
    /// Also keeps the solve clock (task 4.4b): it counts physics ticks from run 1 until Wren enters the exit
    /// gate, through every death, Q and R, and stops by itself while paused (no ticks run at time scale 0).
    /// Counting ticks, not frame time, keeps the clock exact and leaves the echoes untouched.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class LevelManager : MonoBehaviour
    {
        // Enough for the longest chain in one step: Running → EndingRun → Resetting → Running.
        private const int MaxTransitionsPerTick = 8;

        [Header("Config")]
        [SerializeField] private LevelDataSO _levelData;
        [Tooltip("Seconds Wren lies dead before the level resets. Always at least one tick.")]
        [SerializeField, Min(0f)] private float _deathResetDelay = 0.5f;

        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private PlayerController _player;
        [SerializeField] private CommandRecorder _recorder;
        [Tooltip("Optional. Without it finished runs do not become echoes.")]
        [SerializeField] private EchoManager _echoManager;
        [Tooltip("Optional. Camera flyover before run 1 (LevelPreview on FollowCamera). Without it run 1 starts at once.")]
        [SerializeField] private LevelPreview _preview;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _playerDied;
        [Tooltip("Optional. EVT_DialogueToggled: the level pauses while the dialogue box is open.")]
        [SerializeField] private BoolEventChannelSO _dialogueToggled;
        [Tooltip("Optional. EVT_JournalToggled: the level pauses while the journal is open.")]
        [SerializeField] private BoolEventChannelSO _journalToggled;
        [Tooltip("Optional. EVT_PauseToggled: the level pauses while the pause menu is open.")]
        [SerializeField] private BoolEventChannelSO _pauseToggled;

        [Header("Broadcasting on")]
        [Tooltip("Optional.")]
        [SerializeField] private VoidEventChannelSO _runStarted;
        [Tooltip("Optional.")]
        [SerializeField] private VoidEventChannelSO _runEnded;
        [Tooltip("Optional. Results screen and save listen to this.")]
        [SerializeField] private LevelDataEventChannelSO _levelCompleted;

        private readonly ResetRegistry _registry = new ResetRegistry();
        private LevelState _currentState;
        private MotorSnapshot _runStartState;
        private int _maxRunTicks;
        private RunEndReason _endReason;
        private ISceneService _sceneService;
        private ISaveService _save;
        // Overlays (dialogue box, journal, pause menu) open right now; the level stays paused while any is open.
        private int _openOverlays;
        // True while the preview flyover plays: the world is frozen (time scale 0) and any button skips it.
        private bool _isPreviewing;
        // Solve clock (task 4.4b): physics ticks since run 1 began; runs from the first BeginRun to CompleteLevel.
        private int _solveTicks;
        private bool _isClockRunning;

        /// <summary>
        /// Raised on a tick boundary when a run is over, before anything is reset.
        /// Positions read here are the final positions of the run.
        /// </summary>
        public event Action<RunEndReason, Recording> OnRunEnded;

        /// <summary>Raised when the state changes. HUD and debug tools can listen to this.</summary>
        public event Action<LevelStateId> OnStateChanged;

        public LevelStateId CurrentStateId => _currentState.Id;
        public LevelDataSO LevelData => _levelData;
        public EchoManager Echoes => _echoManager;

        /// <summary>Wren. Enemies read it to pick their target (task 3.2).</summary>
        public PlayerController Player => _player;

        /// <summary>Wren's position right now. The playtest log records it at every run end.</summary>
        public Vector2 PlayerPosition => _player.transform.position;

        /// <summary>True while the level is paused (dialogue box, journal or pause menu open): time scale 0, gameplay input off.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>1 for the first run of the level. 0 before it starts.</summary>
        public int RunNumber { get; private set; }

        /// <summary>
        /// Seconds left before the current run ends by itself (GDD 4.1), counted in whole ticks.
        /// 0 when no run is recording. The HUD's time bar reads this.
        /// </summary>
        public float RunTimeLeft => _recorder.IsRecording
            ? Mathf.Max(0, _maxRunTicks - _recorder.CurrentTick) * Time.fixedDeltaTime
            : 0f;

        /// <summary>Echoes alive when Wren last reached the exit gate (the "echoes used" of the results screen).</summary>
        public int CompletedEchoes { get; private set; }

        /// <summary>Fewest echoes this level was ever completed with, this completion included.</summary>
        public int BestEchoes { get; private set; }

        /// <summary>True when the last completion beat an earlier record. False the first time.</summary>
        public bool IsNewBest { get; private set; }

        /// <summary>
        /// Seconds spent solving the level so far (task 4.4b): every run added up, dead runs and restarts
        /// included, pauses, dialogue, journal and the preview left out. Stops when Wren enters the exit gate.
        /// </summary>
        public float SolveTime => StarRating.TicksToSeconds(_solveTicks, Time.fixedDeltaTime);

        /// <summary>Solve time of the last completion, in seconds.</summary>
        public float CompletedTime { get; private set; }

        /// <summary>Stars (0–3) the last completion earned.</summary>
        public int CompletedStars { get; private set; }

        /// <summary>Fastest solve time ever on this level, this completion included. 0 when unknown.</summary>
        public float BestTime { get; private set; }

        /// <summary>Most stars ever earned on this level, this completion included.</summary>
        public int BestStars { get; private set; }

        /// <summary>True when the last completion beat an earlier time. False the first time.</summary>
        public bool IsNewBestTime { get; private set; }

        /// <summary>Number of IResettable objects found in the level.</summary>
        public int ResettableCount => _registry.Count;

        internal LevelState LoadingState { get; private set; }
        internal LevelState ReadyState { get; private set; }
        internal LevelState RunningState { get; private set; }
        internal LevelState EndingRunState { get; private set; }
        internal LevelState ResettingState { get; private set; }
        internal LevelState CompletedState { get; private set; }

        /// <summary>Whole ticks EndingRun waits before resetting.</summary>
        internal int EndDelayTicks { get; private set; }

        /// <summary>True while the screen is still fading in. False when started without Boot.</summary>
        internal bool IsSceneTransitioning => _sceneService != null && _sceneService.IsTransitioning;

        /// <summary>True while the level preview flyover plays (Ready waits for it).</summary>
        public bool IsPreviewing => _isPreviewing;

        // A level without echoes has no run time limit: nothing would be gained by ending the run.
        internal bool IsOutOfTime => _levelData.UsesEchoes && _recorder.CurrentTick >= _maxRunTicks;

        private void Awake()
        {
            LoadingState = new LevelLoadingState(this);
            ReadyState = new LevelReadyState(this);
            RunningState = new LevelRunningState(this);
            EndingRunState = new LevelEndingRunState(this);
            ResettingState = new LevelResettingState(this);
            CompletedState = new LevelCompletedState(this);
            _currentState = LoadingState;

            if (_levelData == null || _player == null || _recorder == null || _inputReader == null)
            {
                Debug.LogError($"{nameof(LevelManager)} needs Level Data, Input Reader, Player and Recorder.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnEndRunPressed += HandleEndRunPressed;
            _inputReader.OnDeleteEchoPressed += HandleDeleteEchoPressed;
            _inputReader.OnRestartPressed += HandleRestartPressed;
            _inputReader.OnAnyButtonPressed += HandleAnyButtonPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }

            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised += HandleOverlayToggled;
            }

            if (_journalToggled != null)
            {
                _journalToggled.OnRaised += HandleOverlayToggled;
            }

            if (_pauseToggled != null)
            {
                _pauseToggled.OnRaised += HandleOverlayToggled;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnEndRunPressed -= HandleEndRunPressed;
            _inputReader.OnDeleteEchoPressed -= HandleDeleteEchoPressed;
            _inputReader.OnRestartPressed -= HandleRestartPressed;
            _inputReader.OnAnyButtonPressed -= HandleAnyButtonPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
            }

            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised -= HandleOverlayToggled;
            }

            if (_journalToggled != null)
            {
                _journalToggled.OnRaised -= HandleOverlayToggled;
            }

            if (_pauseToggled != null)
            {
                _pauseToggled.OnRaised -= HandleOverlayToggled;
            }

            _openOverlays = 0;

            // Leaving the level mid-preview (F5) must unfreeze time and stop listening to every button.
            if (_isPreviewing)
            {
                EndPreview();
            }

            // Leaving the level while paused (e.g. F5 during a dialogue) must not freeze the next scene.
            if (IsPaused)
            {
                IsPaused = false;
                Time.timeScale = 1f;
            }
        }

        // Start runs after every Awake, so all resettables are ready to capture.
        private void Start()
        {
            if (_echoManager != null && _levelData.UsesEchoes)
            {
                _echoManager.Initialize(_levelData.MaxEchoes);
            }

            _registry.CollectFromScene(gameObject.scene);
            _registry.CaptureAll();
            // Optional: missing when Play From Boot is off, then the first run starts at once
            // and nothing is saved. Read before Ready, whose preview waits for the fade-in.
            ServiceLocator.TryGet(out _sceneService);
            ServiceLocator.TryGet(out _save);
            ChangeState(ReadyState);
        }

        // Update, not FixedUpdate: the preview runs while time scale is 0, when no physics step happens.
        private void Update()
        {
            if (!_isPreviewing)
            {
                return;
            }

            if (!_preview.Tick(Time.unscaledDeltaTime, IsSceneTransitioning))
            {
                EndPreview();
            }
        }

        private void FixedUpdate()
        {
            // FixedUpdate does not run while paused (time scale 0), so pauses never reach the clock.
            if (_isClockRunning)
            {
                _solveTicks++;
            }

            // Chained transitions (e.g. EndingRun → Resetting → Running) all happen in this
            // step, before the player, echoes and motors run their FixedUpdate.
            for (int i = 0; i < MaxTransitionsPerTick; i++)
            {
                LevelState next = _currentState.FixedTick();
                if (next == _currentState)
                {
                    return;
                }

                ChangeState(next);
            }

            Debug.LogError($"{nameof(LevelManager)}: too many state changes in one tick.", this);
        }

        /// <summary>
        /// Called by the exit gate when Wren presses E in it (task 4.1c). Only a run in progress can complete:
        /// a dead Wren sliding into the gate (EndingRun) does not count.
        /// </summary>
        public void RequestComplete()
        {
            if (_currentState != RunningState)
            {
                return;
            }

            ChangeState(CompletedState);
        }

        /// <summary>
        /// Starts the level over from run 1, all echoes cleared, like R. Works from Running, EndingRun and
        /// Completed (the results screen's Replay). The reset waits for the next tick boundary.
        /// </summary>
        public void RequestRestart()
        {
            RequestDiscardRun(RunEndReason.RestartPressed);
        }

        /// <summary>
        /// Dev tool for the desync test (task 1.13): throws the current run away without
        /// touching the echoes, so the next run replays exactly the same echoes again.
        /// </summary>
        public void RequestDebugReplay()
        {
            RequestDiscardRun(RunEndReason.DebugReplay);
        }

        /// <summary>Stores why and how many ticks later the current run ends.</summary>
        internal void SetEndRequest(RunEndReason reason, int delayTicks)
        {
            _endReason = reason;
            EndDelayTicks = delayTicks;
        }

        /// <summary>Starts recording and restarts every echo, on the current tick boundary.</summary>
        internal void BeginRun()
        {
            RunNumber++;
            // The clock starts with the first run and keeps going through every later one (deaths, Q, R).
            _isClockRunning = true;
            _runStartState = _player.Motor.CaptureSnapshot();
            _recorder.BeginRecording(_levelData.MaxRunDuration);
            _maxRunTicks = Mathf.CeilToInt(_levelData.MaxRunDuration / Time.fixedDeltaTime);

            if (_echoManager != null)
            {
                _echoManager.PlayAll();
            }

            if (_runStarted != null)
            {
                _runStarted.Raise();
            }
        }

        /// <summary>
        /// Stops recording, hands the finished run to listeners, then updates the echoes:
        /// a normal end adds a new echo (FIFO), Q removes the newest one, R removes all.
        /// </summary>
        internal void FinishRun()
        {
            Recording recording = _recorder.EndRecording();
            // Null after a completed level: that run already ended (and was reported) in CompleteLevel.
            if (recording != null)
            {
                OnRunEnded?.Invoke(_endReason, recording);
            }

            UpdateEchoes(recording);

            if (_endReason == RunEndReason.RestartPressed)
            {
                // The level starts over, so the next run is run 1 again.
                RunNumber = 0;
            }

            if (_runEnded != null)
            {
                _runEnded.Raise();
            }
        }

        /// <summary>
        /// Ends the winning run: stops recording, stops Wren and announces the result.
        /// The run never becomes an echo. Echoes keep replaying in the background.
        /// </summary>
        internal void CompleteLevel()
        {
            _endReason = RunEndReason.LevelCompleted;
            _isClockRunning = false;
            Recording recording = _recorder.EndRecording();
            OnRunEnded?.Invoke(_endReason, recording);
            _player.Finish();

            int echoCount = _echoManager != null ? _echoManager.Count : 0;
            float seconds = SolveTime;
            int stars = _levelData.RateStars(seconds);
            Debug.Log($"[Level] {_levelData.DisplayName} completed on run {RunNumber} with {echoCount} echo(es), par {_levelData.Par}, "
                      + $"in {seconds:0.00} s ({stars} star(s)).", this);
            SaveCompletion(echoCount, seconds, stars);

            if (_levelCompleted != null)
            {
                _levelCompleted.Raise(_levelData);
            }
        }

        /// <summary>
        /// Pauses or resumes the level. Time scale 0 stops FixedUpdate, so no tick runs while paused:
        /// the recording, the run timer and every echo stop on the same tick and go on from the next
        /// one, which keeps echoes in sync. The tick that opened the dialogue finishes first.
        /// </summary>
        public void SetPaused(bool isPaused)
        {
            if (IsPaused == isPaused)
            {
                return;
            }

            IsPaused = isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
            // Ready keeps input off until the screen has faded in, Completed keeps it off for the results screen;
            // every other state takes input.
            bool isInputState = _currentState != LoadingState && _currentState != ReadyState && _currentState != CompletedState;
            SetGameplayInput(!isPaused && isInputState);
        }

        /// <summary>
        /// Turns gameplay input on or off (Ready state holds it off while the screen fades in).
        /// Stays off while paused; SetPaused turns it back on.
        /// </summary>
        internal void SetGameplayInput(bool isOn)
        {
            if (isOn && !IsPaused)
            {
                _inputReader.EnableGameplayInput();
            }
            else
            {
                _inputReader.DisableGameplayInput();
            }
        }


        /// <summary>
        /// Starts the preview flyover if the level has one and is bigger than a screen, freezing the world
        /// (time scale 0) until it ends. Called once per level load, from Ready, never on a reset.
        /// </summary>
        internal void BeginPreview()
        {
            if (_preview == null || !_preview.Begin())
            {
                return;
            }

            _isPreviewing = true;
            Time.timeScale = 0f;
            _inputReader.EnableAnyButtonInput();
        }

        private void EndPreview()
        {
            _isPreviewing = false;
            _inputReader.DisableAnyButtonInput();
            // Ready keeps gameplay input off and overlays cannot open, so nothing else holds time at 0.
            Time.timeScale = IsPaused ? 0f : 1f;
        }

        private void HandleAnyButtonPressed()
        {
            if (!_isPreviewing)
            {
                return;
            }

            _preview.Skip();
            EndPreview();
        }

        /// <summary>Puts every IResettable in the level back into its starting state.</summary>
        internal void ResetLevel()
        {
            _registry.RestoreAll();
        }

        // Once per completed level, so writing the file here is fine even though it runs inside a tick.
        // Without a save (Play From Boot off) the best is only this completion.
        private void SaveCompletion(int echoCount, float seconds, int stars)
        {
            CompletedEchoes = echoCount;
            BestEchoes = echoCount;
            IsNewBest = false;
            CompletedTime = seconds;
            CompletedStars = stars;
            BestTime = seconds;
            BestStars = stars;
            IsNewBestTime = false;
            if (_save == null)
            {
                return;
            }

            LevelRecord previous = _save.Data.GetRecord(_levelData.LevelId);
            if (previous != null)
            {
                IsNewBest = echoCount < previous.BestEchoes;
                BestEchoes = Mathf.Min(previous.BestEchoes, echoCount);
                // A record from before task 4.4b has no time: this one is the first, not a new best.
                if (previous.HasTime)
                {
                    IsNewBestTime = seconds < previous.BestTime;
                    BestTime = Mathf.Min(previous.BestTime, seconds);
                }

                BestStars = Mathf.Max(previous.BestStars, stars);
            }

            if (_save.Data.RecordCompletion(_levelData.LevelId, echoCount, seconds, stars))
            {
                _save.Save();
            }
        }

        private void UpdateEchoes(Recording recording)
        {
            // A level without echoes keeps no runs (e.g. a death in 1-1 just starts over).
            if (_echoManager == null || !_levelData.UsesEchoes)
            {
                return;
            }

            switch (_endReason)
            {
                case RunEndReason.DeleteEchoPressed:
                    _echoManager.RemoveNewest();
                    break;
                case RunEndReason.RestartPressed:
                    _echoManager.Clear();
                    break;
                case RunEndReason.DebugReplay:
                    // Same echoes again, nothing added or removed.
                    break;
                default:
                    // Each echo keeps the state its own run started from.
                    _echoManager.AddEcho(recording, _runStartState);
                    break;
            }
        }

        // Counts open overlays, so closing one while another is still open keeps the level paused.
        private void HandleOverlayToggled(bool isOpen)
        {
            _openOverlays = Mathf.Max(0, _openOverlays + (isOpen ? 1 : -1));
            SetPaused(_openOverlays > 0);
        }

        private void HandleEndRunPressed()
        {
            // No echoes in this level, so F has nothing to make.
            if (!_levelData.UsesEchoes)
            {
                return;
            }

            RequestEndRun(RunEndReason.EndRunPressed, 0);
        }

        private void HandleDeleteEchoPressed()
        {
            // Nothing to delete: keep playing instead of throwing the run away.
            if (_echoManager == null || _echoManager.Count == 0)
            {
                return;
            }

            RequestDiscardRun(RunEndReason.DeleteEchoPressed);
        }

        private void HandleRestartPressed()
        {
            RequestDiscardRun(RunEndReason.RestartPressed);
        }

        private void HandlePlayerDied()
        {
            // The death's Stop command is stamped on the next tick, so the run must
            // record at least that tick before it ends (see CommandRecorder).
            int delayTicks = Mathf.Max(1, Mathf.RoundToInt(_deathResetDelay / Time.fixedDeltaTime));
            RequestEndRun(RunEndReason.PlayerDied, delayTicks);
        }

        private void RequestEndRun(RunEndReason reason, int delayTicks)
        {
            // Only a running run can end; a second request (e.g. F while dead) is ignored.
            if (_currentState != RunningState)
            {
                return;
            }

            SetEndRequest(reason, delayTicks);
            ChangeState(EndingRunState);
        }

        /// <summary>
        /// Q and R throw the current run away, so they also work while Wren lies dead
        /// (the death run then never becomes an echo). A restart also leaves a completed level (Replay).
        /// The reset still waits for the next tick boundary, like every other run end.
        /// </summary>
        private void RequestDiscardRun(RunEndReason reason)
        {
            bool canDiscard = _currentState == RunningState
                || _currentState == EndingRunState
                || (_currentState == CompletedState && reason == RunEndReason.RestartPressed);
            if (!canDiscard)
            {
                return;
            }

            // Replay from the results screen is a fresh attempt: the clock starts again from zero with run 1.
            if (_currentState == CompletedState)
            {
                _solveTicks = 0;
            }

            SetEndRequest(reason, 0);
            ChangeState(EndingRunState);
        }

        private void ChangeState(LevelState next)
        {
            _currentState.Exit();
            _currentState = next;
            _currentState.Enter();
            OnStateChanged?.Invoke(_currentState.Id);
        }
    }
}