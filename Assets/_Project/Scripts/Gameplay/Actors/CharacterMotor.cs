using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Shared physics movement for the player and every echo.
    /// Commands only store intent (move direction, jump pressed/released);
    /// all movement is resolved once per physics tick in FixedUpdate.
    /// Runs after default scripts so commands issued this tick are applied this tick.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class CharacterMotor : MonoBehaviour, IControllable
    {
        [Header("Config")]
        [SerializeField] private PlayerMovementSO _settings;

        private Rigidbody2D _body;
        private BoxCollider2D _collider;

        private float _moveInput;
        private bool _isJumpHeld;
        private bool _isJumping;
        private int _coyoteTicksLeft;
        private int _jumpBufferTicksLeft;

        /// <summary>True when standing on a Ground layer collider this tick.</summary>
        public bool IsGrounded { get; private set; }

        /// <summary>Current physics velocity.</summary>
        public Vector2 Velocity => _body.linearVelocity;

        /// <summary>Physics position (not the interpolated Transform position).</summary>
        public Vector2 Position => _body.position;

        /// <summary>Last horizontal direction faced: -1 (left) or 1 (right).</summary>
        public int FacingDirection { get; private set; } = 1;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();

            // Gravity is applied by the motor so jump height and timing come from the SO.
            _body.gravityScale = 0f;
            _body.freezeRotation = true;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            UpdateGrounded();
            UpdateCoyote();

            Vector2 velocity = _body.linearVelocity;
            velocity.x = ComputeHorizontalSpeed(velocity.x, dt);
            velocity.y = ComputeVerticalSpeed(velocity.y, dt);
            _body.linearVelocity = velocity;
        }

        /// <inheritdoc />
        public void SetMoveInput(float x)
        {
            _moveInput = Mathf.Clamp(x, -1f, 1f);

            if (_moveInput != 0f)
            {
                FacingDirection = _moveInput > 0f ? 1 : -1;
            }
        }

        /// <inheritdoc />
        public void PressJump()
        {
            _isJumpHeld = true;
            // At least one tick, so a press between two physics ticks is never lost.
            _jumpBufferTicksLeft = Mathf.Max(1, SecondsToTicks(_settings.JumpBufferTime));
        }

        /// <inheritdoc />
        public void ReleaseJump()
        {
            _isJumpHeld = false;
        }

        /// <inheritdoc />
        public void Interact()
        {
            // Interaction targets (terminals, levers) arrive in later tasks.
        }

        /// <summary>Captures the full movement state, e.g. at the start of a run.</summary>
        public MotorSnapshot CaptureSnapshot()
        {
            return new MotorSnapshot(
                _body.position,
                _body.linearVelocity,
                _moveInput,
                _isJumpHeld,
                _isJumping,
                _coyoteTicksLeft,
                _jumpBufferTicksLeft,
                FacingDirection);
        }

        /// <summary>
        /// Teleports the motor and puts it back into a captured state.
        /// Call between physics steps (Update or before this motor's FixedUpdate).
        /// </summary>
        public void RestoreSnapshot(in MotorSnapshot snapshot)
        {
            // Move both so the interpolated Transform does not slide from the old spot.
            transform.position = new Vector3(snapshot.Position.x, snapshot.Position.y, transform.position.z);
            _body.position = snapshot.Position;
            _body.linearVelocity = snapshot.Velocity;

            _moveInput = snapshot.MoveInput;
            _isJumpHeld = snapshot.IsJumpHeld;
            _isJumping = snapshot.IsJumping;
            _coyoteTicksLeft = snapshot.CoyoteTicksLeft;
            _jumpBufferTicksLeft = snapshot.JumpBufferTicksLeft;
            FacingDirection = snapshot.FacingDirection;

            // Recomputed at the start of the next tick.
            IsGrounded = false;
        }

        private void UpdateGrounded()
        {
            Bounds bounds = _collider.bounds;
            float distance = _settings.GroundCheckDistance;
            Vector2 center = new Vector2(bounds.center.x, bounds.min.y - distance * 0.5f);
            Vector2 size = new Vector2(bounds.size.x * _settings.GroundCheckWidthRatio, distance);

            // Ignore ground while still moving up, so take-off is not cancelled on the first tick.
            bool isRising = _body.linearVelocity.y > 0.01f;
            IsGrounded = !isRising && Physics2D.OverlapBox(center, size, 0f, _settings.GroundLayers) != null;

            if (IsGrounded)
            {
                _isJumping = false;
            }
        }

        private void UpdateCoyote()
        {
            if (IsGrounded)
            {
                _coyoteTicksLeft = SecondsToTicks(_settings.CoyoteTime);
            }
            else if (_coyoteTicksLeft > 0)
            {
                _coyoteTicksLeft--;
            }
        }

        private float ComputeHorizontalSpeed(float currentX, float dt)
        {
            float targetX = _moveInput * _settings.MaxRunSpeed;
            bool hasInput = _moveInput != 0f;

            float rate;
            if (IsGrounded)
            {
                rate = hasInput ? _settings.GroundAcceleration : _settings.GroundDeceleration;
            }
            else
            {
                rate = hasInput ? _settings.AirAcceleration : _settings.AirDeceleration;
            }

            return Mathf.MoveTowards(currentX, targetX, rate * dt);
        }

        private float ComputeVerticalSpeed(float currentY, float dt)
        {
            if (_jumpBufferTicksLeft > 0)
            {
                _jumpBufferTicksLeft--;

                if (IsGrounded || _coyoteTicksLeft > 0)
                {
                    return StartJump();
                }
            }

            if (IsGrounded)
            {
                return 0f;
            }

            float gravity = _settings.Gravity;
            if (currentY < 0f)
            {
                gravity *= _settings.FallGravityMultiplier;
            }
            else if (_isJumping && !_isJumpHeld)
            {
                gravity *= _settings.JumpCutGravityMultiplier;
            }

            return Mathf.Max(currentY - gravity * dt, -_settings.MaxFallSpeed);
        }

        private float StartJump()
        {
            _isJumping = true;
            IsGrounded = false;
            _coyoteTicksLeft = 0;
            _jumpBufferTicksLeft = 0;
            return _settings.JumpVelocity;
        }

        private static int SecondsToTicks(float seconds)
        {
            return Mathf.RoundToInt(seconds / Time.fixedDeltaTime);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (_settings == null)
            {
                return;
            }

            BoxCollider2D box = _collider != null ? _collider : GetComponent<BoxCollider2D>();
            if (box == null)
            {
                return;
            }

            Bounds bounds = box.bounds;
            float distance = _settings.GroundCheckDistance;
            Vector3 center = new Vector3(bounds.center.x, bounds.min.y - distance * 0.5f, 0f);
            Vector3 size = new Vector3(bounds.size.x * _settings.GroundCheckWidthRatio, distance, 0f);

            Gizmos.color = Application.isPlaying && IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(center, size);
        }
#endif
    }
}
