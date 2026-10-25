using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only desync test (task 1.13). Records where Wren stood on every tick of each run.
    /// "Start Desync Test" (component menu, Play Mode) then replays the newest echo
    /// RepeatCount times in a row with the same echoes, and compares the echo with Wren's
    /// original path on every tick, plus where and when it ended (finished or vanished).
    /// 0.000 px on every tick of every repeat means the replay is fully deterministic.
    /// Runs right after LevelManager (-100) and before hazards (-60) and plates (-50),
    /// so both paths are sampled at the start of the tick, before anything moves.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public class DesyncTestRunner : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [SerializeField] private PlayerController _player;
        [SerializeField] private CommandRecorder _recorder;
        [SerializeField] private EchoManager _echoManager;

        [Header("Test")]
        [Tooltip("How many times the newest echo is replayed.")]
        [SerializeField, Min(1)] private int _repeatCount = 20;
        [Tooltip("Largest drift in pixels that still counts as in sync.")]
        [SerializeField, Min(0f)] private float _tolerancePixels = 0.01f;

        // Wren's path in the run being played, and in the run the newest echo replays.
        private Vector2[] _livePath;
        private Vector2[] _referencePath;
        private int _liveLength;
        private int _referenceLength;
        private bool _hasReference;
        private bool _referenceIsDeath;
        private int _referenceEndTick;
        private Vector2 _referenceEndPosition;
        private int _liveDeathTick;

        private bool _isTesting;
        private bool _isIterationActive;
        private int _iteration;
        private float _iterationMaxPixels;
        private int _iterationMaxTick;
        private float _testMaxPixels;
        private float _testMaxEndPixels;
        private int _failedCount;

        private void Start()
        {
            // One slot per tick of the longest run, plus the tick after the last one.
            int capacity = Mathf.CeilToInt(_levelManager.LevelData.MaxRunDuration / Time.fixedDeltaTime) + 2;
            _livePath = new Vector2[capacity];
            _referencePath = new Vector2[capacity];
        }

        private void OnEnable()
        {
            _levelManager.OnRunEnded += HandleRunEnded;
            _player.OnStateChanged += HandlePlayerStateChanged;
            _echoManager.OnEchoFinished += HandleEchoFinished;
            _echoManager.OnEchoVanished += HandleEchoVanished;
        }

        private void OnDisable()
        {
            _levelManager.OnRunEnded -= HandleRunEnded;
            _player.OnStateChanged -= HandlePlayerStateChanged;
            _echoManager.OnEchoFinished -= HandleEchoFinished;
            _echoManager.OnEchoVanished -= HandleEchoVanished;
        }

        [ContextMenu("Start Desync Test")]
        private void StartTest()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[Desync] Enter Play Mode first.", this);
                return;
            }

            if (!_hasReference || _echoManager.Count == 0)
            {
                Debug.LogWarning("[Desync] Play one run and end it with F (or die) first, so there is an echo to test.", this);
                return;
            }

            if (_levelManager.CurrentStateId == LevelStateId.Completed)
            {
                Debug.LogWarning("[Desync] The level is completed. Press R, play a new run, end it with F, then start the test.", this);
                return;
            }

            _isTesting = true;
            _isIterationActive = false;
            _iteration = 0;
            _testMaxPixels = 0f;
            _testMaxEndPixels = 0f;
            _failedCount = 0;
            Debug.Log($"[Desync] Test started: replaying {_echoManager.Newest.name} {_repeatCount} times with {_echoManager.Count} echo(es). Do not touch the keyboard.", this);
            _levelManager.RequestDebugReplay();
        }

        private void FixedUpdate()
        {
            if (_livePath == null)
            {
                return;
            }

            if (_recorder.IsRecording)
            {
                int tick = _recorder.CurrentTick;
                if (tick < _livePath.Length)
                {
                    _livePath[tick] = _player.Motor.Position;
                    _liveLength = tick + 1;
                }
            }

            if (_isIterationActive)
            {
                MeasureNewestEcho();
            }
        }

        private void MeasureNewestEcho()
        {
            EchoController echo = _echoManager.Newest;
            if (echo == null || !echo.IsPlaying)
            {
                return;
            }

            int tick = echo.CurrentTick;
            if (tick >= _referenceLength)
            {
                return;
            }

            float pixels = Vector2.Distance(echo.Motor.Position, _referencePath[tick]) * PixelsPerUnit;
            if (pixels > _iterationMaxPixels)
            {
                _iterationMaxPixels = pixels;
                _iterationMaxTick = tick;
            }
        }

        private void HandlePlayerStateChanged(PlayerStateId state)
        {
            if (state == PlayerStateId.Dead)
            {
                _liveDeathTick = _recorder.CurrentTick;
            }
        }

        private void HandleRunEnded(RunEndReason reason, Recording recording)
        {
            if (reason == RunEndReason.DebugReplay)
            {
                if (_isTesting)
                {
                    // The next run starts on this same tick: a fresh repeat.
                    _isIterationActive = true;
                    _iterationMaxPixels = 0f;
                    _iterationMaxTick = 0;
                }

                return;
            }

            if (_isTesting)
            {
                _isTesting = false;
                _isIterationActive = false;
                Debug.LogWarning($"[Desync] Test stopped: the run ended with {reason} during the test.", this);
            }

            if (reason.CreatesEcho())
            {
                // This run becomes the newest echo: its path is what the echo must follow.
                Vector2[] swap = _referencePath;
                _referencePath = _livePath;
                _livePath = swap;
                _referenceLength = _liveLength;
                _referenceIsDeath = reason == RunEndReason.PlayerDied;
                _referenceEndTick = _referenceIsDeath ? _liveDeathTick : recording.LastTick;
                _referenceEndPosition = _player.Motor.Position;
                _hasReference = true;
            }
            else if (reason == RunEndReason.DeleteEchoPressed || reason == RunEndReason.RestartPressed)
            {
                // The newest echo is gone, so the stored path no longer matches it.
                _hasReference = false;
            }

            _liveLength = 0;
        }

        private void HandleEchoFinished(EchoController echo)
        {
            if (!_isIterationActive || echo != _echoManager.Newest)
            {
                return;
            }

            // Finishes on the tick after the last recorded one, before its motor moves.
            float endPixels = Vector2.Distance(echo.Motor.Position, _referenceEndPosition) * PixelsPerUnit;
            CompleteIteration(echo, "finished", echo.CurrentTick - 1, endPixels);
        }

        private void HandleEchoVanished(EchoController echo)
        {
            if (!_isIterationActive || echo != _echoManager.Newest)
            {
                return;
            }

            int tick = echo.CurrentTick;
            float endPixels = tick < _referenceLength
                ? Vector2.Distance(echo.Motor.Position, _referencePath[tick]) * PixelsPerUnit
                : float.PositiveInfinity;
            CompleteIteration(echo, "vanished", tick, endPixels);
        }

        private void CompleteIteration(EchoController echo, string howItEnded, int endTick, float endPixels)
        {
            _isIterationActive = false;
            _iteration++;

            bool isSameTick = endTick == _referenceEndTick;
            bool isPass = isSameTick && _iterationMaxPixels <= _tolerancePixels && endPixels <= _tolerancePixels;
            if (!isPass)
            {
                _failedCount++;
            }

            _testMaxPixels = Mathf.Max(_testMaxPixels, _iterationMaxPixels);
            _testMaxEndPixels = Mathf.Max(_testMaxEndPixels, endPixels);

            string expected = _referenceIsDeath ? "Wren died" : "Wren's last tick";
            Debug.Log($"[Desync] {_iteration}/{_repeatCount} {(isPass ? "OK" : "DESYNC")}: {echo.name} {howItEnded} at tick {endTick} ({expected}: {_referenceEndTick}), end drift {endPixels:0.000} px, max drift {_iterationMaxPixels:0.000} px at tick {_iterationMaxTick}.", this);

            if (_iteration < _repeatCount)
            {
                _levelManager.RequestDebugReplay();
                return;
            }

            _isTesting = false;
            string verdict = _failedCount == 0 ? "PASS" : $"FAIL ({_failedCount} repeat(s) out of sync)";
            Debug.Log($"[Desync] Test done, {verdict}: {_repeatCount} repeats over {_referenceLength} ticks, worst drift on any tick {_testMaxPixels:0.000} px, worst end drift {_testMaxEndPixels:0.000} px (tolerance {_tolerancePixels:0.000} px).", this);
        }
    }
}
