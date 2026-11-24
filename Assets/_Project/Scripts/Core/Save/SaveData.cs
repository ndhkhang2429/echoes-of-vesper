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
        /// <remarks>2 (task 2.13): adds LevelRecords and Settings. 3 (task 4.4b): records keep BestTime and BestStars.
        /// 4 (task 4.4c): adds Wardrobe (tokens spent, items bought and worn).</remarks>
        public const int CurrentVersion = 4;

        /// <summary>Most stars one level can give (StarRating.MaxStars in Gameplay).</summary>
        public const int MaxStarsPerLevel = 3;

        public int Version = CurrentVersion;
        public List<string> CollectedFragmentIds = new List<string>();
        /// <summary>One entry per completed level, with the fewest echoes used.</summary>
        public List<LevelRecord> LevelRecords = new List<LevelRecord>();
        public SettingsData Settings = new SettingsData();
        /// <summary>Tokens spent, items bought and worn (task 4.4c).</summary>
        public WardrobeData Wardrobe = new WardrobeData();

        public int FragmentCount => CollectedFragmentIds.Count;
        public int CompletedLevelCount => LevelRecords.Count;

        /// <summary>Best stars of every completed level added up.</summary>
        public int TotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < LevelRecords.Count; i++)
                {
                    total += LevelRecords[i].BestStars;
                }

                return total;
            }
        }

        /// <summary>
        /// Tokens to spend in the wardrobe (task 4.4c): every best star earned, minus what was spent. A star pays
        /// once, the first time it is earned, because best stars only ever go up; spending never lowers them.
        /// </summary>
        public int Tokens => Math.Max(0, TotalStars - Wardrobe.SpentTokens);

        /// <summary>
        /// Buys an item. Returns false (and changes nothing) when the id is empty, the item is already owned, or
        /// there are not enough tokens. A price of 0 or less is a free item: it is just marked as owned.
        /// </summary>
        public bool TryBuy(string itemId, int price)
        {
            if (string.IsNullOrEmpty(itemId) || Wardrobe.Owns(itemId))
            {
                return false;
            }

            price = Math.Max(0, price);
            if (price > Tokens)
            {
                return false;
            }

            Wardrobe.SpentTokens += price;
            Wardrobe.OwnedItemIds.Add(itemId);
            return true;
        }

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

        /// <summary>The level's record, or null if it was never completed. Read only: change it through RecordCompletion.</summary>
        public LevelRecord GetRecord(string levelId)
        {
            int index = IndexOfRecord(levelId);
            return index >= 0 ? LevelRecords[index] : null;
        }

        /// <summary>Most stars earned on the level, 0 if never completed.</summary>
        public int GetBestStars(string levelId)
        {
            LevelRecord record = GetRecord(levelId);
            return record != null ? record.BestStars : 0;
        }

        /// <summary>
        /// Remembers a completion (task 4.4b): keeps the fewest echoes, the fastest time and the most stars,
        /// each on its own, so a record only ever gets better. Returns true when anything changed (the first
        /// completion, or any new best), so the caller knows to write the file.
        /// </summary>
        public bool RecordCompletion(string levelId, int echoCount, float seconds, int stars)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return false;
            }

            echoCount = Math.Max(0, echoCount);
            seconds = Math.Max(0f, seconds);
            stars = Math.Max(0, Math.Min(MaxStarsPerLevel, stars));
            int index = IndexOfRecord(levelId);
            if (index < 0)
            {
                LevelRecords.Add(new LevelRecord(levelId, echoCount, seconds, stars));
                return true;
            }

            LevelRecord record = LevelRecords[index];
            bool isChanged = false;
            if (echoCount < record.BestEchoes)
            {
                record.BestEchoes = echoCount;
                isChanged = true;
            }

            if (seconds > 0f && (!record.HasTime || seconds < record.BestTime))
            {
                record.BestTime = seconds;
                isChanged = true;
            }

            if (stars > record.BestStars)
            {
                record.BestStars = stars;
                isChanged = true;
            }

            return isChanged;
        }

        /// <summary>
        /// Remembers that the level was completed with <paramref name="echoCount"/> echoes (no time, no stars).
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

            // Version 3 and older had no wardrobe.
            if (Wardrobe == null)
            {
                Wardrobe = new WardrobeData();
            }

            Wardrobe.Normalize();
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
                record.BestTime = Math.Max(0f, record.BestTime);
                record.BestStars = Math.Max(0, Math.Min(MaxStarsPerLevel, record.BestStars));
                int first = IndexOfRecord(record.LevelId);
                if (first < i)
                {
                    LevelRecord kept = LevelRecords[first];
                    kept.BestEchoes = Math.Min(kept.BestEchoes, record.BestEchoes);
                    if (record.HasTime && (!kept.HasTime || record.BestTime < kept.BestTime))
                    {
                        kept.BestTime = record.BestTime;
                    }

                    kept.BestStars = Math.Max(kept.BestStars, record.BestStars);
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
