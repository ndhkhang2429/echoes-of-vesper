using EchoGame.Core.Save;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// Everything one character can wear (tasks 4.4c, 4.4d), in the order the WARDROBE lists it. One asset per character
    /// (Data/Wardrobe/WardrobeCatalog_Wren), so a playable character added in a later chapter gets its own catalog
    /// and its own worn items, while tokens stay shared by the whole game.
    /// Lookups walk a short array (fewer than 30 items) and never allocate.
    /// </summary>
    [CreateAssetMenu(fileName = "WardrobeCatalog_", menuName = "EchoGame/Wardrobe/Wardrobe Catalog")]
    public class WardrobeCatalogSO : ScriptableObject
    {
        [Tooltip("Same id as the items and as CharacterOutfit, e.g. \"wren\".")]
        [SerializeField] private string _characterId = "wren";
        [Tooltip("Worn when nothing else is: the character's own colours (free).")]
        [SerializeField] private ColourSetSO _defaultColours;
        [Tooltip("Every item, in list order. Items of other characters are ignored.")]
        [SerializeField] private CosmeticItemSO[] _items = new CosmeticItemSO[0];
        [Tooltip("Where the head is in every frame, for accessories (task 4.4d). Made by Build Accessories.")]
        [SerializeField] private AccessoryAnchorsSO _anchors;

        public string CharacterId => _characterId;
        public AccessoryAnchorsSO Anchors => _anchors;
        public ColourSetSO DefaultColours => _defaultColours;
        public int Count => _items.Length;

        public CosmeticItemSO Get(int index)
        {
            return _items[index];
        }

        /// <summary>The item with this save id, or null.</summary>
        public CosmeticItemSO Find(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return null;
            }

            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] != null && _items[i].Id == itemId)
                {
                    return _items[i];
                }
            }

            return null;
        }

        /// <summary>How many items of this character go in the slot (the wardrobe hides empty slots).</summary>
        public int CountIn(CosmeticSlot slot)
        {
            int count = 0;
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i] != null && _items[i].Slot == slot && _items[i].CharacterId == _characterId)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// The colour set the character wears: the equipped one if it is in this catalog and owned, else the default.
        /// A save from a newer build, or an item removed later, falls back to the default instead of failing.
        /// </summary>
        public ColourSetSO ResolveColours(SaveData save)
        {
            if (save != null)
            {
                var worn = Find(save.Wardrobe.GetEquipped(_characterId, CosmeticSlot.Colours)) as ColourSetSO;
                if (worn != null && worn.IsOwned(save))
                {
                    return worn;
                }
            }

            return _defaultColours;
        }

        /// <summary>
        /// The accessory worn in <paramref name="slot"/> (Head or Neck), or null: nothing worn, not owned, not in this
        /// catalog, or not an accessory.
        /// </summary>
        public AccessorySO ResolveAccessory(SaveData save, CosmeticSlot slot)
        {
            if (save == null || slot == CosmeticSlot.Colours)
            {
                return null;
            }

            var worn = Find(save.Wardrobe.GetEquipped(_characterId, slot)) as AccessorySO;
            return worn != null && worn.Slot == slot && worn.CharacterId == _characterId && worn.IsOwned(save) ? worn : null;
        }

#if UNITY_EDITOR
        public void EditorSetup(string characterId, ColourSetSO defaultColours, CosmeticItemSO[] items)
        {
            _characterId = characterId;
            _defaultColours = defaultColours;
            _items = items;
        }

        public void EditorSetAnchors(AccessoryAnchorsSO anchors)
        {
            _anchors = anchors;
        }
#endif
    }
}
