using System;
using System.Collections.Generic;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// Everything the game remembers between sessions, written as JSON by JsonSaveService.
    /// Uses string ids from the ScriptableObjects (never asset names), so renaming a file
    /// does not break a save. Task 2.13 adds unlocked levels, level records and settings.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Format of this class. Raise it when a field changes meaning, and convert old saves on load.</summary>
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public List<string> CollectedFragmentIds = new List<string>();

        public int FragmentCount => CollectedFragmentIds.Count;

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

        /// <summary>Fills in anything an older or hand-edited file left out.</summary>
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
        }
    }
}
