using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Tuning for the patrol cop (GDD 7): walks back and forth on the ground; when the nearest target stands on
    /// the same floor in front of it (or very close behind), it stops, aims for a moment and fires one bullet,
    /// then waits and fires again while the target is still in sight.
    /// One asset (Data/Settings/Enemy_Cop) shared by every cop.
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_Cop", menuName = "EchoGame/Enemies/Cop Settings")]
    public class CopSettingsSO : EnemySettingsSO
    {
        [Header("Patrol")]
        [Tooltip("Walking speed, units per second. Wren runs at 7.")]
        [SerializeField, Min(0.1f)] private float _patrolSpeed = 2f;
        [Tooltip("Seconds it stops at each end of its patrol before turning.")]
        [SerializeField, Min(0f)] private float _turnPauseSeconds = 0.6f;

        [Header("Sight")]
        [Tooltip("How far it sees in front, in units.")]
        [SerializeField, Min(0.5f)] private float _sightRange = 8f;
        [Tooltip("How close behind it notices a target and turns round, in units.")]
        [SerializeField, Min(0f)] private float _rearSightRange = 1.5f;
        [Tooltip("Same floor = the target's centre is at most this far above or below the cop's gun, in units.")]
        [SerializeField, Min(0.1f)] private float _floorTolerance = 1f;

        [Header("Shooting")]
        [Tooltip("Seconds it aims (blinks red) before each shot: the player's warning.")]
        [SerializeField, Min(0f)] private float _aimSeconds = 0.5f;
        [Tooltip("Seconds between a shot and the next aim.")]
        [SerializeField, Min(0f)] private float _cooldownSeconds = 0.8f;
        [Tooltip("Bullet speed, units per second.")]
        [SerializeField, Min(0.1f)] private float _bulletSpeed = 10f;
        [Tooltip("Bullets disappear after this distance, in units.")]
        [SerializeField, Min(0.5f)] private float _bulletRange = 14f;
        [Tooltip("Bullets made when the level loads. A shot with none free is skipped.")]
        [SerializeField, Range(1, 8)] private int _poolSize = 4;

        public float PatrolSpeed => _patrolSpeed;
        public float TurnPauseSeconds => _turnPauseSeconds;
        public float SightRange => _sightRange;
        public float RearSightRange => _rearSightRange;
        public float FloorTolerance => _floorTolerance;
        public float AimSeconds => _aimSeconds;
        public float CooldownSeconds => _cooldownSeconds;
        public float BulletSpeed => _bulletSpeed;
        public float BulletRange => _bulletRange;
        public int PoolSize => _poolSize;
    }
}
