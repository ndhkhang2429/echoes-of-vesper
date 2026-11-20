using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Hud
{
    /// <summary>
    /// View of the in-level HUD (MVP): echo slots, run time bar and the level name banner.
    /// Only shows what HudPresenter tells it and knows nothing about gameplay.
    /// Blinking and fading use unscaled time and only touch a Graphic when its look changes,
    /// so the canvas is not rebuilt every frame.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        // Alpha of a blinking element during the "off" half of a blink. Dim, never invisible.
        private const float BlinkOffAlpha = 0.3f;

        [Header("Echo slots")]
        [Tooltip("One image per possible echo, left to right. Slot 0 shows the oldest echo.")]
        [SerializeField] private Image[] _echoSlots;
        [SerializeField] private Sprite _slotFullSprite;
        [SerializeField] private Sprite _slotEmptySprite;
        [Tooltip("Blinks per second of the oldest echo while the next run will replace it.")]
        [SerializeField, Min(0.1f)] private float _replaceBlinkRate = 1.5f;

        [Header("Run time")]
        [SerializeField] private RectTransform _timeFill;
        [SerializeField] private Image _timeFillImage;
        [Tooltip("Width of the full bar in game pixels.")]
        [SerializeField, Min(1)] private int _timeFillWidth = 122;
        [SerializeField] private Color _timeNormalColor = new Color32(232, 238, 248, 255);
        [SerializeField] private Color _timeLowColor = new Color32(255, 79, 109, 255);
        [Tooltip("Blinks per second of the bar when time is almost up.")]
        [SerializeField, Min(0.1f)] private float _lowTimeBlinkRate = 3f;

        [Header("Key hint")]
        [Tooltip("Optional. Small reminder of F / Q / R at the bottom right; hidden in a level without echoes.")]
        [SerializeField] private GameObject _keyHint;
        [Tooltip("Optional. \"PRESS ANY KEY TO SKIP\" at the bottom right while the level preview plays (task 4.1b).")]
        [SerializeField] private GameObject _skipHint;

        [Header("Level name")]
        [SerializeField] private CanvasGroup _levelNameGroup;
        [SerializeField] private TMP_Text _levelNameText;
        [Tooltip("Optional. The same text drawn 1 px lower in a dark colour, as a shadow.")]
        [SerializeField] private TMP_Text _levelNameShadow;
        [Tooltip("Seconds the name stays fully visible.")]
        [SerializeField, Min(0f)] private float _levelNameHold = 2f;
        [Tooltip("Seconds the name takes to fade out.")]
        [SerializeField, Min(0f)] private float _levelNameFade = 1f;

        private int _slotCount;
        private int _echoCount;
        private bool _isReplaceWarningOn;
        private bool _isSlotBlinkOn = true;
        private int _shownFillWidth = -1;
        private bool _isTimeLow;
        private bool _isTimeBlinkOn = true;
        private bool _isLevelNameShowing;
        private bool _isKeyHintWanted;
        private float _levelNameElapsed;

        private void Awake()
        {
            if (_levelNameGroup != null)
            {
                _levelNameGroup.alpha = 0f;
            }
        }

        private void Update()
        {
            float time = Time.unscaledTime;

            if (_isReplaceWarningOn)
            {
                bool isOn = HudMath.IsBlinkOn(time, _replaceBlinkRate);
                if (isOn != _isSlotBlinkOn)
                {
                    _isSlotBlinkOn = isOn;
                    SetAlpha(_echoSlots[0], isOn ? 1f : BlinkOffAlpha);
                }
            }

            if (_isTimeLow)
            {
                bool isOn = HudMath.IsBlinkOn(time, _lowTimeBlinkRate);
                if (isOn != _isTimeBlinkOn)
                {
                    _isTimeBlinkOn = isOn;
                    SetAlpha(_timeFillImage, isOn ? 1f : BlinkOffAlpha);
                }
            }

            if (_isLevelNameShowing)
            {
                _levelNameElapsed += Time.unscaledDeltaTime;
                float alpha = HudMath.BannerAlpha(_levelNameElapsed, _levelNameHold, _levelNameFade);
                _levelNameGroup.alpha = alpha;
                _isLevelNameShowing = alpha > 0f;
            }
        }

        /// <summary>Shows one slot per echo the level allows (LevelDataSO.MaxEchoes) and hides the rest.</summary>
        public void SetSlotCount(int maxEchoes)
        {
            _slotCount = Mathf.Clamp(maxEchoes, 0, _echoSlots.Length);
            for (int i = 0; i < _echoSlots.Length; i++)
            {
                _echoSlots[i].gameObject.SetActive(i < _slotCount);
            }

            RefreshSlots();
        }

        /// <summary>Fills the first <paramref name="count"/> slots; the others show as empty.</summary>
        public void SetEchoCount(int count)
        {
            _echoCount = count;
            RefreshSlots();
        }

        /// <summary>Blinks the oldest echo's slot: the next run will replace that echo.</summary>
        public void SetReplaceWarning(bool isOn)
        {
            if (isOn == _isReplaceWarningOn || _echoSlots.Length == 0)
            {
                return;
            }

            _isReplaceWarningOn = isOn;
            _isSlotBlinkOn = true;
            SetAlpha(_echoSlots[0], 1f);
        }

        /// <summary>Shows or hides the run time bar (hidden in a level without echoes, where runs never time out).</summary>
        public void SetTimeBarVisible(bool isVisible)
        {
            // The fill sits inside the bar's frame; hiding the frame hides both.
            _timeFill.parent.gameObject.SetActive(isVisible);
        }

        /// <summary>Shows or hides the F / Q / R reminder (hidden in a level without echoes, where those keys do nothing).</summary>
        public void SetKeyHintVisible(bool isVisible)
        {
            _isKeyHintWanted = isVisible;
            bool isSkipShowing = _skipHint != null && _skipHint.activeSelf;
            SetActive(_keyHint, isVisible && !isSkipShowing);
        }

        /// <summary>
        /// Shows or hides the skip hint of the level preview. It takes the key hint's place while shown,
        /// and the key hint comes back (if the level wants it) when it hides.
        /// </summary>
        public void SetSkipHintVisible(bool isVisible)
        {
            SetActive(_skipHint, isVisible);
            SetActive(_keyHint, _isKeyHintWanted && !isVisible);
        }

        /// <summary>
        /// Sets how full the time bar is (1 = whole run left) and whether time is almost up.
        /// Only resizes the bar when its width in whole pixels changes.
        /// </summary>
        public void SetTimeLeft(float fraction, bool isLow)
        {
            int width = HudMath.FillPixels(fraction, _timeFillWidth);
            if (width != _shownFillWidth)
            {
                _shownFillWidth = width;
                Vector2 size = _timeFill.sizeDelta;
                size.x = width;
                _timeFill.sizeDelta = size;
            }

            if (isLow != _isTimeLow)
            {
                _isTimeLow = isLow;
                _isTimeBlinkOn = true;
                _timeFillImage.color = isLow ? _timeLowColor : _timeNormalColor;
            }
        }

        /// <summary>Shows the level name in the middle of the screen, then fades it out.</summary>
        public void ShowLevelName(string levelName)
        {
            if (_levelNameGroup == null || _levelNameText == null)
            {
                return;
            }

            _levelNameText.text = levelName;
            if (_levelNameShadow != null)
            {
                _levelNameShadow.text = levelName;
            }

            _levelNameElapsed = 0f;
            _levelNameGroup.alpha = 1f;
            _isLevelNameShowing = true;
        }

        private void RefreshSlots()
        {
            for (int i = 0; i < _slotCount; i++)
            {
                Sprite sprite = i < _echoCount ? _slotFullSprite : _slotEmptySprite;
                if (_echoSlots[i].sprite != sprite)
                {
                    _echoSlots[i].sprite = sprite;
                }
            }
        }

        private static void SetActive(GameObject target, bool isActive)
        {
            if (target != null && target.activeSelf != isActive)
            {
                target.SetActive(isActive);
            }
        }

        private static void SetAlpha(Graphic graphic, float alpha)
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }
}
