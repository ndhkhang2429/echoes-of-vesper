using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Patrol cop (GDD 7, debut 2-5): walks back and forth on the ground between two limits, stopping briefly at
    /// each end. When the nearest target (Wren or an echo) is on the same floor in front of it, or very close
    /// behind, with no wall in between, it stops and aims (blinks red), fires one bullet straight ahead, waits,
    /// and aims again while the target is still in sight; otherwise it goes back to its patrol.
    /// Touching the cop kills too. It never dies. The root sits at its feet (Y = floor top) and it never falls:
    /// place the patrol limits on solid floor.
    /// Its bullets come from a pool made in Awake and are stepped here, first thing in every tick.
    /// States: Patrol → Aim → Cooldown → Aim … or → Patrol.
    /// </summary>
    public class CopBrain : EnemyBrain
    {
        [Header("Cop")]
        [SerializeField] private CopSettingsSO _settings;
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [Tooltip("Left end of the patrol, units from where the cop stands in the scene (0 or less).")]
        [SerializeField] private float _patrolLeft = -3f;
        [Tooltip("Right end of the patrol, units from where the cop stands in the scene (0 or more). Both 0 = stand guard.")]
        [SerializeField] private float _patrolRight = 3f;
        [Tooltip("Gun muzzle relative to the feet while facing left; mirrored when facing right.")]
        [SerializeField] private Vector2 _muzzleOffset = new Vector2(-1f, 2.125f);

        private EnemyProjectile[] _pool = new EnemyProjectile[0];
        private float _leftX;
        private float _rightX;

        internal CopSettingsSO Settings => _settings;
        internal EnemyState PatrolState { get; private set; }
        internal EnemyState AimState { get; private set; }
        internal EnemyState CooldownState { get; private set; }

        /// <summary>Where the target was last seen; the cop faces it while aiming.</summary>
        internal Vector2 LastSeenTarget { get; set; }

        /// <summary>-1 walking to the left end, 1 to the right end.</summary>
        internal int Heading { get; set; }

        internal float LeftX => _leftX;
        internal float RightX => _rightX;

        /// <summary>Most a single tick of the patrol can cover.</summary>
        internal float PatrolStep => PerTick(_settings.PatrolSpeed);

        /// <summary>True when both patrol ends are the same spot.</summary>
        internal bool IsGuard => Mathf.Approximately(_leftX, _rightX);

        /// <inheritdoc />
        public override bool IsAlerted => CurrentStateId == EnemyStateId.Aim;

        /// <inheritdoc />
        public override bool IsAiming => CurrentStateId == EnemyStateId.Aim || CurrentStateId == EnemyStateId.Cooldown;

        protected override EnemySettingsSO BaseSettings => _settings;
        protected override EnemyState InitialState => PatrolState;
        protected override Vector2 EyePosition => Position + new Vector2(0f, _muzzleOffset.y);

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
            {
                return;
            }

            if (_projectilePrefab == null)
            {
                Debug.LogError($"{name}: {nameof(CopBrain)} needs the Projectile Prefab (Prefabs/Enemies/EnemyBullet).", this);
                enabled = false;
                return;
            }

            CreatePool();
        }

        /// <summary>Same floor, in front (or close behind), and no wall in between.</summary>
        public override bool CanTarget(Vector2 eye, Vector2 target)
        {
            if (Mathf.Abs(target.y - eye.y) > _settings.FloorTolerance)
            {
                return false;
            }

            float dx = target.x - Position.x;
            float reach = dx * Facing >= 0f ? _settings.SightRange : _settings.RearSightRange;
            return Mathf.Abs(dx) <= reach && base.CanTarget(eye, target);
        }

        protected override void CreateStates()
        {
            PatrolState = new CopPatrolState(this);
            AimState = new CopAimState(this);
            CooldownState = new CopCooldownState(this);
        }

        protected override void OnCaptured(Vector2 spawnPosition)
        {
            _leftX = spawnPosition.x + Mathf.Min(_patrolLeft, _patrolRight);
            _rightX = spawnPosition.x + Mathf.Max(_patrolLeft, _patrolRight);
        }

        protected override void OnResetRuntime()
        {
            Heading = Facing;
            LastSeenTarget = Position;
            for (int i = 0; i < _pool.Length; i++)
            {
                _pool[i].Clear();
            }
        }

        // Bullets first, in pool order, so they are where the sensors will look this tick.
        protected override void OnTick()
        {
            for (int i = 0; i < _pool.Length; i++)
            {
                _pool[i].Step();
            }
        }

        /// <summary>Fires one bullet straight ahead from the muzzle. Skipped if every pooled bullet is still flying.</summary>
        internal void Fire()
        {
            for (int i = 0; i < _pool.Length; i++)
            {
                if (_pool[i].IsFlying)
                {
                    continue;
                }

                Vector2 muzzle = Position + new Vector2(_muzzleOffset.x * -Facing, _muzzleOffset.y);
                Vector2 step = new Vector2(Facing * PerTick(_settings.BulletSpeed), 0f);
                _pool[i].Launch(muzzle, step, _settings.BulletRange);
                NotifyFired();
                return;
            }
        }

        // Made once when the level loads. Kept beside the cop (not under it), so they do not walk with it.
        private void CreatePool()
        {
            _pool = new EnemyProjectile[_settings.PoolSize];
            Transform parent = transform.parent;
            for (int i = 0; i < _pool.Length; i++)
            {
                EnemyProjectile projectile = Instantiate(_projectilePrefab, transform.position, Quaternion.identity, parent);
                projectile.name = $"{name}_Bullet{i}";
                if (parent == null)
                {
                    SceneManager.MoveGameObjectToScene(projectile.gameObject, gameObject.scene);
                }

                projectile.Initialize(_settings.TargetLayers, _settings.SightBlockers);
                _pool[i] = projectile;
            }
        }

#if UNITY_EDITOR
        // Patrol line (cyan) and sight in front (red), so a level can be planned in the Scene view.
        private void OnDrawGizmos()
        {
            Vector2 feet = transform.position;
            float left = Application.isPlaying ? _leftX : feet.x + Mathf.Min(_patrolLeft, _patrolRight);
            float right = Application.isPlaying ? _rightX : feet.x + Mathf.Max(_patrolLeft, _patrolRight);
            float y = feet.y;
            Gizmos.color = new Color(0.33f, 0.88f, 1f, 0.9f);
            Gizmos.DrawLine(new Vector2(left, y + 0.1f), new Vector2(right, y + 0.1f));
            Gizmos.DrawWireSphere(new Vector2(left, y + 0.1f), 0.15f);
            Gizmos.DrawWireSphere(new Vector2(right, y + 0.1f), 0.15f);

            if (_settings != null)
            {
                Vector2 eye = (Vector2)transform.position + new Vector2(0f, _muzzleOffset.y);
                int facing = Application.isPlaying ? Facing : (StartsFacingRight ? 1 : -1);
                Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
                Gizmos.DrawLine(eye, eye + new Vector2(facing * _settings.SightRange, 0f));
            }
        }
#endif
    }
}
