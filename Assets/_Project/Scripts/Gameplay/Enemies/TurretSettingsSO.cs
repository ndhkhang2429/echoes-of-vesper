using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Tuning shared by every watchtower turret (GDD 7): how long it warns before a shot and how its bullets fly.
    /// The rhythm itself (period, first shot) is set per turret in the scene, so a level can stagger them.
    /// One asset (Data/Settings/Enemy_Turret).
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy_Turret", menuName = "EchoGame/Enemies/Turret Settings")]
    public class TurretSettingsSO : EnemySettingsSO
    {
        [Header("Shooting")]
        [Tooltip("Seconds it blinks red (and hums) before each shot: the player's warning. Kept below the period.")]
        [SerializeField, Min(0f)] private float _warnSeconds = 0.4f;
        [Tooltip("Bullet speed, units per second. Wren runs at 7.")]
        [SerializeField, Min(0.1f)] private float _bulletSpeed = 8f;
        [Tooltip("Bullets disappear after this distance, in units.")]
        [SerializeField, Min(0.5f)] private float _bulletRange = 12f;
        [Tooltip("Bullets made when the level loads. Needs about Range ÷ (Speed × Period) + 1; a shot with none free is skipped.")]
        [SerializeField, Range(1, 8)] private int _poolSize = 3;

        public float WarnSeconds => _warnSeconds;
        public float BulletSpeed => _bulletSpeed;
        public float BulletRange => _bulletRange;
        public int PoolSize => _poolSize;
    }
}
