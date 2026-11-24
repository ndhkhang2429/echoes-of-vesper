using EchoGame.Core.Save;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// One thing the WARDROBE sells (task 4.4c): a colour set now, accessories in 4.4d. Holds what every item has:
    /// a save id, the name the player sees, the character it fits, and the price in tokens. The save only keeps
    /// the id (SaveData.Wardrobe), so renaming the asset file never breaks a save.
    /// </summary>
    public abstract class CosmeticItemSO : ScriptableObject
    {
        [Tooltip("Save id. Never change it after release, e.g. \"wren_colours_ember\".")]
        [SerializeField] private string _id = "";
        [Tooltip("Shown in the wardrobe list, in capitals, e.g. \"EMBER\".")]
        [SerializeField] private string _displayName = "";
        [Tooltip("Who can wear it (same id as CharacterOutfit and WardrobeCatalogSO), e.g. \"wren\".")]
        [SerializeField] private string _characterId = "wren";
        [Tooltip("Tokens it costs. 0 = free, owned from the start.")]
        [SerializeField, Min(0)] private int _price;
        [Tooltip("Small colour shown next to the name in the list.")]
        [SerializeField] private Color32 _swatch = new Color32(255, 255, 255, 255);

        public string Id => _id;
        public string DisplayName => _displayName;
        public string CharacterId => _characterId;
        public int Price => _price;
        public Color32 Swatch => _swatch;

        /// <summary>Where it is worn. One item per slot.</summary>
        public abstract CosmeticSlot Slot { get; }

        public bool IsFree => _price <= 0;

        /// <summary>Free items count as owned without being bought.</summary>
        public bool IsOwned(SaveData save)
        {
            return IsFree || (save != null && save.Wardrobe.Owns(_id));
        }

#if UNITY_EDITOR
        /// <summary>Editor only: used by the builder that creates the default items.</summary>
        public void EditorSetup(string id, string displayName, string characterId, int price, Color32 swatch)
        {
            _id = id;
            _displayName = displayName;
            _characterId = characterId;
            _price = price;
            _swatch = swatch;
        }
#endif
    }
}
