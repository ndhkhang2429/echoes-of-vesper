using EchoGame.Gameplay.Environment;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// Background flying cars on the main menu (task 2.17). Same settings asset and TrafficSchedule as the
    /// level version (AmbientTraffic), but drawn as UI Images inside the menu backdrop, between the Far and
    /// Mid city layers, in game pixels. Cars come from a pool built in Awake (no Instantiate afterwards) and
    /// run on unscaled time like MenuBackdrop. Lane parallax and sorting order are not used here: sibling
    /// order in the backdrop already puts the cars behind the Mid and Near buildings.
    /// </summary>
    [DisallowMultipleComponent]
    public class MenuTraffic : MonoBehaviour
    {
        // Extra pixels past the frame edge where a car appears or is put back in the pool.
        private const float Margin = 4f;

        private struct Car
        {
            public GameObject GameObject;
            public RectTransform Rect;
            public Image Image;
            public bool Active;
            public float X;
            public float Y;
            public float Velocity;
            public float HalfWidth;
            public float BobPhase;
        }

        [SerializeField] private AmbientTrafficSO _config;
        [Tooltip("Rect the cars fly across (stretched over the whole frame). Empty = this object.")]
        [SerializeField] private RectTransform _area;

        private Car[] _cars = new Car[0];
        private TrafficSchedule _schedule;
        private float _time;

        private void Awake()
        {
            if (_area == null)
            {
                _area = (RectTransform)transform;
            }

            if (_config == null)
            {
                Debug.LogWarning($"{nameof(MenuTraffic)} on {name}: needs a config. Traffic disabled.", this);
                enabled = false;
                return;
            }

            _schedule = new TrafficSchedule(_config, System.Environment.TickCount);
            _cars = new Car[_config.PoolSize];
            for (int i = 0; i < _cars.Length; i++)
            {
                var go = new GameObject("Car " + i, typeof(RectTransform));
                go.layer = gameObject.layer;
                var rect = (RectTransform)go.transform;
                rect.SetParent(_area, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);
                var image = go.AddComponent<Image>();
                image.raycastTarget = false;
                go.SetActive(false);
                _cars[i].GameObject = go;
                _cars[i].Rect = rect;
                _cars[i].Image = image;
            }
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            _time += deltaTime;
            Rect area = _area.rect;

            for (int i = 0; i < _cars.Length; i++)
            {
                if (!_cars[i].Active)
                {
                    continue;
                }

                ref Car car = ref _cars[i];
                car.X += car.Velocity * deltaTime;
                bool gone = car.Velocity > 0f
                    ? car.X - car.HalfWidth > area.width + Margin
                    : car.X + car.HalfWidth < -Margin;
                if (gone)
                {
                    car.Active = false;
                    car.GameObject.SetActive(false);
                    continue;
                }

                Place(ref car);
            }

            if (_schedule.Tick(deltaTime, out TrafficSpawn spawn))
            {
                Spawn(spawn, area);
            }
        }

        private void Spawn(TrafficSpawn spawn, Rect area)
        {
            int slot = -1;
            for (int i = 0; i < _cars.Length; i++)
            {
                if (!_cars[i].Active)
                {
                    slot = i;
                    break;
                }
            }

            if (slot < 0)
            {
                return;
            }

            AmbientTrafficSO.Vehicle vehicle = _config.GetVehicle(spawn.VehicleIndex);
            AmbientTrafficSO.Lane lane = _config.GetLane(spawn.LaneIndex);
            ref Car car = ref _cars[slot];

            Vector2 size = vehicle.Sprite.rect.size * lane.Scale;
            car.Image.sprite = vehicle.Sprite;
            car.Image.color = lane.Tint;
            car.Rect.sizeDelta = new Vector2(Mathf.Round(size.x), Mathf.Round(size.y));
            // Warped City vehicles face left: mirror the ones flying right.
            car.Rect.localScale = new Vector3(spawn.MovingRight ? -1f : 1f, 1f, 1f);

            car.HalfWidth = size.x * 0.5f;
            car.Velocity = spawn.MovingRight ? spawn.SpeedPixels : -spawn.SpeedPixels;
            car.X = spawn.MovingRight ? -car.HalfWidth - Margin : area.width + car.HalfWidth + Margin;
            car.Y = spawn.Height * area.height;
            car.BobPhase = slot * 0.37f;

            car.Active = true;
            car.GameObject.SetActive(true);
            Place(ref car);
        }

        private void Place(ref Car car)
        {
            float y = car.Y;
            if (_config.BobPixels > 0f)
            {
                y += Mathf.Round(Mathf.Sin((_time / _config.BobPeriod + car.BobPhase) * 2f * Mathf.PI) * _config.BobPixels);
            }

            // Whole game pixels, like MenuBackdrop.
            car.Rect.anchoredPosition = new Vector2(Mathf.Round(car.X), Mathf.Round(y));
        }
    }
}
