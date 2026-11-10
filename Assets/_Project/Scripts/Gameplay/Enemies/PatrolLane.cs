using System;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// A fixed back-and-forth flight lane along X, counted in ticks (the Patrol Cruiser, task 3.3b).
    /// Flies at a constant step per tick to one end, waits a few ticks there (turning round), flies back, and so on.
    /// It never looks at targets, so every run (and every replay) has the cruiser at the same spot on the same tick
    /// and the player can learn its route. Plain C# so it can be tested in EditMode.
    /// </summary>
    public sealed class PatrolLane
    {
        /// <param name="startX">Where every run starts (clamped into the lane).</param>
        /// <param name="minX">Left end of the lane.</param>
        /// <param name="maxX">Right end of the lane (a lane with no length = hover in place).</param>
        /// <param name="stepPerTick">Units flown per tick.</param>
        /// <param name="turnPauseTicks">Ticks spent waiting at each end before flying back.</param>
        /// <param name="startDirection">1 = first flies right, -1 = first flies left.</param>
        public PatrolLane(float startX, float minX, float maxX, float stepPerTick, int turnPauseTicks, int startDirection)
        {
            MinX = Math.Min(minX, maxX);
            MaxX = Math.Max(minX, maxX);
            StartX = Math.Max(MinX, Math.Min(MaxX, startX));
            StepPerTick = Math.Max(0f, stepPerTick);
            TurnPauseTicks = Math.Max(0, turnPauseTicks);
            StartDirection = startDirection >= 0 ? 1 : -1;
            Reset();
        }

        public float MinX { get; }
        public float MaxX { get; }
        public float StartX { get; }
        public float StepPerTick { get; }
        public int TurnPauseTicks { get; }
        public int StartDirection { get; }

        /// <summary>Current position along the lane.</summary>
        public float X { get; private set; }

        /// <summary>1 flying (or about to fly) right, -1 left. Flips the moment an end is reached.</summary>
        public int Direction { get; private set; }

        /// <summary>True while waiting at an end.</summary>
        public bool IsPaused => _pauseLeft > 0;

        private int _pauseLeft;

        /// <summary>Back to the start of the run.</summary>
        public void Reset()
        {
            X = StartX;
            Direction = StartDirection;
            _pauseLeft = 0;
        }

        /// <summary>One tick of flight (or of waiting at an end).</summary>
        public void Advance()
        {
            if (MaxX - MinX <= 0f || StepPerTick <= 0f)
            {
                return;
            }

            if (_pauseLeft > 0)
            {
                _pauseLeft--;
                return;
            }

            float end = Direction > 0 ? MaxX : MinX;
            float left = end - X;
            if (Math.Abs(left) <= StepPerTick)
            {
                // Land exactly on the end, turn round, wait there.
                X = end;
                Direction = -Direction;
                _pauseLeft = TurnPauseTicks;
                return;
            }

            X += Direction * StepPerTick;
        }
    }
}
