using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Egg turret (GDD 7, debut 3-2): stands still and watches every direction. When the nearest target (Wren or
    /// an echo) is in sight, it turns to face it, opens its shell and blinks red while following it (Aim); then the
    /// aim locks on where the target was and it fires a short burst along that line (Burst), rests (Cooldown) and
    /// aims again. Because it picks the nearest target, an echo standing closer pulls its aim away from Wren.
    /// Touching it kills too. It never dies. The root sits at its feet (Y = floor top).
    /// Its bullets come from a ProjectilePool made in Awake and are stepped here, first thing in every tick.
    /// States: Watch → Aim → Burst → Cooldown → Aim … or → Watch.
    /// </summary>
    public class EggTurretBrain : EnemyBrain
    {
        [Header("Egg Turret")]
        [SerializeField] private EggTurretSettingsSO _settings;
        [Tooltip("Usually Prefabs/Enemies/EnemyBullet (round, fits any direction).")]
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [Tooltip("Gun port relative to the feet while facing left; mirrored when facing right. Sight is measured from here too.")]
        [SerializeField] private Vector2 _muzzleOffset = new Vector2(-0.6875f, 1.8125f);

        private ProjectilePool _pool;
        private Vector2 _aimStep;

        internal EggTurretSettingsSO Settings => _settings;
        internal EnemyState WatchState { get; private set; }
        internal EnemyState AimState { get; private set; }
        internal EnemyState BurstState { get; private set; }
        internal EnemyState CooldownState { get; private set; }

        /// <summary>Where the target was last seen; the burst aims here.</summary>
        internal Vector2 LastSeenTarget { get; set; }

        /// <inheritdoc />
        public override bool IsAlerted => CurrentStateId == EnemyStateId.Aim;

        /// <inheritdoc />
        public override bool IsAiming => CurrentStateId == EnemyStateId.Aim || CurrentStateId == EnemyStateId.Burst;

        protected override EnemySettingsSO BaseSettings => _settings;
        protected override EnemyState InitialState => WatchState;
        protected override Vector2 EyePosition => Muzzle;

        private Vector2 Muzzle => Position + new Vector2(_muzzleOffset.x * -Facing, _muzzleOffset.y);

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
            {
                return;
            }

            if (_projectilePrefab == null)
            {
                Debug.LogError($"{name}: {nameof(EggTurretBrain)} needs the Projectile Prefab (Prefabs/Enemies/EnemyBullet).", this);
                enabled = false;
                return;
            }

            _pool = new ProjectilePool(_projectilePrefab, _settings.PoolSize, transform, _settings.TargetLayers, _settings.SightBlockers);
        }

        protected override void CreateStates()
        {
            WatchState = new EggWatchState(this);
            AimState = new EggAimState(this);
            BurstState = new EggBurstState(this);
            CooldownState = new EggCooldownState(this);
        }

        protected override void OnResetRuntime()
        {
            LastSeenTarget = Position;
            _aimStep = Vector2.zero;
            _pool?.ClearAll();
        }

        // Bullets first, in pool order, so they are where the sensors will look this tick.
        protected override void OnTick()
        {
            _pool?.StepAll();
        }

        /// <summary>Fixes the burst direction: from the gun port to where the target was last seen.</summary>
        internal void LockAim()
        {
            FaceTowards(LastSeenTarget.x);
            Vector2 toTarget = LastSeenTarget - Muzzle;
            Vector2 direction = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : new Vector2(Facing, 0f);
            _aimStep = direction * PerTick(_settings.BulletSpeed);
        }

        /// <summary>Fires one bullet along the locked line. Skipped if every pooled bullet is still flying.</summary>
        internal void FireAimed()
        {
            if (_pool.TryLaunch(Muzzle, _aimStep, _settings.BulletRange))
            {
                NotifyFired();
            }
        }

#if UNITY_EDITOR
        // Sight circle (red) around the gun port, so a level can be planned in the Scene view.
        private void OnDrawGizmos()
        {
            if (_settings == null)
            {
                return;
            }

            int facing = Application.isPlaying ? Facing : (StartsFacingRight ? 1 : -1);
            Vector2 muzzle = (Vector2)transform.position + new Vector2(_muzzleOffset.x * -facing, _muzzleOffset.y);
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
            Gizmos.DrawWireSphere(muzzle, _settings.SightRadius);
            Gizmos.DrawWireSphere(muzzle, 0.15f);
        }
#endif
    }
}
