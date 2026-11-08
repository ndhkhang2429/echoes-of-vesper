using System.Collections.Generic;
using EchoGame.Gameplay.Environment;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// One enemy bullet, kept in its shooter's pool (made once at level load, never during play).
    /// A trigger on the Hazard layer, so a character's HazardSensor treats it like spikes (Wren dies, an echo vanishes).
    /// Has no FixedUpdate of its own: the shooter steps its bullets in a fixed order at the start of its tick,
    /// so the result never depends on the order Unity happens to run scripts in.
    /// Hitting Wren or an echo: the bullet stays for that tick (so the target's sensor finds it), then disappears;
    /// an echo in front therefore shields Wren. Hitting a wall (Ground layer) or flying its full range: gone at once.
    /// While unused the GameObject stays active but the hitbox and sprite are off (no SetActive cost).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        private const int OverlapCapacity = 4;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _visual;
        [Tooltip("Tick if the bullet art points to the left (Warped City 2 enemy-shoot); untick if it points right (Warped City shot).")]
        [SerializeField] private bool _spriteFacesLeft = true;
        [Tooltip("Optional. Played where the bullet hits something.")]
        [SerializeField] private OneShotFlipbook _hitEffect;

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private Rigidbody2D _body;
        private Collider2D _hitbox;
        private ContactFilter2D _targetFilter;
        private ContactFilter2D _wallFilter;
        private Vector2 _position;
        private Vector2 _stepPerTick;
        private float _distanceLeft;
        private bool _isHitPending;

        /// <summary>True from Launch until it hits something or runs out of range.</summary>
        public bool IsFlying { get; private set; }

        /// <summary>Physics position of the bullet.</summary>
        public Vector2 Position => _position;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _hitbox = GetComponent<Collider2D>();
            Hide();
        }

        /// <summary>Called once by the shooter right after creating the bullet.</summary>
        public void Initialize(LayerMask targets, LayerMask walls)
        {
            _targetFilter = new ContactFilter2D();
            _targetFilter.SetLayerMask(targets);
            _targetFilter.useTriggers = false;
            _wallFilter = new ContactFilter2D();
            _wallFilter.SetLayerMask(walls);
            _wallFilter.useTriggers = false;
        }

        /// <summary>Fires from <paramref name="from"/>, moving <paramref name="stepPerTick"/> units every tick, for at most <paramref name="range"/> units.</summary>
        public void Launch(Vector2 from, Vector2 stepPerTick, float range)
        {
            _position = from;
            // Move both so the interpolated Transform does not slide from the bullet's last spot.
            transform.position = new Vector3(from.x, from.y, transform.position.z);
            _body.position = from;
            _stepPerTick = stepPerTick;
            _distanceLeft = range;
            _isHitPending = false;
            IsFlying = true;
            _hitbox.enabled = true;
            if (_visual != null)
            {
                _visual.enabled = true;
                _visual.flipX = _spriteFacesLeft ? stepPerTick.x > 0f : stepPerTick.x < 0f;
            }

            if (_hitEffect != null)
            {
                _hitEffect.Stop();
            }
        }

        /// <summary>One tick of flight. Called by the shooter, before the characters' hazard sensors run.</summary>
        public void Step()
        {
            if (!IsFlying)
            {
                return;
            }

            if (_isHitPending)
            {
                Finish(true);
                return;
            }

            if (_hitbox.Overlap(_targetFilter, _overlaps) > 0)
            {
                // Stay this tick: the target's HazardSensor (-60) still has to see the bullet.
                _isHitPending = true;
                return;
            }

            if (_hitbox.Overlap(_wallFilter, _overlaps) > 0)
            {
                Finish(true);
                return;
            }

            if (_distanceLeft <= 0f)
            {
                Finish(false);
                return;
            }

            float step = _stepPerTick.magnitude;
            _distanceLeft -= step;
            _position += _stepPerTick;
            _body.MovePosition(_position);
        }

        /// <summary>Puts the bullet away without any effect (start of a new run).</summary>
        public void Clear()
        {
            Hide();
            if (_hitEffect != null)
            {
                _hitEffect.Stop();
            }
        }

        private void Finish(bool showHit)
        {
            Hide();
            if (showHit && _hitEffect != null)
            {
                _hitEffect.Play();
            }
        }

        private void Hide()
        {
            IsFlying = false;
            _isHitPending = false;
            _hitbox.enabled = false;
            if (_visual != null)
            {
                _visual.enabled = false;
            }
        }
    }
}
