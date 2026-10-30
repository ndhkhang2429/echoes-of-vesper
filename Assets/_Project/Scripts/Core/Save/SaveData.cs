using System;
using System.Collections.Generic;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// Everything the game remembers between sessions, written as JSON by JsonSaveService.
    /// Uses string ids from the ScriptableObjects (never asset names), so renaming a file
    /// does not break a save. Which levels are open is not stored: it follows from the completed
    /// levels and the order of the level catalog (see LevelProgress), so adding a level later
    /// cannot leave a save with a gap.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Format of this class. Raise it when a field changes meaning, and convert old saves on load.</summary>
        /// <remarks>2 (task 2.13): adds LevelRecords and Settings.</remarks>
        public const int CurrentVersion = 2;

        public int Version = CurrentVersion;
        public List<string> CollectedFragmentIds = new List<string>();
        /// <summary>One entry per completed level, with the fewest echoes used.</summary>
        public List<LevelRecord> LevelRecords = new List<LevelRecord>();
        public SettingsData Settings = new SettingsData();

        public int FragmentCount => CollectedFragmentIds.Count;
        public int CompletedLevelCount => LevelRecords.Count;

        public bool HasFragment(string fragmentId)
        {
            return !string.IsNullOrEmpty(fragmentId) && CollectedFragmentIds.Contains(fragmentId);
        }

        /// <summary>Remembers a collected fragment. Returns false if it was already collected.</summary>
        public bool AddFragment(string fragmentId)
        {
            if (string.IsNullOrEmpty(fragmentId) || CollectedFragmentIds.Contains(fragmentId))
            {
                return false;
            }

            CollectedFragmentIds.Add(fragmentId);
            return true;
        }

        public bool IsLevelCompleted(string levelId)
        {
            return IndexOfRecord(levelId) >= 0;
        }

        /// <summary>Fewest echoes Wren has finished the level with, or false if it was never completed.</summary>
        public bool TryGetBestEchoes(string levelId, out int bestEchoes)
        {
            int index = IndexOfRecord(levelId);
            bestEchoes = index >= 0 ? LevelRecords[index].BestEchoes : 0;
            return index >= 0;
        }

        /// <summary>
        /// Remembers that the level was completed with <paramref name="echoCount"/> echoes.
        /// Returns true the first time, or when this beats the record (fewer echoes).
        /// </summary>
        public bool RecordLevelCompleted(string levelId, int echoCount)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return false;
            }

            echoCount = Math.Max(0, echoCount);
            int index = IndexOfRecord(levelId);
            if (index < 0)
            {
                LevelRecords.Add(new LevelRecord(levelId, echoCount));
                return true;
            }

            if (echoCount >= LevelRecords[index].BestEchoes)
            {
                return false;
            }

            LevelRecords[index].BestEchoes = echoCount;
            return true;
        }

        /// <summary>Fills in anything an older or hand-edited file left out, and upgrades older versions.</summary>
        internal void Normalize()
        {
            if (CollectedFragmentIds == null)
            {
                CollectedFragmentIds = new List<string>();
            }

            // Drop empty and repeated ids a hand-edited file may contain.
            for (int i = CollectedFragmentIds.Count - 1; i >= 0; i--)
            {
                string id = CollectedFragmentIds[i];
                if (string.IsNullOrEmpty(id) || CollectedFragmentIds.IndexOf(id) < i)
                {
                    CollectedFragmentIds.RemoveAt(i);
                }
            }

            if (LevelRecords == null)
            {
                LevelRecords = new List<LevelRecord>();
            }

            NormalizeRecords();

            // Version 1 had no settings: start from the defaults instead of whatever the reader filled in.
            if (Settings == null || Version < 2)
            {
                Settings = new SettingsData();
            }

            Settings.Normalize();
        }

        // Drops broken records; a level listed twice keeps its best result.
        private void NormalizeRecords()
        {
            for (int i = LevelRecords.Count - 1; i >= 0; i--)
            {
                LevelRecord record = LevelRecords[i];
                if (record == null || string.IsNullOrEmpty(record.LevelId))
                {
                    LevelRecords.RemoveAt(i);
                    continue;
                }

                record.BestEchoes = Math.Max(0, record.BestEchoes);
                int first = IndexOfRecord(record.LevelId);
                if (first < i)
                {
                    LevelRecords[first].BestEchoes = Math.Min(LevelRecords[first].BestEchoes, record.BestEchoes);
                    LevelRecords.RemoveAt(i);
                }
            }
        }

        private int IndexOfRecord(string levelId)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return -1;
            }

            for (int i = 0; i < LevelRecords.Count; i++)
            {
                if (LevelRecords[i] != null && LevelRecords[i].LevelId == levelId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
