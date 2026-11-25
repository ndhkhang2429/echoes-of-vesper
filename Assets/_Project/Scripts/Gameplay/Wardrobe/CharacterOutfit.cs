using EchoGame.Core.Save;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// Dresses a character in what the save says it wears (tasks 4.4c, 4.4d). On Wren and on the Echo prefab, so
    /// every echo wears the same as Wren. Chosen once, in Awake: Wren when the level loads, echoes when the pool
    /// creates them at level start. The wardrobe can only change in the main menu, so nothing changes mid-level.
    /// Colours: swaps the Animator's controller for the colour set's override controller (same states, same clip
    /// lengths). Accessories: a hat and a neck item under Visual/Accessories/Socket. In LateUpdate (after the Animator
    /// has picked this frame's sprite) the Socket moves to the head of the new frame, only when the frame changed;
    /// the Accessories child mirrors (scale x -1) when the sprite is flipped, which mirrors around the pivot exactly
    /// like flipX. Colour, alpha and on/off are copied from the character's sprite, so the echo tint, the exit gate
    /// fade and the ending fade reach the accessories too.
    /// Visual only: never touches the motor or the tick, so it cannot cause desync; nothing is allocated per frame.
    /// </summary>
    [DefaultExecutionOrder(200)] // After CharacterAnimator (flipX) and anything that fades the sprite.
    public class CharacterOutfit : MonoBehaviour
    {
        [SerializeField] private WardrobeCatalogSO _catalog;
        [Tooltip("The Animator on the Visual child.")]
        [SerializeField] private Animator _animator;

        [Header("Accessories (4.4d, made by Build Accessories)")]
        [Tooltip("The character's SpriteRenderer (Visual).")]
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Visual/Accessories: mirrored when the sprite is flipped.")]
        [SerializeField] private Transform _flipRoot;
        [Tooltip("Visual/Accessories/Socket: moved to the head every frame change.")]
        [SerializeField] private Transform _socket;
        [SerializeField] private SpriteRenderer _headRenderer;
        [SerializeField] private SpriteRenderer _neckRenderer;

        [Header("Editor test")]
        [Tooltip("Editor only. When set, worn instead of the saved colours, to try a set without the wardrobe.")]
        [SerializeField] private ColourSetSO _testColours;
        [Tooltip("Editor only. When set, worn on the head instead of the saved one.")]
        [SerializeField] private AccessorySO _testHead;
        [Tooltip("Editor only. When set, worn on the neck instead of the saved one.")]
        [SerializeField] private AccessorySO _testNeck;

        private RuntimeAnimatorController _baseController;
        private AccessoryAnchorsSO _anchors;
        private bool _hasAccessoryRig;
        private Sprite _lastSprite;
        private bool _poseFound;
        private bool _lastShown;
        private bool _lastFlip;
        private Color _lastColor;

        /// <summary>The colour set worn now (null before Awake or without a catalog).</summary>
        public ColourSetSO Colours { get; private set; }

        /// <summary>The hat worn now, or null.</summary>
        public AccessorySO Head { get; private set; }

        /// <summary>The neck item worn now, or null.</summary>
        public AccessorySO Neck { get; private set; }

        private bool WearsAccessory => Head != null || Neck != null;

        private void Awake()
        {
            if (_animator == null || _catalog == null)
            {
                Debug.LogError($"{nameof(CharacterOutfit)} on {name} needs the Wardrobe Catalog and the Animator.", this);
                enabled = false;
                return;
            }

            _baseController = _animator.runtimeAnimatorController;
            _anchors = _catalog.Anchors;
            _hasAccessoryRig = _renderer != null && _flipRoot != null && _socket != null && _headRenderer != null
                && _neckRenderer != null && _anchors != null;

            ServiceLocator.TryGet(out ISaveService save);
            SaveData data = save != null ? save.Data : null;
            ColourSetSO colours = _catalog.ResolveColours(data);
            AccessorySO head = _catalog.ResolveAccessory(data, CosmeticSlot.Head);
            AccessorySO neck = _catalog.ResolveAccessory(data, CosmeticSlot.Neck);
#if UNITY_EDITOR
            if (_testColours != null)
            {
                colours = _testColours;
            }

            if (_testHead != null)
            {
                head = _testHead;
            }

            if (_testNeck != null)
            {
                neck = _testNeck;
            }
#endif
            Wear(colours);
            WearAccessories(head, neck);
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

        /// <summary>Wears a hat and a neck item (null = none). Without the accessory rig only remembers them.</summary>
        public void WearAccessories(AccessorySO head, AccessorySO neck)
        {
            Head = head;
            Neck = neck;
            if (!_hasAccessoryRig)
            {
                if (WearsAccessory)
                {
                    Debug.LogWarning($"{nameof(CharacterOutfit)} on {name}: accessories need the rig and the catalog's anchors. Run EchoGame → Wardrobe → Build Accessories.", this);
                }

                return;
            }

            Setup(_headRenderer, head);
            Setup(_neckRenderer, neck);
            _flipRoot.gameObject.SetActive(WearsAccessory);
            _lastSprite = null; // Place the Socket on the next LateUpdate.
            _lastShown = false;
            _lastColor = new Color(-1f, -1f, -1f, -1f);
            Sync();
        }

        private void LateUpdate()
        {
            if (_hasAccessoryRig && WearsAccessory)
            {
                Sync();
            }
        }

        // Cheap when nothing changed: four comparisons.
        private void Sync()
        {
            Sprite sprite = _renderer.sprite;
            if (sprite != _lastSprite)
            {
                _lastSprite = sprite;
                _poseFound = _anchors.TryGetPose(sprite, out Vector3 position, out Quaternion rotation);
                if (_poseFound)
                {
                    _socket.SetLocalPositionAndRotation(position, rotation);
                }
            }

            bool shown = _poseFound && _renderer.enabled;
            if (shown != _lastShown)
            {
                _lastShown = shown;
                _headRenderer.enabled = shown && Head != null;
                _neckRenderer.enabled = shown && Neck != null;
            }

            bool flip = _renderer.flipX;
            if (flip != _lastFlip)
            {
                _lastFlip = flip;
                _flipRoot.localScale = new Vector3(flip ? -1f : 1f, 1f, 1f);
            }

            Color color = _renderer.color;
            if (color != _lastColor)
            {
                _lastColor = color;
                _headRenderer.color = color;
                _neckRenderer.color = color;
            }
        }

        private void Setup(SpriteRenderer target, AccessorySO item)
        {
            target.gameObject.SetActive(item != null);
            if (item == null)
            {
                return;
            }

            float pixelsPerUnit = _anchors.PixelsPerUnit;
            target.sprite = item.Sprite;
            target.transform.SetLocalPositionAndRotation(
                new Vector3(item.Offset.x / pixelsPerUnit, item.Offset.y / pixelsPerUnit, 0f), Quaternion.identity);
            target.transform.localScale = Vector3.one;
            target.flipX = false;
            // Same look as the character: material (lit sprite, or the echo shader with its dissolve) and sorting.
            target.sharedMaterial = _renderer.sharedMaterial;
            target.sortingLayerID = _renderer.sortingLayerID;
            target.sortingOrder = _renderer.sortingOrder + item.SortingOffset;
        }

        /// <summary>
        /// Copies the accessories as they look now onto a ghost rig with the same shape (Accessories/Socket/Head, Neck),
        /// for the echo's dissolve. Returns false (and hides the ghost rig) when nothing is shown.
        /// </summary>
        public bool CopyAccessoriesTo(Transform flipRoot, Transform socket, SpriteRenderer head, SpriteRenderer neck)
        {
            bool shown = _hasAccessoryRig && WearsAccessory && _lastShown;
            flipRoot.gameObject.SetActive(shown);
            if (!shown)
            {
                return false;
            }

            flipRoot.localScale = _flipRoot.localScale;
            socket.SetLocalPositionAndRotation(_socket.localPosition, _socket.localRotation);
            CopyRenderer(_headRenderer, head);
            CopyRenderer(_neckRenderer, neck);
            return true;
        }

        private static void CopyRenderer(SpriteRenderer from, SpriteRenderer to)
        {
            bool shown = from.gameObject.activeSelf && from.enabled;
            to.gameObject.SetActive(shown);
            if (!shown)
            {
                return;
            }

            Transform source = from.transform;
            to.transform.SetLocalPositionAndRotation(source.localPosition, source.localRotation);
            to.sprite = from.sprite;
            to.color = from.color;
            to.sharedMaterial = from.sharedMaterial;
            to.sortingLayerID = from.sortingLayerID;
            to.sortingOrder = from.sortingOrder;
        }
    }
}
