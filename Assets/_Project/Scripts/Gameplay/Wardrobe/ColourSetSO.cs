using System;
using EchoGame.Core.Save;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// A colour set for a character (task 4.4c): which sprite colours change into which. The editor tool
    /// (EchoGame → Wardrobe → Build Colour Sets) paints every animation frame with these swaps once, and stores the
    /// result here as an Animator Override Controller. At runtime CharacterOutfit only swaps the controller, so
    /// a colour set costs nothing per frame. A set with no controller is the character's own look.
    /// </summary>
    [CreateAssetMenu(fileName = "Colours_", menuName = "EchoGame/Wardrobe/Colour Set")]
    public class ColourSetSO : CosmeticItemSO
    {
        /// <summary>One colour of the original sprites and the colour it becomes. Exact match, alpha kept.</summary>
        [Serializable]
        public struct ColourSwap
        {
            public Color32 From;
            public Color32 To;

            public ColourSwap(Color32 from, Color32 to)
            {
                From = from;
                To = to;
            }
        }

        [Tooltip("Colours of the original frames and what they become. Empty = the character's own colours.")]
        [SerializeField] private ColourSwap[] _swaps = new ColourSwap[0];

        [Header("Made by the builder")]
        [Tooltip("The character's controller with every clip replaced by its recoloured copy. Empty = original.")]
        [SerializeField] private AnimatorOverrideController _controller;
        [Tooltip("The recoloured run frames, in order, for the wardrobe preview.")]
        [SerializeField] private Sprite[] _previewFrames = new Sprite[0];

        public override CosmeticSlot Slot => CosmeticSlot.Colours;

        public ColourSwap[] Swaps => _swaps;
        public AnimatorOverrideController Controller => _controller;
        public Sprite[] PreviewFrames => _previewFrames;

#if UNITY_EDITOR
        public void EditorSetSwaps(ColourSwap[] swaps)
        {
            _swaps = swaps;
        }

        public void EditorSetBuilt(AnimatorOverrideController controller, Sprite[] previewFrames)
        {
            _controller = controller;
            _previewFrames = previewFrames;
        }
#endif
    }
}
