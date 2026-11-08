using System;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// The turret's fixed firing rhythm, counted in ticks from the start of the run (GDD 7: "bắn theo chu kỳ cố định").
    /// Shots fall on ticks First, First + Period, First + 2 × Period …; the last Warn ticks before each shot are the
    /// warning. The rhythm never looks at targets, so the player can read it and plan around it, and every run
    /// (and every replay) meets the same shots. Plain C# so it can be tested in EditMode.
    /// </summary>
    public sealed class TurretRhythm
    {
        /// <param name="firstShotTick">Tick of the first shot (1 = the first tick of the run).</param>
        /// <param name="periodTicks">Ticks between two shots (at least 1).</param>
        /// <param name="warnTicks">Ticks of warning before each shot (kept below the period).</param>
        public TurretRhythm(int firstShotTick, int periodTicks, int warnTicks)
        {
            FirstShotTick = Math.Max(1, firstShotTick);
            PeriodTicks = Math.Max(1, periodTicks);
            WarnTicks = Math.Max(0, Math.Min(warnTicks, PeriodTicks - 1));
        }

        public int FirstShotTick { get; }
        public int PeriodTicks { get; }
        public int WarnTicks { get; }

        /// <summary>Ticks counted since the last Reset (0 before the first Advance).</summary>
        public int Tick { get; private set; }

        /// <summary>Ticks until the next shot; 0 on a shot tick.</summary>
        public int TicksToNextShot
        {
            get
            {
                if (Tick < FirstShotTick)
                {
                    return FirstShotTick - Tick;
                }

                return (PeriodTicks - (Tick - FirstShotTick) % PeriodTicks) % PeriodTicks;
            }
        }

        /// <summary>True during the warning before a shot (not on the shot tick itself).</summary>
        public bool IsWarning
        {
            get
            {
                int left = TicksToNextShot;
                return left > 0 && left <= WarnTicks;
            }
        }

        /// <summary>Back to the start of the run.</summary>
        public void Reset()
        {
            Tick = 0;
        }

        /// <summary>Counts one tick. True when the turret fires on this tick.</summary>
        public bool Advance()
        {
            Tick++;
            return TicksToNextShot == 0;
        }
    }
}
