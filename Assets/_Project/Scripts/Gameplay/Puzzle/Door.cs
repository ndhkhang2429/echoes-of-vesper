using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Opens while its signal is on, closes when it is off (GDD 6).
    /// Graybox version: opening switches the solid collider off and fades the sprite;
    /// the slide animation comes with the real art.
    /// The collider changes before the motors run, so every character sees the same door state in a tick.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Door : SignalReceiver
    {
        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Sprite alpha multiplier while open, so the door frame stays readable.")]
        [SerializeField, Range(0f, 1f)] private float _openAlpha = 0.2f;

        private Collider2D _blocker;
        private Color _closedColor;

        public bool IsOpen => IsActive;

        protected override void Awake()
        {
            _blocker = GetComponent<Collider2D>();
            if (_renderer != null)
            {
                _closedColor = _renderer.color;
            }

            base.Awake();
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            _blocker.enabled = !isActive;

            if (_renderer != null)
            {
                Color color = _closedColor;
                if (isActive)
                {
                    color.a *= _openAlpha;
                }

                _renderer.color = color;
            }
        }
    }
}
