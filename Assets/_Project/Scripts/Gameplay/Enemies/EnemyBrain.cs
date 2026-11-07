using System;
using System.Collections.Generic;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Base of every enemy (GDD 7): a kinematic body with a trigger hitbox on the Hazard layer, so every
    /// character's HazardSensor treats touching it like touching spikes (Wren dies, an echo vanishes).
    /// Behaviour is a state machine (EnemyState) stepped once per tick; it only uses tick counts and
    /// its own stored position, never Time.time or the interpolated Transform, so the same run always
    /// meets the same enemy moves and echoes replay without drift.
    /// Resettable: every run starts with the enemy at its scene spot, in its first state, alive.
    /// Runs at order -65: after LevelManager (-100) has reset the level, before HazardSensor (-60), so
    /// a contact seen this tick is seen by the enemy and by the character's sensor alike.
    /// An enemy that explodes on contact keeps its hitbox for that one tick (so the sensor still finds it)
    /// and blows up at the start of the next one.
    /// </summary>
    [DefaultExecutionOrder(-65)]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBrain : MonoBehaviour, IResettable, ITargetFilter
    {
        private const int OverlapCapacity = 4;

        [Header("References")]
        [Tooltip("The level's LevelManager (inside LevelRig). The enemy reads Wren and the echoes from it.")]
        [SerializeField] private LevelManager _levelManager;
        [Tooltip("Trigger collider on the Hazard layer, on this object. Touching it kills Wren / makes an echo vanish.")]
        [SerializeField] private Collider2D _hitbox;

        [Header("Start")]
        [Tooltip("Facing at the start of every run.")]
        [SerializeField] private bool _startsFacingRight;

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private Rigidbody2D _body;
        private ContactFilter2D _targetFilter;
        private ContactFilter2D _wallFilter;
        private SightLine _sight;
        private EnemyState _currentState;
        private Vector2 _spawnPosition;
        private bool _isReady;
        private bool _isExplodePending;

        /// <summary>Raised when the state changes during a run. A reset never raises it.</summary>
        public event Action<EnemyStateId> OnStateChanged;

        /// <summary>Raised on the tick the enemy blows up.</summary>
        public event Action OnExploded;

        /// <summary>Raised on the tick the enemy fires a shot.</summary>
        public event Action OnFired;

        /// <summary>Raised after the enemy is put back for a new run (visuals hide their effects). Not a gameplay event.</summary>
        public event Action OnRestored;

        /// <summary>Destroyed while blown up, otherwise the current state.</summary>
        public EnemyStateId CurrentStateId => IsDestroyed || _currentState == null ? EnemyStateId.Destroyed : _currentState.Id;

        /// <summary>Physics position, updated every tick the enemy moves.</summary>
        public Vector2 Position { get; private set; }

        /// <summary>-1 facing left, 1 facing right.</summary>
        public int Facing { get; private set; } = -1;

        /// <summary>True if the enemy moved on the last tick. Visuals pick the run frames from this.</summary>
        public bool IsMoving { get; private set; }

        /// <summary>True from blowing up until the next run.</summary>
        public bool IsDestroyed { get; private set; }

        /// <summary>True while warning the player before an attack (visuals blink).</summary>
        public virtual bool IsAlerted => false;

        /// <summary>True while the enemy holds its weapon up (visuals show the aim frames). Alerted by default.</summary>
        public virtual bool IsAiming => IsAlerted;

        /// <summary>Facing set in the Inspector for the start of every run.</summary>
        protected bool StartsFacingRight => _startsFacingRight;

        /// <summary>Candidates this tick: Wren, then echoes oldest first.</summary>
        protected TargetSelector Targets { get; } = new TargetSelector();

        /// <summary>The type's settings asset (layers + tuning).</summary>
        protected abstract EnemySettingsSO BaseSettings { get; }

        /// <summary>The state every run starts in.</summary>
        protected abstract EnemyState InitialState { get; }

        /// <summary>Whether touching a target blows this enemy up.</summary>
        protected virtual bool ExplodesOnContact => false;

        /// <summary>Where the enemy looks from. The body centre unless a type says otherwise.</summary>
        protected virtual Vector2 EyePosition => Position;

        protected virtual void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;

            EnemySettingsSO settings = BaseSettings;
            if (_levelManager == null || _hitbox == null || settings == null)
            {
                Debug.LogError($"{name}: {GetType().Name} needs the Level Manager (drag it from LevelRig), a Hitbox and a Settings asset.", this);
                enabled = false;
                return;
            }

            _targetFilter = new ContactFilter2D();
            _targetFilter.SetLayerMask(settings.TargetLayers);
            _targetFilter.useTriggers = false;
            _wallFilter = new ContactFilter2D();
            _wallFilter.SetLayerMask(settings.SightBlockers);
            _wallFilter.useTriggers = false;
            _sight = new SightLine(settings.SightBlockers);

            Position = transform.position;
            Facing = _startsFacingRight ? 1 : -1;
            CreateStates();
            _isReady = true;
        }

        private void FixedUpdate()
        {
            if (!_isReady || IsDestroyed)
            {
                return;
            }

            IsMoving = false;
            OnTick();
            if (_isExplodePending)
            {
                Explode();
                return;
            }

            Targets.Refresh(_levelManager.Player, _levelManager.Echoes);

            // Stay put this tick, so the target's HazardSensor (-60) finds the hitbox where this check found it.
            if (ExplodesOnContact && IsTouchingTarget())
            {
                _isExplodePending = true;
                return;
            }

            EnemyState next = _currentState.Tick();
            if (next != _currentState && !IsDestroyed)
            {
                ChangeState(next);
            }
        }

        /// <inheritdoc />
        public void CaptureState()
        {
            if (!_isReady)
            {
                return;
            }

            _spawnPosition = transform.position;
            OnCaptured(_spawnPosition);
            ResetRuntime();
        }

        /// <summary>Back to the scene spot, first state, alive. Raises no gameplay event.</summary>
        public void RestoreState()
        {
            if (!_isReady)
            {
                return;
            }

            ResetRuntime();
            OnRestored?.Invoke();
        }

        /// <summary>Line of sight by default. Types add their own rules (e.g. the cop: same floor).</summary>
        public virtual bool CanTarget(Vector2 eye, Vector2 target)
        {
            return _sight.IsClear(eye, target);
        }

        /// <summary>Creates the type's states. Called once in Awake.</summary>
        protected abstract void CreateStates();

        /// <summary>Called once at level load with the scene position: build world-space routes here.</summary>
        protected virtual void OnCaptured(Vector2 spawnPosition)
        {
        }

        /// <summary>Called first in every tick while alive, before contact checks and the state (e.g. move bullets).</summary>
        protected virtual void OnTick()
        {
        }

        /// <summary>Called at load and at the start of every run: put the type's own runtime data back.</summary>
        protected virtual void OnResetRuntime()
        {
        }

        /// <summary>Nearest target in range that CanTarget accepts. False when there is none.</summary>
        internal bool TryFindTarget(float range, out Vector2 target)
        {
            return Targets.TryPickNearest(EyePosition, range, this, out target);
        }

        /// <summary>Moves at most <paramref name="step"/> units towards a point. True once the point is reached.</summary>
        internal bool MoveTowards(Vector2 point, float step)
        {
            Vector2 next = Vector2.MoveTowards(Position, point, step);
            if (next != Position)
            {
                FaceTowards(next.x);
                Position = next;
                _body.MovePosition(next);
                IsMoving = true;
            }

            return next == point;
        }

        /// <summary>Turns to face a point, unless it is straight above or below.</summary>
        internal void FaceTowards(float x)
        {
            float dx = x - Position.x;
            if (Mathf.Abs(dx) > 0.001f)
            {
                Facing = dx > 0f ? 1 : -1;
            }
        }

        /// <summary>True when the hitbox overlaps a wall (Ground layer) right now.</summary>
        internal bool IsTouchingWall()
        {
            return _hitbox.Overlap(_wallFilter, _overlaps) > 0;
        }

        /// <summary>Blows the enemy up for the rest of the run: hitbox off, visuals play the explosion.</summary>
        internal void Explode()
        {
            if (IsDestroyed)
            {
                return;
            }

            IsDestroyed = true;
            IsMoving = false;
            _isExplodePending = false;
            _hitbox.enabled = false;
            OnExploded?.Invoke();
        }

        /// <summary>Tells visuals and audio that a shot was fired this tick.</summary>
        internal void NotifyFired()
        {
            OnFired?.Invoke();
        }

        /// <summary>Whole ticks for a duration in seconds.</summary>
        internal static int ToTicks(float seconds)
        {
            return Mathf.Max(0, Mathf.RoundToInt(seconds / Time.fixedDeltaTime));
        }

        /// <summary>Units per tick for a speed in units per second.</summary>
        internal static float PerTick(float unitsPerSecond)
        {
            return unitsPerSecond * Time.fixedDeltaTime;
        }

        private bool IsTouchingTarget()
        {
            return _hitbox.Overlap(_targetFilter, _overlaps) > 0;
        }

        private void ResetRuntime()
        {
            Position = _spawnPosition;
            // Move both so the interpolated Transform does not slide from the old spot.
            transform.position = new Vector3(_spawnPosition.x, _spawnPosition.y, transform.position.z);
            _body.position = _spawnPosition;
            Facing = _startsFacingRight ? 1 : -1;
            IsMoving = false;
            IsDestroyed = false;
            _isExplodePending = false;
            _hitbox.enabled = true;
            OnResetRuntime();

            if (_currentState != null)
            {
                _currentState.Exit();
            }

            _currentState = InitialState;
            _currentState.Enter();
        }

        private void ChangeState(EnemyState next)
        {
            _currentState.Exit();
            _currentState = next;
            _currentState.Enter();
            OnStateChanged?.Invoke(_currentState.Id);
        }
    }
}
