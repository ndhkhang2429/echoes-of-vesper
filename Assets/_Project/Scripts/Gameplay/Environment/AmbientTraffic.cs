using UnityEngine;
using UnityEngine.Rendering;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Background flying cars in a level (task 2.17). Lives on the Background_Undercity prefab, so every
    /// level that uses that background gets traffic.
    /// - Object Pool: the cars are created once in Awake (pool size from the SO) and only shown or hidden
    ///   afterwards, so nothing is instantiated or allocated while playing.
    /// - Each car flies in a depth lane with its own parallax follow, like ParallaxLayer, so far cars move
    ///   less with the camera. Positions are written right before the camera renders, after Cinemachine.
    /// - Runs on scaled time: cars freeze when the game is paused (timeScale 0). It is not IResettable,
    ///   so restarting a run does not touch them.
    /// Purely visual: no colliders, no physics, no UnityEngine.Random, nothing in FixedUpdate, so echo
    /// playback cannot be affected.
    /// </summary>
    [DisallowMultipleComponent]
    public class AmbientTraffic : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;
        // Extra distance past the view edge where a car appears or is put back in the pool, in units.
        private const float SpawnMargin = 0.5f;
        private const float DespawnMargin = 1f;
        // Put a car back if the camera has run this far away from it (e.g. camera cut to a far spot).
        private const float LostDistance = 8f;

        private struct Car
        {
            public GameObject GameObject;
            public Transform Transform;
            public SpriteRenderer Renderer;
            public bool Active;
            public float LaneX;
            public float LaneY;
            public float Velocity;
            public float Follow;
            public float HalfWidth;
            public float BobPhase;
        }

        [SerializeField] private AmbientTrafficSO _config;
        [Tooltip("Camera to follow. Empty = Camera.main.")]
        [SerializeField] private Camera _camera;
        [Tooltip("Material for the cars. Empty = the default sprite material. The installer copies the one the background layers use.")]
        [SerializeField] private Material _material;
        [Tooltip("0 = different traffic every time the scene loads. Any other number repeats the same traffic.")]
        [SerializeField] private int _seed;

        private Car[] _cars = new Car[0];
        private TrafficSchedule _schedule;
        private Transform _cameraTransform;
        private float _time;

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_config == null || _camera == null)
            {
                Debug.LogWarning($"{nameof(AmbientTraffic)} on {name}: needs a config and a camera. Traffic disabled.", this);
                enabled = false;
                return;
            }

            _cameraTransform = _camera.transform;
            _schedule = new TrafficSchedule(_config, _seed != 0 ? _seed : System.Environment.TickCount);
            BuildPool();
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        }

        private void BuildPool()
        {
            _cars = new Car[_config.PoolSize];
            for (int i = 0; i < _cars.Length; i++)
            {
                var go = new GameObject("Car " + i);
                go.transform.SetParent(transform, false);
                var spriteRenderer = go.AddComponent<SpriteRenderer>();
                spriteRenderer.sortingLayerName = _config.SortingLayerName;
                if (_material != null)
                {
                    spriteRenderer.sharedMaterial = _material;
                }

                go.SetActive(false);
                _cars[i].GameObject = go;
                _cars[i].Transform = go.transform;
                _cars[i].Renderer = spriteRenderer;
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            _time += deltaTime;

            Vector3 cameraPosition = _cameraTransform.position;
            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;

            for (int i = 0; i < _cars.Length; i++)
            {
                if (!_cars[i].Active)
                {
                    continue;
                }

                _cars[i].LaneX += _cars[i].Velocity * deltaTime;
                if (IsGone(ref _cars[i], cameraPosition.x, halfWidth))
                {
                    _cars[i].Active = false;
                    _cars[i].GameObject.SetActive(false);
                }
            }

            if (_schedule.Tick(deltaTime, out TrafficSpawn spawn))
            {
                Spawn(spawn, cameraPosition, halfWidth, halfHeight);
            }
        }

        private void Spawn(TrafficSpawn spawn, Vector3 cameraPosition, float halfWidth, float halfHeight)
        {
            int slot = FreeSlot();
            if (slot < 0)
            {
                // Sky already full: skip this car, the schedule has already rolled the next one.
                return;
            }

            AmbientTrafficSO.Vehicle vehicle = _config.GetVehicle(spawn.VehicleIndex);
            AmbientTrafficSO.Lane lane = _config.GetLane(spawn.LaneIndex);
            ref Car car = ref _cars[slot];

            car.Renderer.sprite = vehicle.Sprite;
            car.Renderer.color = lane.Tint;
            car.Renderer.sortingOrder = lane.SortingOrder;
            // Warped City vehicles face left.
            car.Renderer.flipX = spawn.MovingRight;
            car.Transform.localScale = new Vector3(lane.Scale, lane.Scale, 1f);

            car.HalfWidth = vehicle.Sprite.bounds.extents.x * lane.Scale;
            car.Follow = lane.Follow;
            car.Velocity = (spawn.MovingRight ? 1f : -1f) * spawn.SpeedPixels / PixelsPerUnit;
            car.BobPhase = slot * 0.37f;

            float startOffset = halfWidth + car.HalfWidth + SpawnMargin;
            float worldX = cameraPosition.x + (spawn.MovingRight ? -startOffset : startOffset);
            float worldY = cameraPosition.y - halfHeight + spawn.Height * 2f * halfHeight;
            car.LaneX = worldX - cameraPosition.x * car.Follow;
            car.LaneY = worldY - cameraPosition.y * car.Follow;

            car.Active = true;
            car.GameObject.SetActive(true);
            Place(ref car, cameraPosition);
        }

        private int FreeSlot()
        {
            for (int i = 0; i < _cars.Length; i++)
            {
                if (!_cars[i].Active)
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool IsGone(ref Car car, float cameraX, float halfWidth)
        {
            float relative = car.LaneX + cameraX * car.Follow - cameraX;
            float limit = halfWidth + car.HalfWidth + DespawnMargin;
            if (car.Velocity > 0f && relative > limit)
            {
                return true;
            }

            if (car.Velocity < 0f && relative < -limit)
            {
                return true;
            }

            return Mathf.Abs(relative) > limit + LostDistance;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera != _camera)
            {
                return;
            }

            Vector3 cameraPosition = _cameraTransform.position;
            for (int i = 0; i < _cars.Length; i++)
            {
                if (_cars[i].Active)
                {
                    Place(ref _cars[i], cameraPosition);
                }
            }
        }

        private void Place(ref Car car, Vector3 cameraPosition)
        {
            float x = car.LaneX + cameraPosition.x * car.Follow;
            float y = car.LaneY + cameraPosition.y * car.Follow;

            if (_config.BobPixels > 0f)
            {
                float wave = Mathf.Sin((_time / _config.BobPeriod + car.BobPhase) * 2f * Mathf.PI);
                y += Mathf.Round(wave * _config.BobPixels) / PixelsPerUnit;
            }

            // Snap to the pixel grid so cars do not shimmer against the background.
            x = Mathf.Round(x * PixelsPerUnit) / PixelsPerUnit;
            y = Mathf.Round(y * PixelsPerUnit) / PixelsPerUnit;
            car.Transform.position = new Vector3(x, y, transform.position.z);
        }
    }
}
