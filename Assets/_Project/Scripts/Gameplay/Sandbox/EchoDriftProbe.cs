using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: logs every finished run, then measures how far the newest echo stops
    /// from where the player was when that run ended. 0 px means a perfect replay.
    /// Both positions are read on a tick boundary (LevelManager.OnRunEnded and the
    /// echo's first tick after the recording), so they describe the same physics step.
    /// </summary>
    public class EchoDriftProbe : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [SerializeField] private CharacterMotor _playerMotor;
        [Tooltip("Optional. Without it only the run summary is logged.")]
        [SerializeField] private EchoManager _echoManager;

        private Vector2 _playerEndPosition;
        private int _measuredRun;
        private bool _isWaitingForEcho;

        private void OnEnable()
        {
            _levelManager.OnRunEnded += HandleRunEnded;
            if (_echoManager != null)
            {
                _echoManager.OnEchoFinished += HandleEchoFinished;
                _echoManager.OnEchoCountChanged += HandleEchoCountChanged;
            }
        }

        private void OnDisable()
        {
            _levelManager.OnRunEnded -= HandleRunEnded;
            if (_echoManager != null)
            {
                _echoManager.OnEchoFinished -= HandleEchoFinished;
                _echoManager.OnEchoCountChanged -= HandleEchoCountChanged;
            }
        }

        private void HandleRunEnded(RunEndReason reason, Recording recording)
        {
            float seconds = recording.TickCount * Time.fixedDeltaTime;
            string result = reason.CreatesEcho() ? "new echo" : "thrown away";
            Debug.Log($"[Level] Run {_levelManager.RunNumber} ended ({reason}, {result}): {recording.Count} commands, last tick {recording.LastTick} ({seconds:0.00}s).");

            // Only a kept run has an echo to compare against.
            _isWaitingForEcho = reason.CreatesEcho();
            _playerEndPosition = _playerMotor.Position;
            _measuredRun = _levelManager.RunNumber;
        }

        private void HandleEchoCountChanged(int count)
        {
            Debug.Log($"[Echo] Echoes: {count}/{_echoManager.MaxEchoes}.");
        }

        private void HandleEchoFinished(EchoController echo)
        {
            // Older echoes replay older runs; only the newest one replays the run just measured.
            if (!_isWaitingForEcho || echo != _echoManager.Newest)
            {
                return;
            }

            _isWaitingForEcho = false;
            float errorPixels = Vector2.Distance(echo.Motor.Position, _playerEndPosition) * PixelsPerUnit;
            Debug.Log($"[Echo] {echo.name} (run {_measuredRun}) finished at tick {echo.CurrentTick - 1}. Distance from the player's end position: {errorPixels:0.000} px.");
        }
    }
}