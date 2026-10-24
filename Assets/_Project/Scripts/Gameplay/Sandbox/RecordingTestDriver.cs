using System.Text;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Input;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only stand-in for LevelManager (task 1.9): starts a run on Play,
    /// ends it on F or on death, logs what was recorded, and replays it on one echo
    /// from the state the run started in (task 1.7). The player is not reset yet (task 1.9).
    /// </summary>
    public class RecordingTestDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CommandRecorder _recorder;
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private CharacterMotor _playerMotor;
        [Tooltip("Optional. Replays each finished run.")]
        [SerializeField] private EchoController _echo;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _playerDied;

        [Header("Settings")]
        [Tooltip("Temporary. Comes from LevelDataSO.maxRunDuration in task 1.9.")]
        [SerializeField] private float _maxRunDuration = 60f;
        [Tooltip("Also print every recorded command.")]
        [SerializeField] private bool _logEachCommand = true;

        private const float PixelsPerUnit = 16f;

        private int _runNumber;
        private MotorSnapshot _runStartState;
        private Vector2 _playerEndPosition;

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnEndRunPressed += HandleEndRunPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }

            if (_echo != null)
            {
                _echo.OnPlaybackFinished += HandleEchoFinished;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnEndRunPressed -= HandleEndRunPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
            }

            if (_echo != null)
            {
                _echo.OnPlaybackFinished -= HandleEchoFinished;
            }
        }

        private void Start()
        {
            BeginRun();
        }

        private void HandleEndRunPressed()
        {
            if (_recorder.IsRecording)
            {
                EndRun("pressed F");
            }

            // The player keeps moving from where it is; real resetting comes in task 1.9.
            BeginRun();
        }

        private void HandlePlayerDied()
        {
            EndRun("player died");
        }

        private void BeginRun()
        {
            _runNumber++;
            _runStartState = _playerMotor.CaptureSnapshot();
            _recorder.BeginRecording(_maxRunDuration);
            Debug.Log($"[Recording] Run {_runNumber} started.");
        }

        private void EndRun(string reason)
        {
            Recording recording = _recorder.EndRecording();
            if (recording == null)
            {
                return;
            }

            float seconds = recording.TickCount * Time.fixedDeltaTime;
            Debug.Log($"[Recording] Run {_runNumber} ended ({reason}): {recording.Count} commands, last tick {recording.LastTick} ({seconds:0.00}s).");

            if (_logEachCommand && recording.Count > 0)
            {
                Debug.Log(Describe(recording));
            }

            if (_echo != null)
            {
                _playerEndPosition = _playerMotor.Position;
                _echo.Play(recording, _runStartState);
            }
        }

        private void HandleEchoFinished()
        {
            // 0 px means the echo landed exactly where the player was when the run ended.
            float errorPixels = Vector2.Distance(_echo.Motor.Position, _playerEndPosition) * PixelsPerUnit;
            Debug.Log($"[Echo] Replay finished at tick {_echo.CurrentTick - 1}. Distance from the player's end position: {errorPixels:0.000} px.");
        }

        private static string Describe(Recording recording)
        {
            var builder = new StringBuilder("[Recording] Commands:\n");
            for (int i = 0; i < recording.Count; i++)
            {
                TimedCommand timed = recording[i];
                builder.Append("  tick ").Append(timed.Tick).Append(": ").Append(timed.Command.GetType().Name);
                if (timed.Command is MoveCommand move)
                {
                    builder.Append(" (").Append(move.Direction).Append(')');
                }

                builder.Append('\n');
            }

            return builder.ToString();
        }
    }
}