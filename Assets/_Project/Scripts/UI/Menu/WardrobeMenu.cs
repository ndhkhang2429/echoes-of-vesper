using System;
using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Wardrobe;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The WARDROBE screen of the main menu (task 4.4c). Lists what Wren can wear, one group at a time (COLOURS now;
    /// HEAD and NECK appear by themselves once the catalog has such items, task 4.4d). The selected item is tried
    /// on at once in the preview (Wren running in place), bought or not. Enter on an item buys it when there are
    /// tokens enough (and wears it), or wears an item already owned. Tokens = stars earned minus tokens spent
    /// (SaveData.Tokens), so buying never takes stars away. Every change is saved at once.
    /// Rows are filled when the screen opens or after a purchase, never per frame; the preview only swaps a sprite
    /// when its frame changes.
    /// </summary>
    public class WardrobeMenu : MonoBehaviour
    {
        private static readonly CosmeticSlot[] SlotOrder = { CosmeticSlot.Colours, CosmeticSlot.Head, CosmeticSlot.Neck };

        [Header("References")]
        [SerializeField] private MenuScreen _screen;
        [SerializeField] private WardrobeCatalogSO _catalog;

        [Header("List")]
        [Tooltip("Shows the group (COLOURS...). Enter moves to the next group. Hidden when there is only one group.")]
        [SerializeField] private MenuRow _groupRow;
        [Tooltip("One row per item, top to bottom. Rows past the group's size are hidden.")]
        [SerializeField] private MenuRow[] _rows = new MenuRow[0];
        [Tooltip("Text at the right end of each row (WORN / OWNED / price), same order as Rows.")]
        [SerializeField] private TMP_Text[] _rowStatus = new TMP_Text[0];
        [Tooltip("Optional. Small colour square left of each name, same order as Rows.")]
        [SerializeField] private Image[] _rowSwatches = new Image[0];
        [SerializeField] private MenuRow _backRow;
        [SerializeField] private TMP_Text _tokenText;

        [Header("Preview")]
        [SerializeField] private Image _preview;
        [SerializeField, Min(1f)] private float _previewFramesPerSecond = 10f;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _priceText;
        [SerializeField] private TMP_Text _hintText;

        [Header("Look")]
        [SerializeField] private Color _wornColor = new Color32(120, 220, 255, 255);
        [SerializeField] private Color _ownedColor = new Color32(150, 150, 180, 255);
        [SerializeField] private Color _priceColor = new Color32(255, 216, 0, 255);
        [SerializeField] private Color _tooExpensiveColor = new Color32(90, 90, 120, 255);

        [Header("Feel")]
        [Tooltip("Optional. Played after a purchase.")]
        [SerializeField] private AudioCueSO _buyCue;
        [Tooltip("Optional. Played when Enter is pressed on an item that costs too much.")]
        [SerializeField] private AudioCueSO _lockedCue;

        private readonly List<CosmeticSlot> _slots = new List<CosmeticSlot>(3);
        private readonly List<CosmeticItemSO> _shown = new List<CosmeticItemSO>(16);
        private ISaveService _save;
        private IAudioService _audio;
        private int _slotIndex;
        private Sprite[] _previewFrames;
        private float _previewTime;
        private int _previewFrame = -1;

        /// <summary>Raised after the screen closes (Back or Esc).</summary>
        public event Action Closed;

        public bool IsOpen => _screen != null && _screen.IsShown;

        private SaveData Save => _save != null ? _save.Data : null;
        private int Tokens => Save != null ? Save.Tokens : 0;

        private void Awake()
        {
            if (_screen == null || _catalog == null || _groupRow == null || _backRow == null || _preview == null
                || _rows.Length == 0 || _rows.Length != _rowStatus.Length)
            {
                Debug.LogError($"{nameof(WardrobeMenu)} needs its Screen, the Wardrobe Catalog, the Group and Back rows, the Preview, and one status text per row.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < _rows.Length; i++)
            {
                int index = i; // Each listener keeps its own row number (made once, here).
                _rows[i].Selected += _ => ShowDetails(index);
                if (_rows[i].Selectable is Button button)
                {
                    button.onClick.AddListener(() => Choose(index));
                }
            }

            if (_groupRow.Selectable is Button group)
            {
                group.onClick.AddListener(NextGroup);
            }

            _groupRow.Selected += _ => ShowWornPreview();
            if (_backRow.Selectable is Button back)
            {
                back.onClick.AddListener(Close);
            }

            _backRow.Selected += _ => ShowWornPreview();
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off; then nothing can be bought.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
        }

        private void Update()
        {
            if (!_screen.IsShown)
            {
                return;
            }

            _screen.KeepSelection();
            if (_previewFrames == null || _previewFrames.Length == 0)
            {
                return;
            }

            _previewTime += Time.unscaledDeltaTime;
            int frame = WardrobeMath.PreviewFrame(_previewTime, _previewFramesPerSecond, _previewFrames.Length);
            if (frame != _previewFrame)
            {
                _previewFrame = frame;
                _preview.sprite = _previewFrames[frame];
            }
        }

        /// <summary>Shows the screen on the first group, with the item Wren wears selected.</summary>
        public void Open()
        {
            if (!enabled)
            {
                return;
            }

            _slots.Clear();
            for (int i = 0; i < SlotOrder.Length; i++)
            {
                if (_catalog.CountIn(SlotOrder[i]) > 0)
                {
                    _slots.Add(SlotOrder[i]);
                }
            }

            _slotIndex = 0;
            Fill();
            _screen.Show(WornRow());
        }

        /// <summary>Hides the screen and raises Closed. Does nothing if it is not open.</summary>
        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            _screen.Hide();
            Closed?.Invoke();
        }

        private CosmeticSlot CurrentSlot => _slots.Count > 0 ? _slots[_slotIndex] : CosmeticSlot.Colours;

        private void Fill()
        {
            _shown.Clear();
            CosmeticSlot slot = CurrentSlot;
            for (int i = 0; i < _catalog.Count; i++)
            {
                CosmeticItemSO item = _catalog.Get(i);
                if (item != null && item.Slot == slot && item.CharacterId == _catalog.CharacterId && _shown.Count < _rows.Length)
                {
                    _shown.Add(item);
                }
            }

            if (_catalog.CountIn(slot) > _rows.Length)
            {
                Debug.LogWarning($"{nameof(WardrobeMenu)}: {slot} has {_catalog.CountIn(slot)} items but the list shows {_rows.Length}. Add rows with EchoGame → UI → Add Wardrobe Screen.", this);
            }

            bool hasGroups = _slots.Count > 1;
            if (_groupRow.gameObject.activeSelf != hasGroups)
            {
                _groupRow.gameObject.SetActive(hasGroups);
            }

            _groupRow.SetLabel(hasGroups ? "< " + SlotName(slot) + " >" : SlotName(slot));
            SetText(_tokenText, WardrobeMath.FormatTokens(Tokens));
            int tokens = Tokens;
            for (int i = 0; i < _rows.Length; i++)
            {
                bool isShown = i < _shown.Count;
                if (_rows[i].gameObject.activeSelf != isShown)
                {
                    _rows[i].gameObject.SetActive(isShown);
                }

                if (!isShown)
                {
                    continue;
                }

                CosmeticItemSO item = _shown[i];
                WardrobeItemState state = StateOf(item, tokens);
                _rows[i].SetLabel(item.DisplayName);
                _rows[i].SetDimmed(state == WardrobeItemState.TooExpensive);
                _rowStatus[i].text = WardrobeMath.RowStatus(state, item.Price);
                _rowStatus[i].color = StatusColor(state);
                if (i < _rowSwatches.Length && _rowSwatches[i] != null)
                {
                    _rowSwatches[i].color = item.Swatch;
                }
            }

            LinkNavigation();
        }

        // Group row (if shown), the items, then Back; nothing wraps. Set by hand because hidden rows must be skipped.
        private void LinkNavigation()
        {
            Selectable previous = _groupRow.gameObject.activeSelf ? _groupRow.Selectable : null;
            if (previous != null)
            {
                SetNavigation(previous, null, _shown.Count > 0 ? _rows[0].Selectable : _backRow.Selectable);
            }

            for (int i = 0; i <= _shown.Count; i++)
            {
                Selectable current = i < _shown.Count ? _rows[i].Selectable : _backRow.Selectable;
                Selectable next = i + 1 < _shown.Count ? _rows[i + 1].Selectable : i + 1 == _shown.Count ? _backRow.Selectable : null;
                SetNavigation(current, previous, next);
                previous = current;
            }
        }

        private static void SetNavigation(Selectable current, Selectable up, Selectable down)
        {
            Navigation navigation = current.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnUp = up;
            navigation.selectOnDown = down;
            navigation.selectOnLeft = null;
            navigation.selectOnRight = null;
            current.navigation = navigation;
        }

        private void NextGroup()
        {
            if (_slots.Count < 2)
            {
                return;
            }

            _slotIndex = (_slotIndex + 1) % _slots.Count;
            Fill();
            ShowWornPreview();
        }

        private void Choose(int index)
        {
            if (index >= _shown.Count || Save == null)
            {
                return;
            }

            CosmeticItemSO item = _shown[index];
            WardrobeItemState state = StateOf(item, Tokens);
            if (state == WardrobeItemState.Worn)
            {
                return;
            }

            if (state == WardrobeItemState.TooExpensive)
            {
                PlayCue(_lockedCue);
                return;
            }

            if (state == WardrobeItemState.Affordable)
            {
                if (!Save.TryBuy(item.Id, item.Price))
                {
                    PlayCue(_lockedCue);
                    return;
                }

                PlayCue(_buyCue);
            }

            Save.Wardrobe.Equip(_catalog.CharacterId, item.Slot, item.Id);
            _save.Save();
            Fill();
            ShowDetails(index);
        }

        private void ShowDetails(int index)
        {
            if (index >= _shown.Count)
            {
                return;
            }

            CosmeticItemSO item = _shown[index];
            int tokens = Tokens;
            WardrobeItemState state = StateOf(item, tokens);
            SetText(_nameText, item.DisplayName);
            SetText(_priceText, state == WardrobeItemState.Worn || state == WardrobeItemState.Owned ? "OWNED" : WardrobeMath.FormatPrice(item.Price));
            SetText(_hintText, WardrobeMath.Hint(state, item.Price, tokens));
            var colours = item as ColourSetSO;
            SetPreview(colours != null ? colours : _catalog.ResolveColours(Save));
        }

        // Group and Back rows: show what Wren wears now.
        private void ShowWornPreview()
        {
            ColourSetSO worn = _catalog.ResolveColours(Save);
            SetText(_nameText, worn != null ? worn.DisplayName : string.Empty);
            SetText(_priceText, string.Empty);
            SetText(_hintText, _groupRow.IsSelected ? "ENTER  NEXT GROUP" : "BACK TO THE TITLE");
            SetPreview(worn);
        }

        private void SetPreview(ColourSetSO colours)
        {
            Sprite[] frames = colours != null ? colours.PreviewFrames : null;
            if (frames == _previewFrames)
            {
                return;
            }

            // Keep the run going from the same frame, so switching colours looks like a costume change mid-stride.
            _previewFrames = frames;
            _previewFrame = -1;
            bool hasFrames = frames != null && frames.Length > 0;
            _preview.enabled = hasFrames;
            if (hasFrames)
            {
                _previewFrame = WardrobeMath.PreviewFrame(_previewTime, _previewFramesPerSecond, frames.Length);
                _preview.sprite = frames[_previewFrame];
            }
        }

        private WardrobeItemState StateOf(CosmeticItemSO item, int tokens)
        {
            SaveData save = Save;
            // Colours: what Wren really wears (an unknown or unowned id falls back to the default set).
            bool isWorn = item.Slot == CosmeticSlot.Colours
                ? item == _catalog.ResolveColours(save)
                : save != null && save.Wardrobe.GetEquipped(_catalog.CharacterId, item.Slot) == item.Id && item.IsOwned(save);
            return WardrobeMath.StateOf(isWorn, item.IsOwned(save), item.Price, tokens);
        }

        private MenuRow WornRow()
        {
            for (int i = 0; i < _shown.Count; i++)
            {
                if (StateOf(_shown[i], Tokens) == WardrobeItemState.Worn)
                {
                    return _rows[i];
                }
            }

            return _shown.Count > 0 ? _rows[0] : _backRow;
        }

        private Color StatusColor(WardrobeItemState state)
        {
            switch (state)
            {
                case WardrobeItemState.Worn:
                    return _wornColor;
                case WardrobeItemState.Owned:
                    return _ownedColor;
                case WardrobeItemState.Affordable:
                    return _priceColor;
                default:
                    return _tooExpensiveColor;
            }
        }

        private static string SlotName(CosmeticSlot slot)
        {
            switch (slot)
            {
                case CosmeticSlot.Head:
                    return "HEAD";
                case CosmeticSlot.Neck:
                    return "NECK";
                default:
                    return "COLOURS";
            }
        }

        private void PlayCue(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.Play(cue);
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }
    }
}
