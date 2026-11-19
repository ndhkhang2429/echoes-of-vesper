using Unity.Cinemachine;
using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Small camera shake when Wren lands after a long drop (task 4.1 Juice).
    /// Measured by drop height (highest point in the air minus landing point), not fall speed:
    /// Wren reaches max fall speed after about 2 units, so every normal jump lands at the same speed.
    /// Put it on Wren only: echoes landing would shake the screen every time a run replays.
    /// Uses its own CinemachineImpulseSource (Uniform, short) so it can feel different from the death shake.
    /// Visual only: reads the motor and moves the camera, never physics, so it cannot cause desync.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterLandShake : MonoBehaviour
    {
        [Tooltip("Impulse Source for the landing thump (Impulse Type Uniform, Shape Bump, short duration).")]
        [SerializeField] private CinemachineImpulseSource _impulseSource;

        [Tooltip("Drops shorter than this (units) do not shake. A full jump is 3.5 units high.")]
        [SerializeField, Min(0f)] private float _minDrop = 6f;
        [Tooltip("Drop (units) that gives the full shake.")]
        [SerializeField, Min(0.1f)] private float _fullDrop = 14f;
        [Tooltip("Force at the shortest and at the full drop (multiplies the source's Default Velocity).")]
        [SerializeField] private Vector2 _forceRange = new Vector2(0.3f, 0.7f);

        private CharacterMotor _motor;
        private float _peakY;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        private void OnEnable()
        {
            // transform, not _motor.Position: the motor runs later (order 100), so its Rigidbody2D
            // is not cached yet when this OnEnable runs on the first frame.
            _peakY = transform.position.y;
            _motor.OnLanded += HandleLanded;
        }

        private void OnDisable()
        {
            _motor.OnLanded -= HandleLanded;
        }

        private void FixedUpdate()
        {
            // Runs before the motor (default order vs 100), so on the landing tick it still sees the airborne state
            // and keeps the peak. While grounded the peak follows Wren, which also clears it after a respawn.
            float y = _motor.Position.y;
            if (_motor.IsGrounded || y > _peakY)
            {
                _peakY = y;
            }
        }

        private void HandleLanded(float fallSpeed)
        {
            float drop = _peakY - _motor.Position.y;
            _peakY = _motor.Position.y;
            if (_impulseSource == null || drop < _minDrop)
            {
                return;
            }

            float strength = Mathf.InverseLerp(_minDrop, _fullDrop, drop);
            _impulseSource.GenerateImpulse(Mathf.Lerp(_forceRange.x, _forceRange.y, strength));
        }
    }
}
