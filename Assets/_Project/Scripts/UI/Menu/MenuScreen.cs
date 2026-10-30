using UnityEngine;
using UnityEngine.EventSystems;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// One screen of a menu (title, pause, settings, level select): a CanvasGroup shown or hidden as a whole.
    /// Remembers which row was selected last, so coming back to a screen lands on the same row, and keeps
    /// something selected while it is shown (a mouse click on empty space would otherwise leave the keyboard
    /// with nothing to move from).
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class MenuScreen : MonoBehaviour
    {
        [Tooltip("Row selected the first time the screen opens.")]
        [SerializeField] private MenuRow _firstRow;

        private CanvasGroup _group;
        private MenuRow[] _rows;
        private MenuRow _lastSelected;

        public bool IsShown { get; private set; }

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _rows = GetComponentsInChildren<MenuRow>(true);
            foreach (MenuRow row in _rows)
            {
                row.Selected += HandleRowSelected;
            }

            SetVisible(false);
        }

        private void OnDestroy()
        {
            if (_rows == null)
            {
                return;
            }

            foreach (MenuRow row in _rows)
            {
                if (row != null)
                {
                    row.Selected -= HandleRowSelected;
                }
            }
        }

        /// <summary>
        /// Shows the screen and selects <paramref name="select"/>, or else the row selected last time,
        /// or else the first row.
        /// </summary>
        public void Show(MenuRow select = null)
        {
            SetVisible(true);
            MenuRow target = select != null ? select : _lastSelected != null ? _lastSelected : _firstRow;
            if (target != null)
            {
                target.SelectQuietly();
            }
        }

        public void Hide()
        {
            SetVisible(false);

            // Let go of the selection: a hidden row that stays selected would still take the UI module's
            // W / S (shared with gameplay) and tick, or move the selection, while the player walks.
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem != null && eventSystem.currentSelectedGameObject != null
                && eventSystem.currentSelectedGameObject.transform.IsChildOf(transform))
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }

        /// <summary>Stops clicks and key presses on the screen while it stays visible (e.g. while a scene loads).</summary>
        public void Lock()
        {
            _group.interactable = false;
            _group.blocksRaycasts = false;
        }

        /// <summary>Call every frame while the screen is the active one. Cheap: one reference check.</summary>
        public void KeepSelection()
        {
            if (!IsShown)
            {
                return;
            }

            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            GameObject selected = eventSystem.currentSelectedGameObject;
            if (selected == null || !selected.transform.IsChildOf(transform))
            {
                MenuRow target = _lastSelected != null ? _lastSelected : _firstRow;
                if (target != null)
                {
                    target.SelectQuietly();
                }
            }
        }

        private void SetVisible(bool isVisible)
        {
            IsShown = isVisible;
            _group.alpha = isVisible ? 1f : 0f;
            _group.interactable = isVisible;
            _group.blocksRaycasts = isVisible;
        }

        private void HandleRowSelected(MenuRow row)
        {
            _lastSelected = row;
        }
    }
}
