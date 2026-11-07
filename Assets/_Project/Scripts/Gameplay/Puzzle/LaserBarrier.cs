using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// A laser fence (GDD 6, Khu 2): while the beam is on, touching it kills Wren and makes an echo vanish;
    /// a signal switches it off (or, with Invert, switches it on).
    /// The root is the hazard: a trigger BoxCollider2D on the Hazard layer plus a Hazard component, so every
    /// character's HazardSensor finds it like a spike. Turning the beam off just disables that collider, and
    /// the next sensor check (once per tick) no longer sees it: the same run always meets the beam on the same tick.
    /// Root scale sets the length (vertical prefab: Y; horizontal prefab: X). Children with PixelSpriteFit keep
    /// the pixels square: "Housing" (emitters at both ends, always shown) and "Beam" (hidden while off).
    /// The glow is a URP Light 2D, kept as a Behaviour because this assembly does not reference URP.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class LaserBarrier : SignalReceiver
    {
        [Header("Laser")]
        [Tooltip("Off: a signal switches the beam OFF (GDD default). On: a signal switches the beam ON.")]
        [SerializeField] private bool _invert;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _beam;
        [Tooltip("Light 2D glow, switched with the beam.")]
        [SerializeField] private Behaviour _glow;
        [Tooltip("Beam brightness pulse per second (visual only).")]
        [SerializeField, Min(0f)] private float _pulseSpeed = 6f;
        [Tooltip("Lowest alpha of the pulse.")]
        [SerializeField, Range(0f, 1f)] private float _pulseMinAlpha = 0.7f;

        private Collider2D _hazardArea;
        private Color _beamColor;

        /// <summary>True while the beam is on and deadly.</summary>
        public bool IsBeamOn { get; private set; }

        protected override void Awake()
        {
            _hazardArea = GetComponent<Collider2D>();
            if (_beam != null)
            {
                _beamColor = _beam.color;
            }

            if (_glow != null)
            {
                // A point light should stay round however long the laser is stretched.
                Vector3 scale = transform.lossyScale;
                if (!Mathf.Approximately(scale.x, 0f) && !Mathf.Approximately(scale.y, 0f))
                {
                    _glow.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f);
                }
            }

            base.Awake();
        }

        // Visual only: never touches the collider, so it cannot change gameplay.
        private void Update()
        {
            if (!IsBeamOn || _beam == null)
            {
                return;
            }

            float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * _pulseSpeed * Mathf.PI * 2f);
            Color color = _beamColor;
            color.a *= Mathf.Lerp(_pulseMinAlpha, 1f, wave);
            _beam.color = color;
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            IsBeamOn = _invert ? isActive : !isActive;
            _hazardArea.enabled = IsBeamOn;

            if (_beam != null)
            {
                _beam.enabled = IsBeamOn;
                _beam.color = _beamColor;
            }

            if (_glow != null)
            {
                _glow.enabled = IsBeamOn;
            }
        }
    }
}
