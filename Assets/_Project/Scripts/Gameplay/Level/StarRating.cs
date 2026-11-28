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

        // Balancing rule (task 4.5): gold = the best clean solve × 1.25, so a player who knows the solution
        // has room for a small slip; silver = 2 × gold; bronze = 3.4 × gold but at least gold + 2 minutes, so a
        // new player who has to think still earns a star on short levels. All rounded up to 5 s.
        public const float GoldMargin = 1.25f;
        public const float SilverRatio = 2f;
        public const float BronzeRatio = 3.4f;
        public const float BronzeMinExtra = 120f;
        public const float RoundStep = 5f;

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

        /// <summary>
        /// Star times from the best known solve of a level (task 4.5, Level Balance window). Gold is never under
        /// one RoundStep, so a level is never impossible to 3-star because of rounding.
        /// </summary>
        public static void SuggestTimes(float bestSolveSeconds, out float gold, out float silver, out float bronze)
        {
            gold = Mathf.Max(RoundStep, RoundUp(Mathf.Max(0f, bestSolveSeconds) * GoldMargin));
            silver = RoundUp(gold * SilverRatio);
            bronze = Mathf.Max(RoundUp(gold * BronzeRatio), gold + BronzeMinExtra);
        }

        /// <summary>Rounds up to the next multiple of RoundStep; a value already on a step stays (12.0001 → 15, 10 → 10).</summary>
        public static float RoundUp(float seconds)
        {
            return Mathf.Ceil(seconds / RoundStep - 0.0001f) * RoundStep;
        }

        /// <summary>Seconds for a whole number of physics ticks. Ticks keep the clock in step with the echoes.</summary>
        public static float TicksToSeconds(int ticks, float fixedDeltaTime)
        {
            return Mathf.Max(0, ticks) * fixedDeltaTime;
        }
    }
}
