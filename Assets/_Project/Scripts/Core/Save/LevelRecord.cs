using System;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// A completed level in the save: its id (LevelDataSO.LevelId, e.g. "1-02"), the fewest echoes used,
    /// and (task 4.4b) the fastest solve time and the most stars. Each best is kept on its own, so the
    /// fewest echoes and the fastest time may come from different completions.
    /// </summary>
    [Serializable]
    public class LevelRecord
    {
        public string LevelId;
        public int BestEchoes;
        /// <summary>Fastest solve time in seconds. 0 = none yet (a level completed before task 4.4b).</summary>
        public float BestTime;
        /// <summary>Most stars earned, 0–3.</summary>
        public int BestStars;

        public bool HasTime => BestTime > 0f;

        public LevelRecord()
        {
        }

        public LevelRecord(string levelId, int bestEchoes)
        {
            LevelId = levelId;
            BestEchoes = bestEchoes;
        }

        public LevelRecord(string levelId, int bestEchoes, float bestTime, int bestStars)
        {
            LevelId = levelId;
            BestEchoes = bestEchoes;
            BestTime = bestTime;
            BestStars = bestStars;
        }
    }
}
