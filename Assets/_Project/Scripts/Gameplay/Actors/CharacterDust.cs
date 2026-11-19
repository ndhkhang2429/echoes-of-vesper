using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Dust puffs for Wren and every echo (task 4.1 Juice): a burst at the feet on landing
    /// (more particles the faster the fall) and a small puff when a jump starts.
    /// The look (colour, size, lifetime, spread) lives entirely in the child Particle System,
    /// built by hand in the Editor; this script only decides when and how many.
    /// Driven by the motor's OnJumped / OnLanded events, shared by Wren and echoes (same motor).
    /// Visual only: never touches physics, so it cannot cause desync. ParticleSystem.Emit does not allocate.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterDust : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Child Particle System at the feet. Set Play On Awake off, Looping off, Emission Rate 0.")]
        [SerializeField] private ParticleSystem _dust;

        [Header("Landing")]
        [Tooltip("Landings slower than this (units/s) make no dust, e.g. stepping down a small ledge.")]
        [SerializeField, Min(0f)] private float _minLandSpeed = 3f;
        [Tooltip("Fall speed (units/s) that gives the biggest burst. Max fall speed is 18.")]
        [SerializeField, Min(0.1f)] private float _fullLandSpeed = 18f;
        [Tooltip("Particles for the softest landing that still makes dust.")]
        [SerializeField, Min(0)] private int _minLandParticles = 3;
        [Tooltip("Particles for the hardest landing.")]
        [SerializeField, Min(0)] private int _maxLandParticles = 8;

        [Header("Jump")]
        [Tooltip("Particles when a jump starts. 0 = no jump puff.")]
        [SerializeField, Min(0)] private int _jumpParticles = 3;

        private CharacterMotor _motor;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        private void OnEnable()
        {
            _motor.OnJumped += HandleJumped;
            _motor.OnLanded += HandleLanded;
        }

        private void OnDisable()
        {
            _motor.OnJumped -= HandleJumped;
            _motor.OnLanded -= HandleLanded;
            // A pooled echo that vanishes should not leave its dust hanging in the air.
            if (_dust != null)
            {
                _dust.Clear();
            }
        }

        private void HandleJumped()
        {
            Emit(_jumpParticles);
        }

        private void HandleLanded(float fallSpeed)
        {
            if (fallSpeed < _minLandSpeed)
            {
                return;
            }

            float strength = Mathf.InverseLerp(_minLandSpeed, _fullLandSpeed, fallSpeed);
            Emit(Mathf.RoundToInt(Mathf.Lerp(_minLandParticles, _maxLandParticles, strength)));
        }

        private void Emit(int count)
        {
            if (_dust != null && count > 0)
            {
                _dust.Emit(count);
            }
        }
    }
}
