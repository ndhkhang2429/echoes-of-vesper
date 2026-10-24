using System.Text;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Input;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only stand-in for LevelManager (task 1.9): starts a run on Play,
    /// ends it on F or on death, and logs what was recorded.
    /// </summary>
    public class RecordingTestDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CommandRecorder _recorder;
        [SerializeField] private InputReaderSO _inputReader;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _playerDied;

        [Header("Settings")]
        [Tooltip("Temporary. Comes from LevelDataSO.maxRunDuration in task 1.9.")]
        [SerializeField] private float _maxRunDuration = 60f;
        [Tooltip("Also print every recorded command.")]
        [SerializeField] private bool _logEachCommand = true;

        private int _runNumber;

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnEndRunPressed += HandleEndRunPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnEndRunPressed -= HandleEndRunPressed;
            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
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
