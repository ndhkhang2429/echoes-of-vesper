using System;
using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Journal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// Level select (GDD 9): one row per level of the catalog. Open levels show their name and "CLEAR" once
    /// completed; locked ones show "? ? ?" and cannot be started. The panel on the right shows the selected
    /// level's area, name, fewest echoes against par, and whether its Memory Fragment was found.
    /// Rows are filled once per opening, never per frame. Starting a level is left to the owner (LevelChosen).
    /// When the list holds more rows than fit (task 3.7: 18 levels, room for 14), the rows sit in a clipped
    /// content object that slides by whole rows so the selected row is always in view.
    /// </summary>
    public class LevelSelectMenu : MonoBehaviour
    {
        private const string LockedTitle = "? ? ?";

        [SerializeField] private MenuScreen _screen;
        [SerializeField] private LevelCatalogSO _catalog;
        [Tooltip("Optional. Shows whether each level's Memory Fragment was found.")]
        [SerializeField] private MemoryFragmentCatalogSO _fragments;

        [Header("List")]
        [Tooltip("One row per level, top to bottom. Rows past the catalog's size are hidden.")]
        [SerializeField] private MenuRow[] _rows = new MenuRow[0];
        [Tooltip("Small text at the right end of each row (CLEAR / LOCKED), same order as Rows.")]
        [SerializeField] private TMP_Text[] _rowStatus = new TMP_Text[0];
        [SerializeField] private MenuRow _backRow;
        [SerializeField] private TMP_Text _countText;

        [Header("Scrolling")]
        [Tooltip("Optional. Parent of the rows inside a clipped viewport; moved up by whole rows. Empty = no scrolling.")]
        [SerializeField] private RectTransform _listContent;
        [Tooltip("How many rows the viewport shows at once.")]
        [SerializeField, Min(1)] private int _visibleRows = 14;
        [Tooltip("Height of one row in canvas units (the rows' spacing).")]
        [SerializeField, Min(1f)] private float _rowHeight = 10f;
        [Tooltip("Optional. Shown while rows are hidden above / below the viewport.")]
        [SerializeField] private GameObject _moreAbove;
        [SerializeField] private GameObject _moreBelow;

        [Header("Details")]
        [SerializeField] private TMP_Text _areaText;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _recordText;
        [SerializeField] private TMP_Text _fragmentText;
        [SerializeField] private TMP_Text _hintText;

        [Header("Feel")]
        [Tooltip("Optional. Played when a locked level is chosen.")]
        [SerializeField] private AudioCueSO _lockedCue;

        private ISaveService _save;
        private IAudioService _audio;
        private int _shownCount;
        private int _firstVisible;

        /// <summary>Raised when an open level is chosen. The owner loads it.</summary>
        public event Action<LevelDataSO> LevelChosen;

        /// <summary>Raised after the screen closes (Back).</summary>
        public event Action Closed;

        public bool IsOpen => _screen.IsShown;

        private SaveData Save => _save != null ? _save.Data : null;

        private void Awake()
        {
            if (_screen == null || _catalog == null || _backRow == null || _rows.Length != _rowStatus.Length)
            {
                Debug.LogError($"{nameof(LevelSelectMenu)} needs its Screen, the Level Catalog, the Back row, and one status text per row.", this);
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

            if (_backRow.Selectable is Button back)
            {
                back.onClick.AddListener(Close);
            }

            _backRow.Selected += _ => ShowBackDetails();
        }

        private void OnEnable()
        {
            // Optional: missing when Play From Boot is off; then only the first level is open.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
        }

        private void Update()
        {
            _screen.KeepSelection();
        }

        /// <summary>Fills the list and shows it on the level "Continue" would start.</summary>
        public void Open()
        {
            if (!enabled)
            {
                return;
            }

            FillRows();
            int start = LevelProgress.ContinueIndex(_catalog.LevelIds, Save);
            _firstVisible = 0;
            ScrollTo(start >= 0 && start < _shownCount ? start : 0);
            _screen.Show(start >= 0 && start < _shownCount ? _rows[start] : _backRow);
        }

        /// <summary>Hides the screen and raises Closed. Does nothing if it is not open.</summary>
        public void Close()
        {
            if (!_screen.IsShown)
            {
                return;
            }

            _screen.Hide();
            Closed?.Invoke();
        }

        /// <summary>Stops clicks and keys while the chosen level loads.</summary>
        public void Lock()
        {
            _screen.Lock();
        }

        private void FillRows()
        {
            _shownCount = Mathf.Min(_catalog.Count, _rows.Length);
            if (_catalog.Count > _rows.Length)
            {
                Debug.LogWarning($"{nameof(LevelSelectMenu)}: the catalog has {_catalog.Count} levels but the list shows {_rows.Length}. Rebuild the main menu.", this);
            }

            int clearCount = 0;
            for (int i = 0; i < _rows.Length; i++)
            {
                bool isShown = i < _shownCount;
                if (_rows[i].gameObject.activeSelf != isShown)
                {
                    _rows[i].gameObject.SetActive(isShown);
                    _rowStatus[i].gameObject.SetActive(isShown);
                }

                if (!isShown)
                {
                    continue;
                }

                LevelDataSO level = _catalog.Get(i);
                bool isOpen = IsOpenLevel(i);
                bool isClear = Save != null && Save.IsLevelCompleted(level.LevelId);
                if (isClear)
                {
                    clearCount++;
                }

                string code = JournalMath.FormatLevel(level.LevelId);
                _rows[i].SetLabel(code + " " + (isOpen ? level.DisplayName.ToUpperInvariant() : LockedTitle));
                _rows[i].SetDimmed(!isOpen);
                _rowStatus[i].text = isClear ? "CLEAR" : isOpen ? string.Empty : "LOCKED";
            }

            LinkNavigation();
            if (_countText != null)
            {
                _countText.text = clearCount + "/" + _shownCount + " CLEAR";
            }
        }

        // Up / down through the shown rows, then Back; nothing wraps. Set by hand because hidden rows
        // must be skipped.
        private void LinkNavigation()
        {
            Selectable previous = null;
            for (int i = 0; i <= _shownCount; i++)
            {
                Selectable current = i < _shownCount ? _rows[i].Selectable : _backRow.Selectable;
                Selectable next = i + 1 < _shownCount ? _rows[i + 1].Selectable : i + 1 == _shownCount ? _backRow.Selectable : null;
                Navigation navigation = current.navigation;
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnUp = previous;
                navigation.selectOnDown = next;
                navigation.selectOnLeft = null;
                navigation.selectOnRight = null;
                current.navigation = navigation;
                previous = current;
            }
        }

        private void Choose(int index)
        {
            if (index >= _shownCount)
            {
                return;
            }

            if (!IsOpenLevel(index))
            {
                if (_audio != null && _lockedCue != null)
                {
                    _audio.Play(_lockedCue);
                }

                return;
            }

            LevelChosen?.Invoke(_catalog.Get(index));
        }

        private void ShowDetails(int index)
        {
            if (index >= _shownCount)
            {
                return;
            }

            ScrollTo(index);
            LevelDataSO level = _catalog.Get(index);
            string code = JournalMath.FormatLevel(level.LevelId);
            SetText(_areaText, _catalog.AreaNameOf(index).ToUpperInvariant());
            if (!IsOpenLevel(index))
            {
                SetText(_titleText, code + " " + LockedTitle);
                SetText(_recordText, string.Empty);
                SetText(_fragmentText, string.Empty);
                string previous = index > 0 ? JournalMath.FormatLevel(_catalog.Get(index - 1).LevelId) : string.Empty;
                SetText(_hintText, "FINISH " + previous + " TO OPEN");
                return;
            }

            int best = 0;
            bool isClear = Save != null && Save.TryGetBestEchoes(level.LevelId, out best);
            SetText(_titleText, code + " " + level.DisplayName.ToUpperInvariant());
            SetText(_recordText, MenuMath.FormatRecord(isClear, best, level.Par));
            SetText(_fragmentText, FragmentText(level.LevelId));
            SetText(_hintText, "ENTER  PLAY");
        }

        // Slides the list by whole rows so the row is in view (only when it is not already). Runs on selection
        // changes, never per frame.
        private void ScrollTo(int index)
        {
            if (_listContent == null)
            {
                return;
            }

            _firstVisible = MenuMath.FirstVisibleRow(index, _firstVisible, _visibleRows, _shownCount);
            Vector2 position = _listContent.anchoredPosition;
            position.y = _firstVisible * _rowHeight;
            _listContent.anchoredPosition = position;
            SetActive(_moreAbove, _firstVisible > 0);
            SetActive(_moreBelow, _firstVisible + _visibleRows < _shownCount);
        }

        private static void SetActive(GameObject target, bool isActive)
        {
            if (target != null && target.activeSelf != isActive)
            {
                target.SetActive(isActive);
            }
        }

        private void ShowBackDetails()
        {
            SetText(_areaText, string.Empty);
            SetText(_titleText, string.Empty);
            SetText(_recordText, string.Empty);
            SetText(_fragmentText, string.Empty);
            SetText(_hintText, "BACK TO THE TITLE");
        }

        private string FragmentText(string levelId)
        {
            if (_fragments == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < _fragments.Count; i++)
            {
                MemoryFragmentSO fragment = _fragments.Get(i);
                if (fragment != null && fragment.LevelId == levelId)
                {
                    bool isFound = Save != null && Save.HasFragment(fragment.Id);
                    return isFound ? "MEMORY FRAGMENT  FOUND" : "MEMORY FRAGMENT  ? ? ?";
                }
            }

            return string.Empty;
        }

        private bool IsOpenLevel(int index)
        {
            return LevelProgress.IsUnlocked(_catalog.LevelIds, index, Save);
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
