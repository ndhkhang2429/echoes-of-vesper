using System;
using System.Collections.Generic;

namespace EchoGame.Core.Save
{
    /// <summary>
    /// Where a cosmetic item is worn (task 4.4c). One item per slot per character. Stored as an int in the
    /// save, so never reorder: only add new values at the end.
    /// </summary>
    public enum CosmeticSlot
    {
        Colours = 0,
        Head = 1,
        Neck = 2,
    }

    /// <summary>One worn item: which character, which slot, which item id.</summary>
    [Serializable]
    public class EquippedItem
    {
        public string CharacterId;
        public CosmeticSlot Slot;
        public string ItemId;

        public EquippedItem()
        {
        }

        public EquippedItem(string characterId, CosmeticSlot slot, string itemId)
        {
            CharacterId = characterId;
            Slot = slot;
            ItemId = itemId;
        }
    }

    /// <summary>
    /// The wardrobe part of the save (task 4.4c): tokens spent, items bought, items worn.
    /// The token balance is never stored. It is the best stars of every level added up, minus what was spent
    /// (SaveData.Tokens), so a star only ever pays once: replaying a level with the same stars changes nothing,
    /// and spending tokens never takes stars away from a level.
    /// Plain data with string ids, like the rest of SaveData: Core knows nothing about the item assets.
    /// </summary>
    [Serializable]
    public class WardrobeData
    {
        public int SpentTokens;
        public List<string> OwnedItemIds = new List<string>();
        public List<EquippedItem> Equipped = new List<EquippedItem>();

        public bool Owns(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && OwnedItemIds.Contains(itemId);
        }

        /// <summary>The item worn in <paramref name="slot"/> by the character, or an empty string.</summary>
        public string GetEquipped(string characterId, CosmeticSlot slot)
        {
            int index = IndexOfEquipped(characterId, slot);
            return index >= 0 ? Equipped[index].ItemId : string.Empty;
        }

        /// <summary>Wears the item (empty id = take the slot off). Returns true when something changed.</summary>
        public bool Equip(string characterId, CosmeticSlot slot, string itemId)
        {
            if (string.IsNullOrEmpty(characterId))
            {
                return false;
            }

            itemId = itemId ?? string.Empty;
            int index = IndexOfEquipped(characterId, slot);
            if (index < 0)
            {
                if (itemId.Length == 0)
                {
                    return false;
                }

                Equipped.Add(new EquippedItem(characterId, slot, itemId));
                return true;
            }

            if (Equipped[index].ItemId == itemId)
            {
                return false;
            }

            if (itemId.Length == 0)
            {
                Equipped.RemoveAt(index);
            }
            else
            {
                Equipped[index].ItemId = itemId;
            }

            return true;
        }

        /// <summary>Fills in what an older or hand-edited file left out.</summary>
        internal void Normalize()
        {
            SpentTokens = Math.Max(0, SpentTokens);
            if (OwnedItemIds == null)
            {
                OwnedItemIds = new List<string>();
            }

            for (int i = OwnedItemIds.Count - 1; i >= 0; i--)
            {
                string id = OwnedItemIds[i];
                if (string.IsNullOrEmpty(id) || OwnedItemIds.IndexOf(id) < i)
                {
                    OwnedItemIds.RemoveAt(i);
                }
            }

            if (Equipped == null)
            {
                Equipped = new List<EquippedItem>();
            }

            // Broken entries go; a slot listed twice keeps the first one.
            for (int i = Equipped.Count - 1; i >= 0; i--)
            {
                EquippedItem item = Equipped[i];
                if (item == null || string.IsNullOrEmpty(item.CharacterId) || string.IsNullOrEmpty(item.ItemId)
                    || IndexOfEquipped(item.CharacterId, item.Slot) < i)
                {
                    Equipped.RemoveAt(i);
                }
            }
        }

        private int IndexOfEquipped(string characterId, CosmeticSlot slot)
        {
            for (int i = 0; i < Equipped.Count; i++)
            {
                EquippedItem item = Equipped[i];
                if (item != null && item.Slot == slot && item.CharacterId == characterId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
