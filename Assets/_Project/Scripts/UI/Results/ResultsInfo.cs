namespace EchoGame.UI.Results
{
    /// <summary>Everything the results screen shows for one completed level.</summary>
    public struct ResultsInfo
    {
        public string LevelName;
        public string AreaName;
        /// <summary>False on a level without echoes (1-1): the echoes and best lines are hidden.</summary>
        public bool UsesEchoes;
        public int Echoes;
        public int Par;
        public int BestEchoes;
        public bool IsNewBest;
        /// <summary>Solve time of this completion, in seconds (task 4.4b).</summary>
        public float Time;
        /// <summary>Stars (0–3) this completion earned.</summary>
        public int Stars;
        /// <summary>Fastest time ever, this one included.</summary>
        public float BestTime;
        public bool IsNewBestTime;
        /// <summary>Seconds for 3, 2 and 1 stars, shown under the time.</summary>
        public float GoldTime;
        public float SilverTime;
        public float BronzeTime;
        /// <summary>False when the level has no Memory Fragment: the fragment line stays empty.</summary>
        public bool HasFragment;
        public bool IsFragmentFound;
        public string FragmentTitle;
        /// <summary>False on the last level of the catalog: the Next Level row is hidden.</summary>
        public bool HasNextLevel;
    }
}
