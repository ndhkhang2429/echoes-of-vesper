using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: logs every finished run, then measures how far the echo stops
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
        [SerializeField] private EchoController _echo;

        private Vector2 _playerEndPosition;
        private int _measuredRun;

        private void OnEnable()
        {
            _levelManager.OnRunEnded += HandleRunEnded;
            if (_echo != null)
            {
                _echo.OnPlaybackFinished += HandleEchoFinished;
            }
        }

        private void OnDisable()
        {
            _levelManager.OnRunEnded -= HandleRunEnded;
            if (_echo != null)
            {
                _echo.OnPlaybackFinished -= HandleEchoFinished;
            }
        }

        private void HandleRunEnded(RunEndReason reason, Recording recording)
        {
            _playerEndPosition = _playerMotor.Position;
            _measuredRun = _levelManager.RunNumber;

            float seconds = recording.TickCount * Time.fixedDeltaTime;
            Debug.Log($"[Level] Run {_measuredRun} ended ({reason}): {recording.Count} commands, last tick {recording.LastTick} ({seconds:0.00}s).");
        }

        private void HandleEchoFinished()
        {
            float errorPixels = Vector2.Distance(_echo.Motor.Position, _playerEndPosition) * PixelsPerUnit;
            Debug.Log($"[Echo] Replay of run {_measuredRun} finished at tick {_echo.CurrentTick - 1}. Distance from the player's end position: {errorPixels:0.000} px.");
        }
    }
}
