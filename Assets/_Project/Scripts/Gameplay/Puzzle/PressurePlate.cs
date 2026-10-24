using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// On while Wren or an echo stands on it (GDD 6).
    /// Checks its trigger area once per tick with an overlap query instead of counting
    /// OnTriggerEnter / Exit: a reset teleports characters without exit callbacks,
    /// and polling gives the same answer for the same positions every run.
    /// Runs after LevelManager (-100) and before controllers (0), echoes (50) and the motor (100),
    /// so it reads where everyone stood at the end of the previous physics step.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Collider2D))]
    public class PressurePlate : SignalSource
    {
        private const int OverlapCapacity = 8;

        [Header("Detection")]
        [Tooltip("Layers that press the plate: Player and Echo.")]
        [SerializeField] private LayerMask _pressedBy;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Color _releasedColor = new Color(0.55f, 0.25f, 0.3f);
        [SerializeField] private Color _pressedColor = new Color(1f, 0.85f, 0.3f);

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private Collider2D _area;
        private ContactFilter2D _filter;

        private void Awake()
        {
            _area = GetComponent<Collider2D>();
            if (!_area.isTrigger)
            {
                Debug.LogWarning($"{name}: the plate's collider should be a trigger.", this);
            }

            _filter = new ContactFilter2D();
            _filter.SetLayerMask(_pressedBy);
            _filter.useTriggers = false;
        }

        private void FixedUpdate()
        {
            SetActive(_area.Overlap(_filter, _overlaps) > 0);
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            if (_renderer != null)
            {
                _renderer.color = isActive ? _pressedColor : _releasedColor;
            }
        }
    }
}
