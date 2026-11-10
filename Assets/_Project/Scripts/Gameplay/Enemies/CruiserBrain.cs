using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Patrol Cruiser (GDD 7, debut 3-3): the Warped City police car. It flies a fixed lane back and forth
    /// (PatrolLane, waits a moment at each end) and keeps a fixed beat (TurretRhythm). On a beat it drops a bomb
    /// straight down, but only if Wren or an echo is below its hatch (within Drop Half Width, with nothing solid
    /// in between). During the warning before a beat it blinks red and hums, again only while someone is below.
    /// A bomb that hits an echo is spent, so an echo standing under the lane soaks the drop for whoever is beneath.
    /// Its route and beat never depend on targets, so every run and every replay meets the same car.
    /// Touching the car kills too. It never dies. The root is the centre of the car; the hatch is under it.
    /// States: Patrol ↔ Charge (both keep flying).
    /// </summary>
    public class CruiserBrain : EnemyBrain
    {
        [Header("Patrol Cruiser")]
        [SerializeField] private CruiserSettingsSO _settings;
        [Tooltip("Usually Prefabs/Enemies/CruiserBomb.")]
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [Tooltip("How far the lane reaches left of where the car sits in the scene, in units.")]
        [SerializeField, Min(0f)] private float _laneLeft = 6f;
        [Tooltip("How far the lane reaches right of where the car sits in the scene, in units.")]
        [SerializeField, Min(0f)] private float _laneRight = 6f;
        [Tooltip("Seconds between two beats (possible drops).")]
        [SerializeField, Min(0.2f)] private float _periodSeconds = 1f;
        [Tooltip("Seconds from the start of the run to the first beat. Give neighbouring cruisers different values to stagger them.")]
        [SerializeField, Min(0f)] private float _firstShotSeconds = 1f;
        [Tooltip("Drop hatch relative to the car's centre while facing left; mirrored when facing right. It looks down from here.")]
        [SerializeField] private Vector2 _hatchOffset = new Vector2(0f, -0.875f);

        private ProjectilePool _pool;

        internal TurretRhythm Rhythm { get; private set; }
        internal PatrolLane Lane { get; private set; }
        internal CruiserSettingsSO Settings => _settings;
        internal EnemyState PatrolState { get; private set; }
        internal EnemyState ChargeState { get; private set; }

        /// <inheritdoc />
        public override bool IsAlerted => CurrentStateId == EnemyStateId.Charge;

        protected override EnemySettingsSO BaseSettings => _settings;
        protected override EnemyState InitialState => PatrolState;
        protected override Vector2 EyePosition => Hatch;

        private Vector2 Hatch => Position + new Vector2(_hatchOffset.x * -Facing, _hatchOffset.y);

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
            {
                return;
            }

            if (_projectilePrefab == null)
            {
                Debug.LogError($"{name}: {nameof(CruiserBrain)} needs the Projectile Prefab (Prefabs/Enemies/CruiserBomb).", this);
                enabled = false;
                return;
            }

            _pool = new ProjectilePool(_projectilePrefab, _settings.PoolSize, transform, _settings.TargetLayers, _settings.SightBlockers);
        }

        protected override void CreateStates()
        {
            // At least one tick, so a first beat at 0 s still falls on the first tick of the run.
            Rhythm = new TurretRhythm(Mathf.Max(1, ToTicks(_firstShotSeconds)), ToTicks(_periodSeconds), ToTicks(_settings.WarnSeconds));
            PatrolState = new CruiserPatrolState(this);
            ChargeState = new CruiserChargeState(this);
        }

        protected override void OnCaptured(Vector2 spawnPosition)
        {
            Lane = new PatrolLane(spawnPosition.x, spawnPosition.x - _laneLeft, spawnPosition.x + _laneRight,
                PerTick(_settings.FlySpeed), ToTicks(_settings.TurnPauseSeconds), StartsFacingRight ? 1 : -1);
        }

        protected override void OnResetRuntime()
        {
            Rhythm.Reset();
            Lane?.Reset();
            _pool?.ClearAll();
        }

        // Bombs first, in pool order, so they are where the sensors will look this tick.
        protected override void OnTick()
        {
            _pool?.StepAll();
        }

        /// <summary>Only targets under the hatch (within Drop Half Width), with nothing solid in between.</summary>
        public override bool CanTarget(Vector2 eye, Vector2 target)
        {
            return target.y < eye.y
                && Mathf.Abs(target.x - eye.x) <= _settings.DropHalfWidth
                && base.CanTarget(eye, target);
        }

        /// <summary>One tick along the lane; faces the way it is going (turns round at the ends).</summary>
        internal void Fly()
        {
            Lane.Advance();
            MoveTowards(new Vector2(Lane.X, Position.y), float.MaxValue);
            FaceTowards(Position.x + Lane.Direction);
        }

        /// <summary>True when Wren or an echo is below the hatch right now.</summary>
        internal bool HasTargetBelow()
        {
            return TryFindTarget(_settings.DropRange, out _);
        }

        /// <summary>Drops one bomb straight down from the hatch. Skipped if every pooled bomb is still falling.</summary>
        internal void Drop()
        {
            Vector2 step = new Vector2(0f, -PerTick(_settings.BombSpeed));
            if (_pool.TryLaunch(Hatch, step, _settings.DropRange))
            {
                NotifyFired();
            }
        }

#if UNITY_EDITOR
        // Lane (cyan) at the hatch height and the drop column under the car's start spot (red), so a level can be planned.
        private void OnDrawGizmos()
        {
            if (_settings == null)
            {
                return;
            }

            Vector2 origin = Application.isPlaying && Lane != null
                ? new Vector2(Lane.StartX, Position.y)
                : (Vector2)transform.position;
            Vector2 hatch = origin + _hatchOffset;

            Gizmos.color = new Color(0.33f, 0.88f, 1f, 0.9f);
            Vector2 left = hatch + new Vector2(-_laneLeft, 0f);
            Vector2 right = hatch + new Vector2(_laneRight, 0f);
            Gizmos.DrawLine(left, right);
            Gizmos.DrawWireSphere(left, 0.2f);
            Gizmos.DrawWireSphere(right, 0.2f);

            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.6f);
            float half = _settings.DropHalfWidth;
            float depth = _settings.DropRange;
            Gizmos.DrawWireCube(hatch + new Vector2(0f, -depth * 0.5f), new Vector3(half * 2f, depth, 0f));
        }
#endif
    }
}
