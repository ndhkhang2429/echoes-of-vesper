using System;

namespace EchoGame.Core.Save
{
    /// <summary>A completed level in the save: its id (LevelDataSO.LevelId, e.g. "1-02") and the fewest echoes used.</summary>
    [Serializable]
    public class LevelRecord
    {
        public string LevelId;
        public int BestEchoes;

        public LevelRecord()
        {
        }

        public LevelRecord(string levelId, int bestEchoes)
        {
            LevelId = levelId;
            BestEchoes = bestEchoes;
        }
    }
}
