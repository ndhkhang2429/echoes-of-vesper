using Unity.Cinemachine;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Camera shake when an enemy blows up (task 4.1 Juice), e.g. a drone hitting Wren, an echo or a wall.
    /// The impulse starts at the enemy's position; with Impulse Type Dissipating the shake fades with
    /// distance from the camera, so a drone exploding far off screen barely moves it.
    /// Visual only: the impulse moves the camera, never physics, so it cannot cause desync.
    /// </summary>
    public class EnemyShake : MonoBehaviour
    {
        [SerializeField] private EnemyBrain _brain;

        [Tooltip("Impulse Source for the blast (Impulse Type Dissipating, Dissipation Distance about 14).")]
        [SerializeField] private CinemachineImpulseSource _impulseSource;

        [Tooltip("Multiplier on the source's Default Velocity.")]
        [SerializeField, Min(0f)] private float _force = 0.8f;

        private void OnEnable()
        {
            if (_brain == null || _impulseSource == null)
            {
                Debug.LogError($"{name}: {nameof(EnemyShake)} needs the Brain and the Impulse Source.", this);
                enabled = false;
                return;
            }

            _brain.OnExploded += HandleExploded;
        }

        private void OnDisable()
        {
            if (_brain != null)
            {
                _brain.OnExploded -= HandleExploded;
            }
        }

        private void HandleExploded()
        {
            _impulseSource.GenerateImpulseAt(_brain.Position, _impulseSource.DefaultVelocity * _force);
        }
    }
}
