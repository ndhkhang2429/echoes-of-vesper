namespace EchoGame.UI.Results
{
    /// <summary>How the echoes used compare with the level's par.</summary>
    public enum ParResult
    {
        Under,
        On,
        Over,
    }

    /// <summary>Pure helpers for the results screen, kept apart for EditMode tests.</summary>
    public static class ResultsMath
    {
        public static ParResult CompareToPar(int echoes, int par)
        {
            return echoes < par ? ParResult.Under : echoes == par ? ParResult.On : ParResult.Over;
        }

        /// <summary>"UNDER PAR!", "ON PAR" or "OVER PAR".</summary>
        public static string ParLabel(ParResult result)
        {
            switch (result)
            {
                case ParResult.Under:
                    return "UNDER PAR!";
                case ParResult.On:
                    return "ON PAR";
                default:
                    return "OVER PAR";
            }
        }

        /// <summary>"2 / PAR 1".</summary>
        public static string FormatEchoes(int echoes, int par)
        {
            return echoes + " / PAR " + par;
        }

        /// <summary>Shown for a time that was never recorded (a level completed before task 4.4b).</summary>
        public const string NoTime = "-:--.-";

        /// <summary>
        /// "0:42.5", "12:03.0": minutes, seconds and tenths, rounded down so a time never looks faster than it
        /// was. <see cref="NoTime"/> for 0 or less.
        /// </summary>
        public static string FormatTime(float seconds)
        {
            if (seconds <= 0f)
            {
                return NoTime;
            }

            // Tenths, rounded down; the small offset stops 42.5 stored as 42.4999 from showing 42.4.
            int tenths = (int)System.Math.Floor(seconds * 10f + 0.001f);
            int minutes = tenths / 600;
            int secondsPart = (tenths / 10) % 60;
            int tenth = tenths % 10;
            return minutes + ":" + secondsPart.ToString("00") + "." + tenth;
        }

        /// <summary>Whole seconds as "0:45", "1:30", for the star goals.</summary>
        public static string FormatGoal(float seconds)
        {
            int whole = (int)System.Math.Floor(System.Math.Max(0f, seconds) + 0.001f);
            return whole / 60 + ":" + (whole % 60).ToString("00");
        }

        /// <summary>"0:45  1:10  1:55": the times for 3, 2 and 1 stars.</summary>
        public static string FormatGoals(float gold, float silver, float bronze)
        {
            return FormatGoal(gold) + "  " + FormatGoal(silver) + "  " + FormatGoal(bronze);
        }

        /// <summary>"12/60": stars earned out of every star in the game.</summary>
        public static string FormatStarTotal(int stars, int levelCount, int starsPerLevel)
        {
            return stars + "/" + (levelCount * starsPerLevel);
        }

        /// <summary>Catalog index of the level after <paramref name="index"/>, or -1 when there is none.</summary>
        public static int NextLevelIndex(int index, int count)
        {
            return index >= 0 && index + 1 < count ? index + 1 : -1;
        }
    }
}
