using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Watchtower turret (GDD 7, debut 2-2): stands still and fires one bullet straight ahead (left or right) on a
    /// fixed rhythm, whoever is around. Before each shot it blinks red and hums for a moment (the warning).
    /// The rhythm (Period Seconds, First Shot Seconds) is set per turret, so neighbours can be staggered.
    /// A bullet that hits an echo is spent, so an echo standing in the line of fire shields Wren for one beat.
    /// Touching the turret kills too. It never dies. The root sits at its feet (Y = floor top).
    /// Its bullets come from a pool made in Awake and are stepped here, first thing in every tick.
    /// States: Idle → Charge → (fire) → Idle …
    /// </summary>
    public class TurretBrain : EnemyBrain
    {
        [Header("Turret")]
        [SerializeField] private TurretSettingsSO _settings;
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [Tooltip("Seconds between two shots.")]
        [SerializeField, Min(0.2f)] private float _periodSeconds = 2f;
        [Tooltip("Seconds from the start of the run to the first shot. Give neighbouring turrets different values to stagger them.")]
        [SerializeField, Min(0f)] private float _firstShotSeconds = 1f;
        [Tooltip("Gun muzzle relative to the feet while facing left; mirrored when facing right.")]
        [SerializeField] private Vector2 _muzzleOffset = new Vector2(-0.5f, 1.25f);

        private ProjectilePool _pool;

        internal TurretRhythm Rhythm { get; private set; }
        internal EnemyState IdleState { get; private set; }
        internal EnemyState ChargeState { get; private set; }

        /// <inheritdoc />
        public override bool IsAlerted => CurrentStateId == EnemyStateId.Charge;

        protected override EnemySettingsSO BaseSettings => _settings;
        protected override EnemyState InitialState => IdleState;

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
            {
                return;
            }

            if (_projectilePrefab == null)
            {
                Debug.LogError($"{name}: {nameof(TurretBrain)} needs the Projectile Prefab (Prefabs/Enemies/TurretShot).", this);
                enabled = false;
                return;
            }

            _pool = new ProjectilePool(_projectilePrefab, _settings.PoolSize, transform, _settings.TargetLayers, _settings.SightBlockers);
        }

        protected override void CreateStates()
        {
            // At least one tick, so a first shot at 0 s still fires on the first tick of the run.
            Rhythm = new TurretRhythm(Mathf.Max(1, ToTicks(_firstShotSeconds)), ToTicks(_periodSeconds), ToTicks(_settings.WarnSeconds));
            IdleState = new TurretIdleState(this);
            ChargeState = new TurretChargeState(this);
        }

        protected override void OnResetRuntime()
        {
            Rhythm.Reset();
            _pool?.ClearAll();
        }

        // Bullets first, in pool order, so they are where the sensors will look this tick.
        protected override void OnTick()
        {
            _pool?.StepAll();
        }

        /// <summary>Fires one bullet straight ahead from the muzzle. Skipped if every pooled bullet is still flying.</summary>
        internal void Fire()
        {
            Vector2 muzzle = Position + new Vector2(_muzzleOffset.x * -Facing, _muzzleOffset.y);
            Vector2 step = new Vector2(Facing * PerTick(_settings.BulletSpeed), 0f);
            if (_pool.TryLaunch(muzzle, step, _settings.BulletRange))
            {
                NotifyFired();
            }
        }

#if UNITY_EDITOR
        // Line of fire (red) up to the bullet range, so a level can be planned in the Scene view.
        private void OnDrawGizmos()
        {
            if (_settings == null)
            {
                return;
            }

            int facing = Application.isPlaying ? Facing : (StartsFacingRight ? 1 : -1);
            Vector2 muzzle = (Vector2)transform.position + new Vector2(_muzzleOffset.x * -facing, _muzzleOffset.y);
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
            Gizmos.DrawLine(muzzle, muzzle + new Vector2(facing * _settings.BulletRange, 0f));
            Gizmos.DrawWireSphere(muzzle, 0.15f);
        }
#endif
    }
}
