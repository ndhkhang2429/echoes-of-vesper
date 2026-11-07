namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Timer behind one flickering neon sign (task 2.17): lit for a calm stretch, then a burst of quick
    /// off / on blinks, then calm again. Plain C# (unit-tested), own System.Random, no allocation per tick.
    /// </summary>
    public sealed class FlickerPattern
    {
        private readonly NeonFlickerSO _settings;
        private readonly System.Random _random;
        private float _timer;
        // Off / on moments left in the current burst. 0 = calm.
        private int _stepsLeft;

        public FlickerPattern(NeonFlickerSO settings, int seed)
        {
            _settings = settings;
            _random = new System.Random(seed);
            IsLit = true;
            // Signs start part-way through their calm stretch, so they never blink all together.
            _timer = Range(0f, settings.CalmRange.y);
        }

        public bool IsLit { get; private set; }

        /// <summary>Advances the pattern. Returns true when IsLit changed this tick. deltaTime 0 (paused) changes nothing.</summary>
        public bool Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return false;
            }

            _timer -= deltaTime;
            if (_timer > 0f)
            {
                return false;
            }

            bool wasLit = IsLit;
            if (_stepsLeft == 0)
            {
                // Calm is over: start a burst of N blinks = 2N moments (off, on, off, on...).
                int min = System.Math.Min(_settings.BlinksRange.x, _settings.BlinksRange.y);
                int max = System.Math.Max(_settings.BlinksRange.x, _settings.BlinksRange.y);
                int count = min + _random.Next(max - min + 1);
                _stepsLeft = System.Math.Max(1, count) * 2;
            }

            _stepsLeft--;
            IsLit = !IsLit;
            if (_stepsLeft == 0)
            {
                // The burst always ends lit.
                IsLit = true;
                _timer = Range(_settings.CalmRange.x, _settings.CalmRange.y);
            }
            else
            {
                _timer = Range(_settings.BlinkRange.x, _settings.BlinkRange.y);
            }

            return IsLit != wasLit;
        }

        private float Range(float a, float b)
        {
            float min = a < b ? a : b;
            float max = a < b ? b : a;
            return min + (float)_random.NextDouble() * (max - min);
        }
    }
}
