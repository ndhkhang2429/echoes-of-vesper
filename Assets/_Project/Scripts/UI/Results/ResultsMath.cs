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

        /// <summary>Catalog index of the level after <paramref name="index"/>, or -1 when there is none.</summary>
        public static int NextLevelIndex(int index, int count)
        {
            return index >= 0 && index + 1 < count ? index + 1 : -1;
        }
    }
}
