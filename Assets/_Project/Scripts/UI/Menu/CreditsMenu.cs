using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The CREDITS screen of the main menu (task 4.4): the text from a CreditsSO rolls slowly up inside a
    /// masked window, starts over when it has passed, and Back (or Esc) closes it. Also opened by itself
    /// after the ending (CreditsRequestSO). Runs on unscaled time. The text is built once in Awake; the roll
    /// only moves one RectTransform, snapped to whole pixels so the pixel font stays sharp.
    /// </summary>
    public class CreditsMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MenuScreen _screen;
        [SerializeField] private Button _backButton;
        [SerializeField] private CreditsSO _credits;
        [Tooltip("The masked window the text rolls inside (has a RectMask2D).")]
        [SerializeField] private RectTransform _window;
        [Tooltip("The text, a child of the window, anchored to its top.")]
        [SerializeField] private TMP_Text _text;

        [Header("Look")]
        [SerializeField] private Color _headingColor = new Color32(120, 220, 255, 255);

        [Header("Roll")]
        [Tooltip("Pixels per second (reference resolution 384 × 216).")]
        [SerializeField, Min(1f)] private float _speed = 14f;
        [Tooltip("Seconds the start stays still before the roll begins.")]
        [SerializeField, Min(0f)] private float _startHold = 2f;

        private RectTransform _content;
        private float _contentHeight;
        private float _offset;
        private float _holdLeft;

        /// <summary>Raised after the screen closes (Back or Esc).</summary>
        public event Action Closed;

        public bool IsOpen => _screen != null && _screen.IsShown;

        private void Awake()
        {
            if (_screen == null || _backButton == null || _credits == null || _window == null || _text == null)
            {
                Debug.LogError($"{nameof(CreditsMenu)} needs its Screen, the Back button, the Credits asset, the Window and the Text.", this);
                enabled = false;
                return;
            }

            _content = _text.rectTransform;
            _text.richText = true;
            _text.text = CreditsMath.BuildText(_credits.Sections, ColorUtility.ToHtmlStringRGB(_headingColor));
            _contentHeight = Mathf.Ceil(_text.GetPreferredValues(_text.text, _content.rect.width, 0f).y);
            _content.sizeDelta = new Vector2(_content.sizeDelta.x, _contentHeight);
            _backButton.onClick.AddListener(Close);
        }

        private void Update()
        {
            if (!_screen.IsShown)
            {
                return;
            }

            _screen.KeepSelection();
            if (_holdLeft > 0f)
            {
                _holdLeft -= Time.unscaledDeltaTime;
                return;
            }

            _offset = CreditsMath.Advance(_offset, _speed * Time.unscaledDeltaTime, _contentHeight, _window.rect.height);
            ApplyOffset();
        }

        /// <summary>Shows the screen with the text back at its start.</summary>
        public void Open()
        {
            if (!enabled)
            {
                return;
            }

            _offset = 0f;
            _holdLeft = _startHold;
            ApplyOffset();
            _screen.Show();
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

        private void ApplyOffset()
        {
            _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, Mathf.Round(_offset));
        }
    }
}
