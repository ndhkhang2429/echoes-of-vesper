using EchoGame.Core.Save;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// A hat, a scarf... (task 4.4d): one small sprite worn on the head or the neck. It is drawn in "head space": the
    /// same pixels as the head of Wren's upright idle frame, counted from that head's bottom-left corner (the Socket).
    /// The Socket follows the head in every frame (AccessoryAnchorsSO), so one sprite fits all 17 frames.
    /// Adding an accessory needs only this: a PNG (pivot Bottom Left, 16 PPU, Point) and this asset with its Offset,
    /// then EchoGame → Wardrobe → Build Accessories puts it in the catalog.
    /// </summary>
    [CreateAssetMenu(fileName = "Accessory_", menuName = "EchoGame/Wardrobe/Accessory")]
    public class AccessorySO : CosmeticItemSO
    {
        [Tooltip("Head or Neck. One item is worn per slot.")]
        [SerializeField] private CosmeticSlot _slot = CosmeticSlot.Head;
        [Tooltip("Pivot Bottom Left, 16 PPU, Filter Point, Compression None.")]
        [SerializeField] private Sprite _sprite;
        [Tooltip("Head-space pixel of the sprite's bottom-left corner. (0, 0) = bottom-left of Wren's head; x grows toward the face, y up.")]
        [SerializeField] private Vector2Int _offset;
        [Tooltip("Sorting order added to the character's. 1 = in front of the character, -1 = behind.")]
        [SerializeField] private int _sortingOffset = 1;

        public override CosmeticSlot Slot => _slot;
        public Sprite Sprite => _sprite;
        public Vector2Int Offset => _offset;
        public int SortingOffset => _sortingOffset;

        private void OnValidate()
        {
            if (_slot == CosmeticSlot.Colours)
            {
                _slot = CosmeticSlot.Head;
            }
        }

#if UNITY_EDITOR
        public void EditorSetAccessory(CosmeticSlot slot, Sprite sprite, Vector2Int offset, int sortingOffset)
        {
            _slot = slot == CosmeticSlot.Colours ? CosmeticSlot.Head : slot;
            _sprite = sprite;
            _offset = offset;
            _sortingOffset = sortingOffset;
        }
#endif
    }
}
