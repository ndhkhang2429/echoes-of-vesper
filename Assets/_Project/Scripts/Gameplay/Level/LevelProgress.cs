using System.Collections.Generic;
using EchoGame.Core.Save;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Which levels are open (GDD 9: levels unlock one after another). Worked out from the save's completed
    /// levels and the catalog order, never stored, so a level added later slots in without breaking saves.
    /// Pure functions on level ids, for EditMode tests.
    /// </summary>
    public static class LevelProgress
    {
        /// <summary>
        /// The first level is always open; any other is open once the level before it is completed.
        /// A level already completed stays open even if a new level is put in front of it later.
        /// </summary>
        public static bool IsUnlocked(IReadOnlyList<string> levelIds, int index, SaveData save)
        {
            if (levelIds == null || index < 0 || index >= levelIds.Count)
            {
                return false;
            }

            if (index == 0 || save == null)
            {
                return index == 0;
            }

            return save.IsLevelCompleted(levelIds[index]) || save.IsLevelCompleted(levelIds[index - 1]);
        }

        /// <summary>
        /// Where "Continue" goes: the first open level not completed yet; when every open level is
        /// completed, the last open one. -1 for an empty catalog.
        /// </summary>
        public static int ContinueIndex(IReadOnlyList<string> levelIds, SaveData save)
        {
            if (levelIds == null || levelIds.Count == 0)
            {
                return -1;
            }

            int lastOpen = 0;
            for (int i = 0; i < levelIds.Count; i++)
            {
                if (!IsUnlocked(levelIds, i, save))
                {
                    continue;
                }

                if (save == null || !save.IsLevelCompleted(levelIds[i]))
                {
                    return i;
                }

                lastOpen = i;
            }

            return lastOpen;
        }

        /// <summary>True once any level has been completed (the main menu then says Continue, not New Game).</summary>
        public static bool HasProgress(SaveData save)
        {
            return save != null && (save.CompletedLevelCount > 0 || save.FragmentCount > 0);
        }
    }
}
