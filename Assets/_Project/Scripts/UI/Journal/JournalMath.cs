namespace EchoGame.UI.Journal
{
    /// <summary>Pure helpers of the journal, kept apart so EditMode tests can check them.</summary>
    public static class JournalMath
    {
        /// <summary>Moves a selection by <paramref name="delta"/> and wraps around both ends. 0 when the list is empty.</summary>
        public static int Step(int index, int delta, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int next = (index + delta) % count;
            return next < 0 ? next + count : next;
        }

        /// <summary>
        /// Level id as the player reads it: "1-02" becomes "1-2". Ids in another form are shown unchanged.
        /// </summary>
        public static string FormatLevel(string levelId)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return string.Empty;
            }

            int dash = levelId.IndexOf('-');
            if (dash <= 0 || !int.TryParse(levelId.Substring(dash + 1), out int number))
            {
                return levelId;
            }

            return levelId.Substring(0, dash) + "-" + number;
        }

        /// <summary>Alpha of the "fragment found" notice: full, then fading out over the last <paramref name="fadeDuration"/> seconds.</summary>
        public static float ToastAlpha(float timeLeft, float fadeDuration)
        {
            if (timeLeft <= 0f)
            {
                return 0f;
            }

            if (fadeDuration <= 0f || timeLeft >= fadeDuration)
            {
                return 1f;
            }

            return timeLeft / fadeDuration;
        }
    }
}
