namespace EchoGame.Gameplay.Environment
{
    /// <summary>What one new background car looks like and how it moves (task 2.17).</summary>
    public struct TrafficSpawn
    {
        public int VehicleIndex;
        public int LaneIndex;
        public bool MovingRight;
        /// <summary>Game pixels per second, always positive.</summary>
        public float SpeedPixels;
        /// <summary>0 = bottom of the view, 1 = top.</summary>
        public float Height;
    }

    /// <summary>
    /// Decides when the next background car appears and rolls its vehicle, lane, direction, speed and height
    /// (task 2.17). Plain C# so it can be unit-tested and shared by the level and main-menu views.
    /// Uses its own System.Random, never UnityEngine.Random, so ambient traffic can never change any other
    /// random sequence in the game. Allocates nothing after construction.
    /// </summary>
    public sealed class TrafficSchedule
    {
        // Two cars in a row are at least this far apart in height (fraction of the view), so the sky
        // does not look like one fixed lane. Re-rolled a few times, never looped forever.
        public const float MinHeightGap = 0.15f;
        private const int HeightRolls = 6;

        private readonly AmbientTrafficSO _config;
        private readonly System.Random _random;
        private float _timer;
        private float _lastHeight = -1f;

        public TrafficSchedule(AmbientTrafficSO config, int seed)
        {
            _config = config;
            _random = new System.Random(seed);
            _timer = Range(config.FirstDelayRange);
        }

        /// <summary>Seconds left before the next car.</summary>
        public float TimeUntilNext => _timer;

        /// <summary>
        /// Advances the timer. Returns true (once) when a car is due, with its settings in <paramref name="spawn"/>.
        /// A deltaTime of 0 (game paused) never spawns.
        /// </summary>
        public bool Tick(float deltaTime, out TrafficSpawn spawn)
        {
            spawn = default;
            if (deltaTime <= 0f || !_config.CanSpawn)
            {
                return false;
            }

            _timer -= deltaTime;
            if (_timer > 0f)
            {
                return false;
            }

            // A long hitch never queues several cars: the next one is a full interval away.
            _timer = Range(_config.IntervalRange);

            spawn.VehicleIndex = PickVehicle();
            spawn.LaneIndex = PickLane();
            spawn.MovingRight = _random.NextDouble() < 0.5;
            spawn.SpeedPixels = Range(_config.GetLane(spawn.LaneIndex).SpeedRange);
            spawn.Height = RollHeight();
            return true;
        }

        private float RollHeight()
        {
            float height = Range(_config.HeightRange);
            for (int i = 1; i < HeightRolls && _lastHeight >= 0f && System.Math.Abs(height - _lastHeight) < MinHeightGap; i++)
            {
                height = Range(_config.HeightRange);
            }

            _lastHeight = height;
            return height;
        }

        private int PickVehicle()
        {
            float total = 0f;
            for (int i = 0; i < _config.VehicleCount; i++)
            {
                total += _config.GetVehicleWeight(i);
            }

            float roll = (float)_random.NextDouble() * total;
            int last = 0;
            for (int i = 0; i < _config.VehicleCount; i++)
            {
                float weight = _config.GetVehicleWeight(i);
                if (weight <= 0f)
                {
                    continue;
                }

                last = i;
                if (roll < weight)
                {
                    return i;
                }

                roll -= weight;
            }

            return last;
        }

        private int PickLane()
        {
            float total = 0f;
            for (int i = 0; i < _config.LaneCount; i++)
            {
                total += _config.GetLaneWeight(i);
            }

            float roll = (float)_random.NextDouble() * total;
            int last = 0;
            for (int i = 0; i < _config.LaneCount; i++)
            {
                float weight = _config.GetLaneWeight(i);
                if (weight <= 0f)
                {
                    continue;
                }

                last = i;
                if (roll < weight)
                {
                    return i;
                }

                roll -= weight;
            }

            return last;
        }

        private float Range(UnityEngine.Vector2 range)
        {
            float min = range.x < range.y ? range.x : range.y;
            float max = range.x < range.y ? range.y : range.x;
            return min + (float)_random.NextDouble() * (max - min);
        }
    }
}
