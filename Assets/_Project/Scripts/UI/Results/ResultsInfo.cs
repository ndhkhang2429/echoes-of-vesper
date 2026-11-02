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
        /// <summary>False when the level has no Memory Fragment: the fragment line stays empty.</summary>
        public bool HasFragment;
        public bool IsFragmentFound;
        public string FragmentTitle;
        /// <summary>False on the last level of the catalog: the Next Level row is hidden.</summary>
        public bool HasNextLevel;
    }
}
