using EchoGame.Core.Save;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// Dresses a character in what the save says it wears (task 4.4c). On Wren and on the Echo prefab, so every
    /// echo wears the same as Wren. Runs once, in Awake: Wren when the level loads, echoes when the pool creates
    /// them at level start. The wardrobe can only change in the main menu, so nothing needs to change mid-level.
    /// Visual only: swaps the Animator's controller for the colour set's override controller (same states, same
    /// clip lengths), never touches the motor or the tick, so it cannot cause desync, and nothing runs per frame.
    /// </summary>
    public class CharacterOutfit : MonoBehaviour
    {
        [SerializeField] private WardrobeCatalogSO _catalog;
        [Tooltip("The Animator on the Visual child.")]
        [SerializeField] private Animator _animator;

        [Header("Editor test")]
        [Tooltip("Editor only. When set, worn instead of the saved colours, to try a set without the wardrobe.")]
        [SerializeField] private ColourSetSO _testColours;

        private RuntimeAnimatorController _baseController;

        /// <summary>The colour set worn now (null before Awake or without a catalog).</summary>
        public ColourSetSO Colours { get; private set; }

        private void Awake()
        {
            if (_animator == null || _catalog == null)
            {
                Debug.LogError($"{nameof(CharacterOutfit)} on {name} needs the Wardrobe Catalog and the Animator.", this);
                enabled = false;
                return;
            }

            _baseController = _animator.runtimeAnimatorController;
            ServiceLocator.TryGet(out ISaveService save);
            ColourSetSO colours = _catalog.ResolveColours(save != null ? save.Data : null);
#if UNITY_EDITOR
            if (_testColours != null)
            {
                colours = _testColours;
            }
#endif
            Wear(colours);
        }

        /// <summary>Wears <paramref name="colours"/> (null = the original look). Changes the controller only if needed.</summary>
        public void Wear(ColourSetSO colours)
        {
            Colours = colours;
            RuntimeAnimatorController target = colours != null && colours.Controller != null ? colours.Controller : _baseController;
            if (target != null && _animator.runtimeAnimatorController != target)
            {
                _animator.runtimeAnimatorController = target;
            }
        }
    }
}
