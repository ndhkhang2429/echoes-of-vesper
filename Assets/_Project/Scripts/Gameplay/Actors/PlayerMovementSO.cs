using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Movement tuning shared by the player and every echo.
    /// The motor reads these values every tick, so edits in Play Mode apply immediately.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMovement", menuName = "EchoGame/Settings/Player Movement")]
    public class PlayerMovementSO : ScriptableObject
    {
        [Header("Run")]
        [Tooltip("Top horizontal speed in units per second.")]
        [SerializeField, Min(0f)] private float _maxRunSpeed = 7f;
        [Tooltip("How fast the character reaches top speed on the ground (units/s²).")]
        [SerializeField, Min(0f)] private float _groundAcceleration = 90f;
        [Tooltip("How fast the character stops on the ground when no direction is held (units/s²).")]
        [SerializeField, Min(0f)] private float _groundDeceleration = 110f;
        [Tooltip("Horizontal acceleration while in the air (units/s²).")]
        [SerializeField, Min(0f)] private float _airAcceleration = 60f;
        [Tooltip("Horizontal deceleration while in the air (units/s²).")]
        [SerializeField, Min(0f)] private float _airDeceleration = 40f;

        [Header("Jump")]
        [Tooltip("Peak height of a full (held) jump, in units. 1 unit = 1 tile.")]
        [SerializeField, Min(0.1f)] private float _jumpHeight = 3.5f;
        [Tooltip("Seconds from take-off to the peak of a full jump.")]
        [SerializeField, Min(0.05f)] private float _timeToApex = 0.4f;
        [Tooltip("Gravity multiplier while rising after the jump button is released. Higher = shorter tap jumps.")]
        [SerializeField, Min(1f)] private float _jumpCutGravityMultiplier = 3f;
        [Tooltip("Gravity multiplier while falling. Higher = snappier landings.")]
        [SerializeField, Min(1f)] private float _fallGravityMultiplier = 1.8f;
        [Tooltip("Maximum falling speed in units per second.")]
        [SerializeField, Min(0f)] private float _maxFallSpeed = 18f;

        [Header("Assists")]
        [Tooltip("Seconds after walking off a ledge during which a jump still works.")]
        [SerializeField, Min(0f)] private float _coyoteTime = 0.1f;
        [Tooltip("Seconds a jump press is remembered before landing.")]
        [SerializeField, Min(0f)] private float _jumpBufferTime = 0.1f;

        [Header("Ground Check")]
        [Tooltip("Layers the character can stand on.")]
        [SerializeField] private LayerMask _groundLayers;
        [Tooltip("How far below the collider to look for ground, in units.")]
        [SerializeField, Min(0.01f)] private float _groundCheckDistance = 0.05f;
        [Tooltip("Width of the ground check as a fraction of the collider width. Below 1 avoids sticking to walls.")]
        [SerializeField, Range(0.1f, 1f)] private float _groundCheckWidthRatio = 0.9f;

        public float MaxRunSpeed => _maxRunSpeed;
        public float GroundAcceleration => _groundAcceleration;
        public float GroundDeceleration => _groundDeceleration;
        public float AirAcceleration => _airAcceleration;
        public float AirDeceleration => _airDeceleration;
        public float JumpCutGravityMultiplier => _jumpCutGravityMultiplier;
        public float FallGravityMultiplier => _fallGravityMultiplier;
        public float MaxFallSpeed => _maxFallSpeed;
        public float CoyoteTime => _coyoteTime;
        public float JumpBufferTime => _jumpBufferTime;
        public LayerMask GroundLayers => _groundLayers;
        public float GroundCheckDistance => _groundCheckDistance;
        public float GroundCheckWidthRatio => _groundCheckWidthRatio;

        /// <summary>Base gravity (positive, units/s²) derived from jump height and time to apex.</summary>
        public float Gravity => 2f * _jumpHeight / (_timeToApex * _timeToApex);

        /// <summary>Initial upward speed that reaches exactly the jump height under base gravity.</summary>
        public float JumpVelocity => 2f * _jumpHeight / _timeToApex;
    }
}
