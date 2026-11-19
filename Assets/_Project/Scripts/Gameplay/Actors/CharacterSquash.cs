using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Squash and stretch for Wren and every echo (task 4.1 Juice).
    /// Stretches the sprite tall and thin when a jump starts and squashes it flat and wide on landing
    /// (stronger the faster the fall), then eases back to normal.
    /// Only scales the Visual child, whose pivot is at the feet, so the feet stay on the ground.
    /// The collider and Rigidbody2D live on the root and are never touched, so it cannot cause desync.
    /// Driven by the motor's OnJumped / OnLanded events, shared by Wren and echoes (same motor).
    /// Runs on scaled time, so a squash freezes while the game is paused. No allocations.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterSquash : MonoBehaviour
    {
        // Below this difference from 1 the scale snaps back to exactly 1.
        private const float SettleEpsilon = 0.002f;

        [Header("References")]
        [Tooltip("The child that holds the SpriteRenderer (pivot at the feet). Never the root.")]
        [SerializeField] private Transform _visual;

        [Header("Jump stretch")]
        [Tooltip("Height multiplier on the tick a jump starts. Width shrinks to keep the area.")]
        [SerializeField, Range(1f, 1.5f)] private float _jumpStretch = 1.15f;

        [Header("Landing squash")]
        [Tooltip("Landings slower than this (units/s) do not squash, e.g. stepping down a small ledge.")]
        [SerializeField, Min(0f)] private float _minLandSpeed = 3f;
        [Tooltip("Fall speed (units/s) that gives the full squash. Max fall speed is 18.")]
        [SerializeField, Min(0.1f)] private float _fullSquashSpeed = 18f;
        [Tooltip("Height multiplier at full squash. Width grows to keep the area.")]
        [SerializeField, Range(0.5f, 1f)] private float _maxLandSquash = 0.75f;
        [Tooltip("Height multiplier for the softest landing that still squashes.")]
        [SerializeField, Range(0.5f, 1f)] private float _minLandSquash = 0.92f;

        [Header("Recovery")]
        [Tooltip("How fast the shape returns to normal (higher = snappier). 18 is about 0.15 s.")]
        [SerializeField, Min(1f)] private float _recoverRate = 18f;

        private CharacterMotor _motor;
        private Vector3 _baseScale = Vector3.one;
        private float _heightScale = 1f;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            if (_visual != null)
            {
                _baseScale = _visual.localScale;
            }
        }

        private void OnEnable()
        {
            // Pooled echoes are enabled again for every run: start from the normal shape.
            _heightScale = 1f;
            Apply();
            _motor.OnJumped += HandleJumped;
            _motor.OnLanded += HandleLanded;
        }

        private void OnDisable()
        {
            _motor.OnJumped -= HandleJumped;
            _motor.OnLanded -= HandleLanded;
            _heightScale = 1f;
            Apply();
        }

        private void Update()
        {
            if (_heightScale == 1f)
            {
                return;
            }

            // Frame-rate independent ease back to 1.
            float t = 1f - Mathf.Exp(-_recoverRate * Time.deltaTime);
            _heightScale = Mathf.Lerp(_heightScale, 1f, t);
            if (Mathf.Abs(_heightScale - 1f) < SettleEpsilon)
            {
                _heightScale = 1f;
            }
            Apply();
        }

        private void HandleJumped()
        {
            _heightScale = _jumpStretch;
            Apply();
        }

        private void HandleLanded(float fallSpeed)
        {
            if (fallSpeed < _minLandSpeed)
            {
                return;
            }

            float strength = Mathf.InverseLerp(_minLandSpeed, _fullSquashSpeed, fallSpeed);
            _heightScale = Mathf.Lerp(_minLandSquash, _maxLandSquash, strength);
            Apply();
        }

        private void Apply()
        {
            if (_visual == null)
            {
                return;
            }

            // Keep the area roughly the same: taller means thinner, flatter means wider.
            float widthScale = 1f / _heightScale;
            _visual.localScale = new Vector3(_baseScale.x * widthScale, _baseScale.y * _heightScale, _baseScale.z);
        }
    }
}
