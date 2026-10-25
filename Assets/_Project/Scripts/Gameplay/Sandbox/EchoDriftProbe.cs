using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: logs every finished run, then measures how far the newest echo stops
    /// from where the player stopped in that run. 0 px means a perfect replay.
    /// A run ended by F or time: compares the player's position when the run ended with the
    /// echo's position on its first tick after the recording.
    /// A run ended by a hazard: compares where and on which tick the player died with where
    /// and on which tick the echo vanished. Both are read by the HazardSensor before the motor moves.
    /// </summary>
    public class EchoDriftProbe : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [SerializeField] private CharacterMotor _playerMotor;
        [Tooltip("Optional. Without it only the run summary is logged.")]
        [SerializeField] private EchoManager _echoManager;
        [Tooltip("Optional. Needed to check echoes of runs that ended on a hazard.")]
        [SerializeField] private PlayerController _player;
        [Tooltip("Optional. Needed to compare the death tick with the vanish tick.")]
        [SerializeField] private CommandRecorder _recorder;

        private Vector2 _playerEndPosition;
        private Vector2 _playerDeathPosition;
        private int _playerDeathTick;
        private int _measuredRun;
        private bool _isWaitingForEcho;
        private bool _isWaitingForVanish;

        private void OnEnable()
        {
            _levelManager.OnRunEnded += HandleRunEnded;
            if (_echoManager != null)
            {
                _echoManager.OnEchoFinished += HandleEchoFinished;
                _echoManager.OnEchoVanished += HandleEchoVanished;
                _echoManager.OnEchoCountChanged += HandleEchoCountChanged;
            }

            if (_player != null)
            {
                _player.OnStateChanged += HandlePlayerStateChanged;
            }
        }

        private void OnDisable()
        {
            _levelManager.OnRunEnded -= HandleRunEnded;
            if (_echoManager != null)
            {
                _echoManager.OnEchoFinished -= HandleEchoFinished;
                _echoManager.OnEchoVanished -= HandleEchoVanished;
                _echoManager.OnEchoCountChanged -= HandleEchoCountChanged;
            }

            if (_player != null)
            {
                _player.OnStateChanged -= HandlePlayerStateChanged;
            }
        }

        private void HandlePlayerStateChanged(PlayerStateId state)
        {
            if (state != PlayerStateId.Dead)
            {
                return;
            }

            _playerDeathPosition = _playerMotor.Position;
            _playerDeathTick = _recorder != null ? _recorder.CurrentTick : -1;
        }

        private void HandleRunEnded(RunEndReason reason, Recording recording)
        {
            float seconds = recording.TickCount * Time.fixedDeltaTime;
            string result = reason.CreatesEcho() ? "new echo" : "thrown away";
            Debug.Log($"[Level] Run {_levelManager.RunNumber} ended ({reason}, {result}): {recording.Count} commands, last tick {recording.LastTick} ({seconds:0.00}s).");

            // Only a kept run has an echo to compare against. The echo of a death replays
            // the death too, so it vanishes on the hazard instead of finishing its recording.
            bool isDeath = reason == RunEndReason.PlayerDied && _player != null;
            _isWaitingForEcho = reason.CreatesEcho() && !isDeath;
            _isWaitingForVanish = reason.CreatesEcho() && isDeath;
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

        private void HandleEchoVanished(EchoController echo)
        {
            if (!_isWaitingForVanish || echo != _echoManager.Newest)
            {
                Debug.Log($"[Echo] {echo.name} vanished on a hazard at tick {echo.CurrentTick}.");
                return;
            }

            _isWaitingForVanish = false;
            float errorPixels = Vector2.Distance(echo.Motor.Position, _playerDeathPosition) * PixelsPerUnit;
            Debug.Log($"[Echo] {echo.name} (run {_measuredRun}) vanished on a hazard at tick {echo.CurrentTick} (player died at tick {_playerDeathTick}). Distance from the player's death position: {errorPixels:0.000} px.");
        }
    }
}
