using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Dialogue
{
    /// <summary>
    /// View of the dialogue box (MVP): speaker name, optional portrait, the typed body text and a
    /// blinking "next" mark. Only shows what DialoguePresenter tells it and knows nothing about gameplay.
    /// Typing works through TMP maxVisibleCharacters, so the text is laid out once per line and no
    /// string is built while it types.
    /// </summary>
    public class DialogueView : MonoBehaviour
    {
        [Header("Box")]
        [SerializeField] private CanvasGroup _group;
        [Tooltip("Holds the name and the body. Its left edge moves right when there is a portrait.")]
        [SerializeField] private RectTransform _content;
        [Tooltip("Left padding of the content without a portrait, in game pixels.")]
        [SerializeField] private int _contentLeft = 6;
        [Tooltip("Left padding of the content next to a portrait, in game pixels.")]
        [SerializeField] private int _contentLeftWithPortrait = 37;

        [Header("Speaker")]
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private GameObject _portraitFrame;
        [SerializeField] private Image _portrait;

        [Header("Text")]
        [SerializeField] private TMP_Text _bodyText;

        [Header("Next mark")]
        [SerializeField] private TMP_Text _nextMark;
        [Tooltip("Blinks per second of the next mark.")]
        [SerializeField, Min(0.1f)] private float _nextMarkBlinkRate = 2f;

        private bool _isNextMarkOn;
        private bool _isNextMarkBlinkOn;
        private Sprite _shownPortrait;

        /// <summary>Lines the current body text wraps to, after SetBody.</summary>
        public int BodyLineCount => _bodyText.textInfo.lineCount;

        private void Awake()
        {
            Hide();
        }

        // Unscaled time: the level is paused while the box is open.
        private void Update()
        {
            if (!_isNextMarkOn)
            {
                return;
            }

            bool isBlinkOn = Mathf.Repeat(Time.unscaledTime * _nextMarkBlinkRate, 1f) < 0.5f;
            if (isBlinkOn != _isNextMarkBlinkOn)
            {
                _isNextMarkBlinkOn = isBlinkOn;
                _nextMark.enabled = isBlinkOn;
            }
        }

        public void Show()
        {
            _group.alpha = 1f;
        }

        public void Hide()
        {
            _group.alpha = 0f;
            SetNextMark(false);
        }

        /// <summary>Shows the speaker's name and makes room for a portrait when there is one.</summary>
        public void SetSpeaker(string displayName, Color nameColor, bool hasPortrait)
        {
            _nameText.text = displayName;
            _nameText.color = nameColor;
            _portraitFrame.SetActive(hasPortrait);
            Vector2 offsetMin = _content.offsetMin;
            offsetMin.x = hasPortrait ? _contentLeftWithPortrait : _contentLeft;
            _content.offsetMin = offsetMin;
        }

        /// <summary>Shows one portrait frame at its own pixel size. Does nothing if it is already shown.</summary>
        public void SetPortrait(Sprite frame)
        {
            if (frame == _shownPortrait)
            {
                return;
            }

            _shownPortrait = frame;
            _portrait.sprite = frame;
            if (frame != null)
            {
                _portrait.rectTransform.sizeDelta = frame.rect.size;
            }
        }

        /// <summary>
        /// Lays out a new body text with nothing visible yet.
        /// Returns how many characters it has (what SetVisibleCharacters counts).
        /// </summary>
        public int SetBody(string text)
        {
            _bodyText.text = text;
            _bodyText.maxVisibleCharacters = 0;
            _bodyText.ForceMeshUpdate();
            return _bodyText.textInfo.characterCount;
        }

        /// <summary>Character <paramref name="index"/> of the body, rich text tags left out.</summary>
        public char GetBodyCharacter(int index)
        {
            return _bodyText.textInfo.characterInfo[index].character;
        }

        public void SetVisibleCharacters(int count)
        {
            if (_bodyText.maxVisibleCharacters != count)
            {
                _bodyText.maxVisibleCharacters = count;
            }
        }

        /// <summary>Shows (blinking) or hides the mark that says "press to continue".</summary>
        public void SetNextMark(bool isOn)
        {
            _isNextMarkOn = isOn;
            _isNextMarkBlinkOn = isOn;
            _nextMark.enabled = isOn;
        }
    }
}
