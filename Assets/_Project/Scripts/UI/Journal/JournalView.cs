using TMPro;
using UnityEngine;

namespace EchoGame.UI.Journal
{
    /// <summary>
    /// View of Iris's journal (MVP): a list of pages on the left (found ones by title, the rest as
    /// "? ? ?"), the selected page on the right, a count of pages found, and a small "fragment found" notice
    /// in the top right corner that shows during play. The list has a fixed number of row slots; when the
    /// catalog has more pages (19 since task 3.7b), JournalPresenter scrolls by refilling the slots and the
    /// small arrows show that more pages sit above or below (task 3.9). Only shows what JournalPresenter tells it.
    /// </summary>
    public class JournalView : MonoBehaviour
    {
        [Header("Book")]
        [SerializeField] private CanvasGroup _book;
        [SerializeField] private TMP_Text _countText;

        [Header("List")]
        [Tooltip("Row slots, top to bottom. A longer catalog scrolls through them; slots past a short catalog are hidden.")]
        [SerializeField] private TMP_Text[] _rows = new TMP_Text[0];
        [Tooltip("Arrow next to the selected row.")]
        [SerializeField] private RectTransform _marker;
        [SerializeField] private Color _foundColor = Color.white;
        [SerializeField] private Color _missingColor = Color.gray;
        [SerializeField] private Color _selectedColor = Color.white;
        [Tooltip("Optional. Small arrow above the list, shown while pages are hidden above (task 3.9).")]
        [SerializeField] private GameObject _moreAbove;
        [Tooltip("Optional. Small arrow below the list, shown while pages are hidden below (task 3.9).")]
        [SerializeField] private GameObject _moreBelow;

        [Header("Page")]
        [SerializeField] private TMP_Text _pageTitle;
        [SerializeField] private TMP_Text _pageMeta;
        [SerializeField] private TMP_Text _pageBody;

        [Header("Notice")]
        [SerializeField] private CanvasGroup _toast;
        [SerializeField] private TMP_Text _toastTitle;

        private bool[] _isRowFound = new bool[0];
        private int _selectedRow = -1;
        private float _shownToastAlpha = -1f;

        public int RowCapacity => _rows.Length;

        /// <summary>True when the page text is longer than the page, after SetPage.</summary>
        public bool IsPageOverflowing => _pageBody.isTextOverflowing;

        private void Awake()
        {
            _isRowFound = new bool[_rows.Length];
            HideBook();
            SetToastAlpha(0f);
        }

        public void ShowBook()
        {
            _book.alpha = 1f;
        }

        public void HideBook()
        {
            _book.alpha = 0f;
        }

        public void SetCount(string text)
        {
            _countText.text = text;
        }

        /// <summary>Shows the first <paramref name="count"/> rows and hides the rest.</summary>
        public void SetRowCount(int count)
        {
            for (int i = 0; i < _rows.Length; i++)
            {
                bool isOn = i < count;
                if (_rows[i].gameObject.activeSelf != isOn)
                {
                    _rows[i].gameObject.SetActive(isOn);
                }
            }
        }

        /// <summary>Shows or hides the "more pages" arrows. Either may be missing on an older prefab.</summary>
        public void SetMoreArrows(bool isMoreAbove, bool isMoreBelow)
        {
            SetActive(_moreAbove, isMoreAbove);
            SetActive(_moreBelow, isMoreBelow);
        }

        public void SetRow(int index, string text, bool isFound)
        {
            _rows[index].text = text;
            _isRowFound[index] = isFound;
            _rows[index].color = RowColor(index);
        }

        /// <summary>Moves the arrow to row slot <paramref name="index"/> and highlights it. -1 hides the arrow.</summary>
        public void SelectRow(int index)
        {
            int previous = _selectedRow;
            _selectedRow = index;
            if (previous >= 0 && previous < _rows.Length)
            {
                _rows[previous].color = RowColor(previous);
            }

            if (index < 0 || index >= _rows.Length)
            {
                _marker.gameObject.SetActive(false);
                return;
            }

            _rows[index].color = RowColor(index);
            _marker.gameObject.SetActive(true);
            Vector2 position = _marker.anchoredPosition;
            position.y = _rows[index].rectTransform.anchoredPosition.y;
            _marker.anchoredPosition = position;
        }

        public void SetPage(string title, string meta, string body)
        {
            _pageTitle.text = title;
            _pageMeta.text = meta;
            _pageBody.text = body;
            _pageBody.ForceMeshUpdate();
        }

        public void SetToastTitle(string title)
        {
            _toastTitle.text = title;
        }

        /// <summary>Fades the notice. Does nothing if the alpha did not change.</summary>
        public void SetToastAlpha(float alpha)
        {
            if (Mathf.Approximately(alpha, _shownToastAlpha))
            {
                return;
            }

            _shownToastAlpha = alpha;
            _toast.alpha = alpha;
        }

        private static void SetActive(GameObject target, bool isActive)
        {
            if (target != null && target.activeSelf != isActive)
            {
                target.SetActive(isActive);
            }
        }

        private Color RowColor(int index)
        {
            if (index == _selectedRow)
            {
                return _selectedColor;
            }

            return _isRowFound[index] ? _foundColor : _missingColor;
        }
    }
}
