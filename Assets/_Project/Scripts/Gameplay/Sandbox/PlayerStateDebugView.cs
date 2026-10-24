using EchoGame.Core.Events;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: tints the graybox sprite by player state and logs state changes,
    /// so the state machine can be checked before real animations exist.
    /// </summary>
    public class PlayerStateDebugView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController _player;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private VoidEventChannelSO _playerDied;

        [Header("Colors")]
        [SerializeField] private Color _idleColor = Color.white;
        [SerializeField] private Color _runColor = new Color(0.4f, 0.9f, 1f);
        [SerializeField] private Color _jumpColor = new Color(0.5f, 1f, 0.4f);
        [SerializeField] private Color _fallColor = new Color(1f, 0.8f, 0.3f);
        [SerializeField] private Color _deadColor = new Color(1f, 0.25f, 0.25f);

        [SerializeField] private bool _logChanges = true;

        private void OnEnable()
        {
            _player.OnStateChanged += HandleStateChanged;
            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }
        }

        private void OnDisable()
        {
            _player.OnStateChanged -= HandleStateChanged;
            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
            }
        }

        private void HandleStateChanged(PlayerStateId state)
        {
            _renderer.color = GetColor(state);
            if (_logChanges)
            {
                Debug.Log($"[Player] State: {state}", this);
            }
        }

        private void HandlePlayerDied()
        {
            Debug.Log("[Player] EVT_PlayerDied received.", this);
        }

        private Color GetColor(PlayerStateId state)
        {
            switch (state)
            {
                case PlayerStateId.Run: return _runColor;
                case PlayerStateId.Jump: return _jumpColor;
                case PlayerStateId.Fall: return _fallColor;
                case PlayerStateId.Dead: return _deadColor;
                default: return _idleColor;
            }
        }
    }
}
