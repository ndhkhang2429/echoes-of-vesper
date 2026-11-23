using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Stars for a solve time (task 4.4b): 3 at or under the gold time, 2 at or under silver, 1 at or under
    /// bronze, 0 slower (the level still counts as completed). The solve time is the whole time spent in the
    /// level, every run added up, dead runs and restarts included, pauses left out (see LevelManager.SolveTime).
    /// Pure functions, for EditMode tests.
    /// </summary>
    public static class StarRating
    {
        public const int MaxStars = 3;

        public static int Rate(float seconds, float goldTime, float silverTime, float bronzeTime)
        {
            if (seconds < 0f)
            {
                return 0;
            }

            if (seconds <= goldTime)
            {
                return 3;
            }

            if (seconds <= silverTime)
            {
                return 2;
            }

            return seconds <= bronzeTime ? 1 : 0;
        }

        /// <summary>Seconds for a whole number of physics ticks. Ticks keep the clock in step with the echoes.</summary>
        public static float TicksToSeconds(int ticks, float fixedDeltaTime)
        {
            return Mathf.Max(0, ticks) * fixedDeltaTime;
        }
    }
}
