using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Tuning for the egg turret (GDD 7): it turns to the nearest target in sight, opens its shell and blinks,
    /// locks its aim, then fires a short burst along that line. One asset (Data/Settings/Enemy_EggTurret).
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_EggTurret", menuName = "EchoGame/Enemies/Egg Turret Settings")]
    public class EggTurretSettingsSO : EnemySettingsSO
    {
        [Header("Sight")]
        [Tooltip("How far it sees, in units, in every direction (walls block sight).")]
        [SerializeField, Min(0.5f)] private float _sightRadius = 8f;

        [Header("Shooting")]
        [Tooltip("Seconds it tracks the target and blinks red before the burst: the player's warning. The aim locks at the end.")]
        [SerializeField, Min(0f)] private float _aimSeconds = 0.6f;
        [Tooltip("Bullets in one burst, all along the locked line.")]
        [SerializeField, Range(1, 6)] private int _burstCount = 3;
        [Tooltip("Seconds between two bullets of a burst.")]
        [SerializeField, Min(0.02f)] private float _burstIntervalSeconds = 0.15f;
        [Tooltip("Seconds after a burst before it looks for a target again.")]
        [SerializeField, Min(0f)] private float _cooldownSeconds = 1.2f;
        [Tooltip("Bullet speed, units per second. Wren runs at 7.")]
        [SerializeField, Min(0.1f)] private float _bulletSpeed = 7f;
        [Tooltip("Bullets disappear after this distance, in units.")]
        [SerializeField, Min(0.5f)] private float _bulletRange = 12f;
        [Tooltip("Bullets made when the level loads. A shot with none free is skipped.")]
        [SerializeField, Range(1, 12)] private int _poolSize = 6;

        public float SightRadius => _sightRadius;
        public float AimSeconds => _aimSeconds;
        public int BurstCount => _burstCount;
        public float BurstIntervalSeconds => _burstIntervalSeconds;
        public float CooldownSeconds => _cooldownSeconds;
        public float BulletSpeed => _bulletSpeed;
        public float BulletRange => _bulletRange;
        public int PoolSize => _poolSize;
    }
}
