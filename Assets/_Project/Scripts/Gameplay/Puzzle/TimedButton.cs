using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// On for a few seconds after Wren or an echo touches it (GDD 6). The rule lives in ButtonTimer.
    /// Polls its trigger area once per tick with an overlap query, like PressurePlate, and for the same
    /// reasons: resets teleport without exit callbacks, and the same positions give the same answer every run.
    /// Same execution order as PressurePlate (-50): after LevelManager, before controllers, echoes and motors.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Collider2D))]
    public class TimedButton : SignalSource
    {
        private const int OverlapCapacity = 8;

        [Header("Timing")]
        [Tooltip("Seconds the button stays on after one press. Touching again does not extend it.")]
        [SerializeField, Min(0.1f)] private float _activeDuration = 3f;

        [Header("Detection")]
        [Tooltip("Layers that press the button: Player and Echo.")]
        [SerializeField] private LayerMask _pressedBy;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Color _releasedColor = new Color(0.55f, 0.25f, 0.3f);
        [SerializeField] private Color _pressedColor = new Color(0.4f, 0.9f, 1f);
        [Tooltip("Optional child that shrinks along X as the time runs out.")]
        [SerializeField] private Transform _timerBar;

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private Collider2D _area;
        private ContactFilter2D _filter;
        private ButtonTimer _timer;
        private Vector3 _timerBarFullScale;

        private void Awake()
        {
            _area = GetComponent<Collider2D>();
            if (!_area.isTrigger)
            {
                Debug.LogWarning($"{name}: the button's collider should be a trigger.", this);
            }

            _filter = new ContactFilter2D();
            _filter.SetLayerMask(_pressedBy);
            _filter.useTriggers = false;

            // Converted once, so the window is a whole number of ticks and identical every run.
            _timer = new ButtonTimer(Mathf.Max(1, Mathf.RoundToInt(_activeDuration / Time.fixedDeltaTime)));

            if (_timerBar != null)
            {
                _timerBarFullScale = _timerBar.localScale;
            }
        }

        private void FixedUpdate()
        {
            SetActive(_timer.Tick(_area.Overlap(_filter, _overlaps) > 0));
            UpdateTimerBar();
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <inheritdoc />
        public override void CaptureState()
        {
            base.CaptureState();
            UpdateTimerBar();
        }

        /// <inheritdoc />
        public override void RestoreState()
        {
            _timer.Reset();
            base.RestoreState();
            UpdateTimerBar();
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            if (_renderer != null)
            {
                _renderer.color = isActive ? _pressedColor : _releasedColor;
            }
        }

        private void UpdateTimerBar()
        {
            if (_timerBar == null)
            {
                return;
            }

            Vector3 scale = _timerBarFullScale;
            scale.x *= _timer.Remaining01;
            _timerBar.localScale = scale;
        }
    }
}
