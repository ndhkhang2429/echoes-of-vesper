using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Picks the animation from what the CharacterMotor is doing, so Wren and every echo
    /// share one script (an echo has no PlayerController, only a motor).
    /// Visual only: reads the motor in Update and never changes movement, so it cannot cause desync.
    /// Plays clips by name with Animator.Play instead of a transition graph: pixel frames switch
    /// instantly and the Animator Controller only has to hold the clips.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterAnimator : MonoBehaviour
    {
        // Must match the state names in the Animator Controller.
        private static readonly int IdleHash = Animator.StringToHash("Idle");
        private static readonly int RunHash = Animator.StringToHash("Run");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int FallHash = Animator.StringToHash("Fall");
        private static readonly int HurtHash = Animator.StringToHash("Hurt");

        // Below this horizontal speed (relative to the ground) the character counts as standing still.
        private const float RunSpeedThreshold = 0.1f;

        [Header("References")]
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _renderer;

        private CharacterMotor _motor;
        private int _currentHash;
        private bool _isHurt;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        private void OnEnable()
        {
            // Pooled echoes are re-enabled for every run: start from a clean pose.
            _currentHash = 0;
            _isHurt = false;
        }

        private void Update()
        {
            _renderer.flipX = _motor.FacingDirection < 0;

            int next = PickState();
            if (next == _currentHash)
            {
                return;
            }

            _currentHash = next;
            _animator.Play(next, 0, 0f);
        }

        /// <summary>Holds the hurt frame until called with false, e.g. while Wren is dead.</summary>
        public void SetHurt(bool isHurt)
        {
            _isHurt = isHurt;
        }

        private int PickState()
        {
            if (_isHurt)
            {
                return HurtHash;
            }

            if (!_motor.IsGrounded)
            {
                return _motor.Velocity.y - _motor.GroundVelocity.y > 0f ? JumpHash : FallHash;
            }

            // Relative to the ground, so riding a moving echo while standing still stays Idle.
            float relativeSpeed = _motor.Velocity.x - _motor.GroundVelocity.x;
            return Mathf.Abs(relativeSpeed) > RunSpeedThreshold ? RunHash : IdleHash;
        }
    }
}
