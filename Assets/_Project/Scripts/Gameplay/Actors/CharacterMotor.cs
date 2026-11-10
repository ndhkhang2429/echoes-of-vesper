using System;
using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Shared physics movement for the player and every echo.
    /// Commands only store intent (move direction, jump pressed/released);
    /// all movement is resolved once per physics tick in FixedUpdate.
    /// Runs after default scripts so commands issued this tick are applied this tick.
    /// Standing on moving ground (IMovingGround, e.g. an echo's head) carries the character along.
    /// Ground that physics is told to ignore for this collider (Physics2D.IgnoreCollision) is not ground.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class CharacterMotor : MonoBehaviour, IControllable
    {
        private const int GroundHitCapacity = 4;

        [Header("Config")]
        [SerializeField] private PlayerMovementSO _settings;

        private Rigidbody2D _body;
        private BoxCollider2D _collider;

        private float _moveInput;
        private bool _isJumpHeld;
        private bool _isJumping;
        private int _coyoteTicksLeft;
        private int _jumpBufferTicksLeft;

        private readonly Collider2D[] _groundHits = new Collider2D[GroundHitCapacity];
        // How far below a one-way platform's top the feet may be and still stand on it (physics contact slack).
        private const float OneWayTolerance = 0.05f;

        private ContactFilter2D _groundFilter;
        private Collider2D _groundCollider;
        private IMovingGround _groundMover;
        // Vertical speed set on the last tick. The physics step zeroes it on impact, so landing reads this.
        private float _lastVelocityY;

        /// <summary>True when standing on a Ground layer collider this tick.</summary>
        public bool IsGrounded { get; private set; }

        /// <summary>Velocity of the ground stood on this tick (zero for still ground or in the air).</summary>
        public Vector2 GroundVelocity { get; private set; }

        /// <summary>The character's body. Echo platforms switch collisions with it on and off.</summary>
        public Collider2D Collider => _collider;

        /// <summary>Current physics velocity.</summary>
        public Vector2 Velocity => _body.linearVelocity;

        /// <summary>Physics position (not the interpolated Transform position).</summary>
        public Vector2 Position => _body.position;

        /// <summary>Last horizontal direction faced: -1 (left) or 1 (right).</summary>
        public int FacingDirection { get; private set; } = 1;

        /// <summary>Raised on the tick the interact command runs. CharacterInteractor listens to it.</summary>
        public event Action OnInteractPressed;

        /// <summary>Raised on the tick a jump starts. For sound and effects only: never change movement here.</summary>
        public event Action OnJumped;

        /// <summary>
        /// Raised on the tick the character touches ground after being in the air, with the fall speed
        /// (units/s, positive) just before impact. Not raised by RestoreSnapshot. For sound and effects only.
        /// </summary>
        public event Action<float> OnLanded;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();

            // Gravity is applied by the motor so jump height and timing come from the SO.
            _body.gravityScale = 0f;
            _body.freezeRotation = true;

            _groundFilter = new ContactFilter2D();
            _groundFilter.useTriggers = false;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            bool wasGrounded = IsGrounded;
            UpdateGrounded();
            if (IsGrounded && !wasGrounded)
            {
                OnLanded?.Invoke(GroundVelocity.y - _lastVelocityY);
            }

            UpdateCoyote();

            Vector2 velocity = _body.linearVelocity;
            velocity.x = ComputeHorizontalSpeed(velocity.x, dt);
            velocity.y = ComputeVerticalSpeed(velocity.y, dt);
            _body.linearVelocity = velocity;
            _lastVelocityY = velocity.y;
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
            OnInteractPressed?.Invoke();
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
            _lastVelocityY = snapshot.Velocity.y;

            _groundCollider = null;
            _groundMover = null;
            // Check the ground right away, so listeners that run before this motor's next tick
            // (PlayerController) do not see one tick of "in the air" after a reset (backlog #4).
            // The next tick checks again, so replays are unchanged.
            UpdateGrounded();
        }

        private void UpdateGrounded()
        {
            Bounds bounds = _collider.bounds;
            float distance = _settings.GroundCheckDistance;
            Vector2 center = new Vector2(bounds.center.x, bounds.min.y - distance * 0.5f);
            Vector2 size = new Vector2(bounds.size.x * _settings.GroundCheckWidthRatio, distance);

            // Read every tick, so editing the SO in Play Mode still applies immediately.
            _groundFilter.SetLayerMask(_settings.GroundLayers);
            int hitCount = Physics2D.OverlapBox(center, size, 0f, _groundFilter, _groundHits);
            Collider2D ground = PickGround(hitCount);
            UpdateGroundMover(ground);

            Vector2 groundVelocity = _groundMover != null ? _groundMover.Velocity : Vector2.zero;

            // Ignore ground while still moving up (relative to it), so take-off is not cancelled on the first tick.
            bool isRising = _body.linearVelocity.y - groundVelocity.y > 0.01f;
            IsGrounded = !isRising && ground != null;
            GroundVelocity = IsGrounded ? groundVelocity : Vector2.zero;

            if (IsGrounded)
            {
                _isJumping = false;
            }
        }

        /// <summary>
        /// Still ground wins over moving ground; among moving ground the highest top wins.
        /// Picked by rule, not by hit order, so the same positions always give the same ground.
        /// </summary>
        private Collider2D PickGround(int hitCount)
        {
            float feet = _collider.bounds.min.y;
            Collider2D best = null;
            bool isBestMoving = false;
            float bestTop = float.NegativeInfinity;

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D hit = _groundHits[i];
                // E.g. the platform of an echo this character must not stand on.
                if (Physics2D.GetIgnoreCollision(_collider, hit))
                {
                    continue;
                }

                // One-way ground (PlatformEffector2D, e.g. a Skyline landmark tower roof, task 3.4) is ground only
                // once the feet are on or above its top: passing up or down through it never lands.
                if (hit.usedByEffector && hit.bounds.max.y > feet + OneWayTolerance)
                {
                    continue;
                }

                bool isMoving = hit.attachedRigidbody != null && hit.attachedRigidbody.bodyType == RigidbodyType2D.Kinematic;
                if (!isMoving)
                {
                    return hit;
                }

                float top = hit.bounds.max.y;
                if (best == null || (isBestMoving && top > bestTop))
                {
                    best = hit;
                    isBestMoving = true;
                    bestTop = top;
                }
            }

            return best;
        }

        private void UpdateGroundMover(Collider2D ground)
        {
            // Look the component up only when the ground changes, not every tick.
            if (ground == _groundCollider)
            {
                return;
            }

            _groundCollider = ground;
            _groundMover = ground != null && ground.TryGetComponent(out IMovingGround mover) ? mover : null;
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
            // Run relative to the ground, so moving ground carries the character.
            float groundX = GroundVelocity.x;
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

            return groundX + Mathf.MoveTowards(currentX - groundX, targetX, rate * dt);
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
                // Follow ground that rises or sinks (0 on still ground).
                return GroundVelocity.y;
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
            // Jumping off rising ground keeps its upward speed.
            float boost = Mathf.Max(0f, GroundVelocity.y);
            _isJumping = true;
            IsGrounded = false;
            _coyoteTicksLeft = 0;
            _jumpBufferTicksLeft = 0;
            GroundVelocity = Vector2.zero;
            OnJumped?.Invoke();
            return _settings.JumpVelocity + boost;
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
