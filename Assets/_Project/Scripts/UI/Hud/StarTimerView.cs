using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Hud
{
    /// <summary>
    /// Star timer of the HUD (task 4.4b), top right: a bar that drains as the solve clock runs, from full at
    /// 0 s to empty at Bar Length × the bronze time, so the 0-star stretch after the last mark shows too. Three marks sit on it where the gold, silver and bronze times are, each
    /// with a star above it; when the bar drains past a mark that star goes dark (with a short blink), so the
    /// player sees a star being lost. The text left of the bar counts down to the next lost star.
    /// View only: HudPresenter feeds it the solve time; nothing here allocates per frame.
    /// </summary>
    public class StarTimerView : MonoBehaviour
    {
        [Header("Bar")]
        [SerializeField] private RectTransform _fill;
        [SerializeField] private Image _fillImage;
        [Tooltip("Width of a full fill, in pixels.")]
        [SerializeField, Min(1)] private int _fillWidth = 98;
        [Tooltip("The bar runs out at this many times the bronze time. 1.7 leaves the left part of the bar for 0 stars.")]
        [SerializeField, Min(1f)] private float _barLength = 1.7f;

        [Header("Marks (gold, silver, bronze)")]
        [Tooltip("1 px marks on the bar: gold, silver, bronze.")]
        [SerializeField] private RectTransform[] _marks = new RectTransform[3];
        [Tooltip("Star above each mark: gold, silver, bronze. Gold is lost first.")]
        [SerializeField] private Image[] _stars = new Image[3];

        [Header("Countdown")]
        [SerializeField] private TMP_Text _countdown;

        [Header("Colours")]
        [SerializeField] private Color _litColor = new Color32(255, 214, 92, 255);
        [SerializeField] private Color _darkColor = new Color32(52, 58, 92, 255);
        [Tooltip("Bar colour while 3, 2, 1 and 0 stars are still possible.")]
        [SerializeField] private Color[] _tierColors =
        {
            new Color32(255, 214, 92, 255),
            new Color32(200, 206, 222, 255),
            new Color32(205, 127, 70, 255),
            new Color32(90, 90, 120, 255),
        };
        [SerializeField] private Color _countdownColor = new Color32(232, 238, 248, 255);
        [SerializeField] private Color _countdownOverColor = new Color32(150, 150, 180, 255);

        [Header("Losing a star")]
        [Tooltip("Seconds the lost star blinks before it stays dark (unscaled time).")]
        [SerializeField, Min(0f)] private float _loseBlinkTime = 0.6f;
        [SerializeField, Min(0.1f)] private float _loseBlinkRate = 8f;

        private float _goldTime;
        private float _silverTime;
        private float _bronzeTime;
        private float _barTime;
        private int _shownFillWidth = -1;
        private int _shownStars = -1;
        private int _shownSeconds = -1;
        private bool _shownOver;
        private int _blinkingStar = -1;
        private float _blinkTimer;

        public int ShownStars => _shownStars;

        /// <summary>Places the marks for this level's times. Call once, before the first SetTime.</summary>
        public void Setup(float goldTime, float silverTime, float bronzeTime)
        {
            _goldTime = goldTime;
            _silverTime = silverTime;
            _bronzeTime = Mathf.Max(0.01f, bronzeTime);
            _barTime = _bronzeTime * _barLength;
            PlaceMark(0, goldTime);
            PlaceMark(1, silverTime);
            PlaceMark(2, bronzeTime);
            _shownFillWidth = -1;
            _shownStars = -1;
            _shownSeconds = -1;
        }

        /// <summary>
        /// Shows the solve clock. <paramref name="stars"/> is how many stars the time still gives; when it drops
        /// below the shown count the lost star blinks (if <paramref name="animate"/>). Returns true when a star
        /// was just lost, so the presenter can play the sound.
        /// </summary>
        public bool SetTime(float solveSeconds, int stars, bool animate)
        {
            int width = HudMath.FillPixels(1f - solveSeconds / _barTime, _fillWidth);
            if (width != _shownFillWidth)
            {
                _shownFillWidth = width;
                Vector2 size = _fill.sizeDelta;
                size.x = width;
                _fill.sizeDelta = size;
            }

            bool isLost = false;
            if (stars != _shownStars)
            {
                isLost = animate && _shownStars > stars && stars >= 0;
                _blinkingStar = isLost ? 2 - stars : -1;
                _blinkTimer = _loseBlinkTime;
                _shownStars = stars;
                _fillImage.color = _tierColors[Mathf.Clamp(3 - stars, 0, _tierColors.Length - 1)];
                for (int i = 0; i < _stars.Length; i++)
                {
                    // Star i (0 = gold) is still lit while the time can give more than 2 - i stars.
                    SetStar(i, stars > 2 - i);
                }
            }

            UpdateCountdown(solveSeconds, stars);
            return isLost;
        }

        private void Update()
        {
            if (_blinkingStar < 0)
            {
                return;
            }

            _blinkTimer -= Time.unscaledDeltaTime;
            if (_blinkTimer <= 0f)
            {
                SetStar(_blinkingStar, false);
                _blinkingStar = -1;
                return;
            }

            SetStar(_blinkingStar, HudMath.IsBlinkOn(_blinkTimer, _loseBlinkRate));
        }

        // Seconds until the next star is lost; once every star is gone, the time spent (dimmer).
        private void UpdateCountdown(float solveSeconds, int stars)
        {
            if (_countdown == null)
            {
                return;
            }

            float next = stars >= 3 ? _goldTime : stars == 2 ? _silverTime : _bronzeTime;
            bool isOver = stars <= 0;
            float shown = isOver ? solveSeconds : Mathf.Max(0f, next - solveSeconds);
            // Countdown rounds up (0:01 until the star is really gone); the time spent rounds down.
            int seconds = isOver ? Mathf.FloorToInt(shown) : Mathf.CeilToInt(shown);
            if (seconds == _shownSeconds && isOver == _shownOver)
            {
                return;
            }

            _shownSeconds = seconds;
            _shownOver = isOver;
            _countdown.color = isOver ? _countdownOverColor : _countdownColor;
            // TMP's SetText with arguments builds the text without allocating.
            _countdown.SetText("{0}:{1:00}", seconds / 60, seconds % 60);
        }

        private void PlaceMark(int index, float seconds)
        {
            if (index >= _marks.Length || _marks[index] == null)
            {
                return;
            }

            // Whole pixels from the left end of the fill: the fill's right edge reaches the mark exactly then.
            float x = Mathf.Round((1f - Mathf.Clamp01(seconds / _barTime)) * _fillWidth);
            Vector2 markPosition = _marks[index].anchoredPosition;
            float offset = x - markPosition.x;
            markPosition.x = x;
            _marks[index].anchoredPosition = markPosition;
            if (index < _stars.Length && _stars[index] != null)
            {
                RectTransform star = _stars[index].rectTransform;
                Vector2 starPosition = star.anchoredPosition;
                starPosition.x += offset;
                star.anchoredPosition = starPosition;
            }
        }

        private void SetStar(int index, bool isLit)
        {
            if (index >= 0 && index < _stars.Length && _stars[index] != null)
            {
                _stars[index].color = isLit ? _litColor : _darkColor;
            }
        }
    }
}
