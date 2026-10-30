using System;
using EchoGame.Core.Audio;
using EchoGame.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// One row of a menu (a Button, a Slider...): shows the "&gt;" marker and the bright colour while it is
    /// selected, and plays a short tick when the selection moves to it. Hovering with the mouse selects it,
    /// so mouse, keyboard and gamepad always agree on which row is active. Pressing a Button row plays a
    /// confirm sound, except on a dimmed row (its owner plays its own "not now" sound).
    /// Selection itself is the EventSystem's (Boot scene); this only shows it.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class MenuRow : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        [SerializeField] private TMP_Text _label;
        [Tooltip("Optional. Shown only while the row is selected (the \">\" arrow).")]
        [SerializeField] private Graphic _marker;
        [SerializeField] private Color _normalColor = Color.gray;
        [SerializeField] private Color _selectedColor = Color.white;
        [Tooltip("Colour of a row that cannot be used right now, e.g. a locked level.")]
        [SerializeField] private Color _dimmedColor = Color.gray;
        [Tooltip("Optional. Played when the selection moves to this row.")]
        [SerializeField] private AudioCueSO _moveCue;
        [Tooltip("Optional. Played when the row is pressed (Button only), unless it is dimmed.")]
        [SerializeField] private AudioCueSO _confirmCue;

        private Selectable _selectable;
        private IAudioService _audio;
        private bool _isSelected;
        private bool _isDimmed;
        private bool _isQuietSelect;

        /// <summary>Raised when this row becomes the selected one.</summary>
        public event Action<MenuRow> Selected;

        /// <summary>The Button / Slider on this object. Safe to read before Awake.</summary>
        public Selectable Selectable => _selectable != null ? _selectable : _selectable = GetComponent<Selectable>();
        public bool IsSelected => _isSelected;

        private void Awake()
        {
            if (Selectable is Button button)
            {
                button.onClick.AddListener(HandleClicked);
            }

            Refresh();
        }

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _audio);
        }

        private void OnDisable()
        {
            _isSelected = false;
            Refresh();
        }

        public void SetLabel(string text)
        {
            if (_label != null)
            {
                _label.text = text;
            }
        }

        /// <summary>Greys the row out but keeps it selectable (a locked level can still be looked at).</summary>
        public void SetDimmed(bool isDimmed)
        {
            _isDimmed = isDimmed;
            Refresh();
        }

        /// <summary>Selects this row without the tick, e.g. when a menu screen opens.</summary>
        public void SelectQuietly()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            if (eventSystem.currentSelectedGameObject == gameObject)
            {
                // Already selected (no OnSelect will come): make sure it shows.
                _isSelected = true;
                Refresh();
                Selected?.Invoke(this);
                return;
            }

            _isQuietSelect = true;
            eventSystem.SetSelectedGameObject(gameObject);
            _isQuietSelect = false;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _isSelected = true;
            Refresh();
            if (!_isQuietSelect && _audio != null && _moveCue != null)
            {
                _audio.Play(_moveCue);
            }

            Selected?.Invoke(this);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _isSelected = false;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem != null && Selectable != null && Selectable.IsInteractable()
                && eventSystem.currentSelectedGameObject != gameObject)
            {
                eventSystem.SetSelectedGameObject(gameObject);
            }
        }

        private void HandleClicked()
        {
            if (!_isDimmed && _audio != null && _confirmCue != null)
            {
                _audio.Play(_confirmCue);
            }
        }

        private void Refresh()
        {
            if (_label != null)
            {
                _label.color = _isSelected ? _selectedColor : _isDimmed ? _dimmedColor : _normalColor;
            }

            if (_marker != null && _marker.enabled != _isSelected)
            {
                _marker.enabled = _isSelected;
            }
        }
    }
}
