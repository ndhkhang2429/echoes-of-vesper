using EchoGame.Gameplay.Actors;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Flips on or off each time Wren or an echo presses E inside its trigger area (GDD 6).
    /// Has no FixedUpdate: the flip happens inside the interact command (Wren at order 0, echoes at 50),
    /// which is still before every motor (100), so doors react before anyone moves this tick.
    /// Wren and an echo pressing on the same tick flip it twice, so it ends where it was.
    /// Starts every run off, like every SignalSource.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Lever : SignalSource, IInteractable
    {
        [Header("Visuals")]
        [Tooltip("Pivot of the handle (child Handle). Rotated to show the state.")]
        [SerializeField] private Transform _handle;
        [SerializeField] private SpriteRenderer _handleRenderer;
        [SerializeField] private float _offAngle = 35f;
        [SerializeField] private float _onAngle = -35f;
        [SerializeField] private Color _offColor = new Color(0.55f, 0.25f, 0.3f);
        [SerializeField] private Color _onColor = new Color(1f, 0.85f, 0.3f);

        private void Awake()
        {
            if (!GetComponent<Collider2D>().isTrigger)
            {
                Debug.LogWarning($"{name}: the lever's collider should be a trigger.", this);
            }
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <inheritdoc />
        public void Interact(CharacterInteractor interactor)
        {
            SetActive(!IsActive);
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            if (_handle != null)
            {
                _handle.localRotation = Quaternion.Euler(0f, 0f, isActive ? _onAngle : _offAngle);
            }

            if (_handleRenderer != null)
            {
                _handleRenderer.color = isActive ? _onColor : _offColor;
            }
        }
    }
}
