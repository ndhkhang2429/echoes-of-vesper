using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Patrol drone (GDD 7, debut 2-4): flies its route; when the nearest target (Wren or an echo) comes within
    /// sight, it stops and blinks (Windup), then dives in a straight line at where the target is at that moment,
    /// a little past it (Dive). By default it explodes on touching a target (Wren dies, an echo vanishes) or a wall,
    /// so an echo walking ahead "spends" the drone and Wren passes safely: the echo is the decoy.
    /// After a miss it hovers (Recover), flies back to where it started the dive (Return), then patrols on.
    /// Patrol: Patrol → Windup → Dive → Recover → Return → Patrol.
    /// </summary>
    public class DroneBrain : EnemyBrain
    {
        [Header("Drone")]
        [SerializeField] private DroneSettingsSO _settings;
        [Tooltip("Route stops relative to where the drone sits in the scene, in units. Keep the first at (0, 0). " +
                 "Flown in order, then back to the first. One stop = hover in place.")]
        [SerializeField] private Vector2[] _points = { Vector2.zero, new Vector2(-4f, 0f) };

        private Vector2[] _worldPoints = new Vector2[0];
        private int _nextPoint;

        internal DroneSettingsSO Settings => _settings;
        internal EnemyState PatrolState { get; private set; }
        internal EnemyState WindupState { get; private set; }
        internal EnemyState DiveState { get; private set; }
        internal EnemyState RecoverState { get; private set; }
        internal EnemyState ReturnState { get; private set; }

        /// <summary>Where the target was last seen; the dive aims here.</summary>
        internal Vector2 LastSeenTarget { get; set; }

        /// <summary>Where the dive ends (aim point plus overshoot).</summary>
        internal Vector2 DiveEnd { get; private set; }

        /// <summary>Where the drone left its route; it flies back here after a miss.</summary>
        internal Vector2 ReturnPoint { get; set; }

        /// <summary>The route stop the drone is flying to.</summary>
        internal Vector2 CurrentPatrolPoint => _worldPoints.Length > 0 ? _worldPoints[_nextPoint] : Position;

        /// <inheritdoc />
        public override bool IsAlerted => CurrentStateId == EnemyStateId.Windup;

        protected override EnemySettingsSO BaseSettings => _settings;
        protected override EnemyState InitialState => PatrolState;
        protected override bool ExplodesOnContact => _settings.ExplodesOnContact;

        protected override void CreateStates()
        {
            PatrolState = new DronePatrolState(this);
            WindupState = new DroneWindupState(this);
            DiveState = new DroneDiveState(this);
            RecoverState = new DroneRecoverState(this);
            ReturnState = new DroneReturnState(this);
        }

        protected override void OnCaptured(Vector2 spawnPosition)
        {
            int count = _points != null && _points.Length > 0 ? _points.Length : 1;
            _worldPoints = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                _worldPoints[i] = spawnPosition + (_points != null && _points.Length > 0 ? _points[i] : Vector2.zero);
            }
        }

        protected override void OnResetRuntime()
        {
            // The first stop is the spawn, so the drone starts flying to the second.
            _nextPoint = _worldPoints.Length > 1 ? 1 : 0;
            LastSeenTarget = Position;
            ReturnPoint = Position;
            DiveEnd = Position;
        }

        /// <summary>Moves on to the next route stop, looping back to the first.</summary>
        internal void AdvancePatrolPoint()
        {
            if (_worldPoints.Length > 0)
            {
                _nextPoint = (_nextPoint + 1) % _worldPoints.Length;
            }
        }

        /// <summary>Fixes the dive line: from here through the last seen target, plus the overshoot.</summary>
        internal void AimDive()
        {
            Vector2 toTarget = LastSeenTarget - Position;
            float distance = toTarget.magnitude;
            DiveEnd = distance > 0.0001f
                ? Position + toTarget / distance * (distance + _settings.DiveOvershoot)
                : Position;
            FaceTowards(DiveEnd.x);
        }

#if UNITY_EDITOR
        // Route (cyan) and sight radius (red), so a level can be planned in the Scene view.
        private void OnDrawGizmos()
        {
            Vector2 origin = Application.isPlaying && _worldPoints.Length > 0 ? _worldPoints[0] : (Vector2)transform.position;
            if (_points != null && _points.Length > 0)
            {
                Gizmos.color = new Color(0.33f, 0.88f, 1f, 0.9f);
                for (int i = 0; i < _points.Length; i++)
                {
                    Vector2 a = origin + _points[i];
                    Vector2 b = origin + _points[(i + 1) % _points.Length];
                    Gizmos.DrawWireSphere(a, 0.25f);
                    Gizmos.DrawLine(a, b);
                }
            }

            if (_settings != null)
            {
                Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.35f);
                Gizmos.DrawWireSphere(transform.position, _settings.SightRadius);
            }
        }
#endif
    }
}
