using EchoGame.Gameplay.Actors;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// A solid platform that travels between stops when it gets a signal (GDD 6, Khu 2).
    /// A kinematic body on the Ground layer: Wren and echoes stand on it, and through IMovingGround
    /// the CharacterMotor carries them along. The path is worked out by PlatformPath, one fixed step
    /// per tick, so the same signals always move it the same way and echoes riding it replay exactly.
    /// Runs after signal sources (-50), so a plate pressed this tick moves it this tick, and before
    /// the motors (100), so riders read this tick's Velocity and move with it in the same physics step.
    /// Root scale sets the size (e.g. 3 × 0.5); the "Visual" child keeps the pixels square (PixelSpriteFit).
    /// </summary>
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class MovingPlatform : SignalReceiver, IMovingGround
    {
        [Header("Path")]
        [Tooltip("Stops, relative to where the platform sits in the scene, in units. Keep the first at (0, 0).")]
        [SerializeField] private Vector2[] _points = { Vector2.zero, new Vector2(0f, 4f) };
        [Tooltip("LoopWhileOn: back and forth while on, freezes when off.\nGoToEndWhileOn: to the last stop while on, back to the first when off.")]
        [SerializeField] private PlatformMode _mode = PlatformMode.GoToEndWhileOn;
        [Tooltip("Units per second. Wren runs at 7.")]
        [SerializeField, Min(0.1f)] private float _speed = 3f;
        [Tooltip("Pause at each stop, in seconds (LoopWhileOn only).")]
        [SerializeField, Min(0f)] private float _waitSeconds = 0.5f;
        [Tooltip("Runs without any signal (sources and logic are still required but ignored).")]
        [SerializeField] private bool _alwaysOn;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Color _onColor = Color.white;
        [SerializeField] private Color _offColor = new Color(0.6f, 0.6f, 0.7f);

        private Rigidbody2D _body;
        private PlatformPath _path;
        private Vector2 _origin;

        /// <summary>Velocity the platform moves with in this physics step.</summary>
        public Vector2 Velocity { get; private set; }

        /// <summary>True while the platform is allowed to run.</summary>
        public bool IsRunning => _path != null && _path.IsOn;

        protected override void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;

            _origin = transform.position;
            Vector2[] worldPoints = BuildWorldPoints(_origin);
            int waitTicks = Mathf.RoundToInt(_waitSeconds / Time.fixedDeltaTime);
            _path = new PlatformPath(worldPoints, _speed * Time.fixedDeltaTime, waitTicks, _mode);

            base.Awake();
        }

        private void FixedUpdate()
        {
            Vector2 previous = _path.Position;
            Vector2 next = _path.Step();
            Velocity = (next - previous) / Time.fixedDeltaTime;
            if (next != previous)
            {
                _body.MovePosition(next);
            }
        }

        /// <inheritdoc />
        protected override void OnRunStart()
        {
            _path.Reset();
            Velocity = Vector2.zero;

            // Move both so the interpolated Transform does not slide from the old spot.
            Vector2 home = _path.Position;
            transform.position = new Vector3(home.x, home.y, transform.position.z);
            _body.position = home;
        }

        /// <inheritdoc />
        protected override void ApplyState(bool isActive)
        {
            bool isOn = isActive || _alwaysOn;
            _path.SetOn(isOn);

            if (_renderer != null)
            {
                _renderer.color = isOn ? _onColor : _offColor;
            }
        }

        private Vector2[] BuildWorldPoints(Vector2 origin)
        {
            if (_points == null || _points.Length == 0)
            {
                Debug.LogWarning($"{name}: {nameof(MovingPlatform)} has no stops, it will not move.", this);
                return new[] { origin };
            }

            var world = new Vector2[_points.Length];
            for (int i = 0; i < _points.Length; i++)
            {
                world[i] = origin + _points[i];
            }

            return world;
        }

#if UNITY_EDITOR
        // Draws the path and a box at every stop, so the route can be planned in the Scene view.
        private void OnDrawGizmos()
        {
            if (_points == null || _points.Length == 0)
            {
                return;
            }

            Vector2 origin = Application.isPlaying ? _origin : (Vector2)transform.position;
            Vector2 size = transform.lossyScale;
            if (TryGetComponent(out BoxCollider2D box))
            {
                size = Vector2.Scale(box.size, size);
            }

            Gizmos.color = new Color(0.33f, 0.88f, 1f, 0.9f);
            for (int i = 0; i < _points.Length; i++)
            {
                Vector2 point = origin + _points[i];
                Gizmos.DrawWireCube(point, size);
                if (i > 0)
                {
                    Gizmos.DrawLine(origin + _points[i - 1], point);
                }
            }
        }
#endif
    }
}
