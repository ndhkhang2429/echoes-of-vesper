using System;
using EchoGame.UI.Common;
using EchoGame.UI.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Results
{
    /// <summary>
    /// The results panel (View in MVP): level name, echoes used against par, best, Memory Fragment, and the
    /// Next Level / Replay / Main Menu rows. Only shows what ResultsPresenter gives it and reports presses.
    /// Hides the Next Level row on the last level and moves the other rows up so there is no gap.
    /// The stars (task 4.4b) light up one after another, on unscaled time, after the panel appears.
    /// </summary>
    public class ResultsView : MonoBehaviour
    {
        private const string NotFoundText = "NOT FOUND";

        [Header("Screen")]
        [Tooltip("Dims the level behind the panel; echoes keep replaying behind it.")]
        [SerializeField] private CanvasGroup _backdrop;
        [SerializeField] private MenuScreen _screen;

        [Header("Text")]
        [SerializeField] private TMP_Text _levelName;
        [SerializeField] private TMP_Text _areaName;
        [Tooltip("Hidden with its value on a level without echoes.")]
        [SerializeField] private TMP_Text _echoesLabel;
        [SerializeField] private TMP_Text _echoesValue;
        [SerializeField] private TMP_Text _parTag;
        [Tooltip("Hidden with its value on a level without echoes.")]
        [SerializeField] private TMP_Text _bestLabel;
        [SerializeField] private TMP_Text _bestValue;
        [SerializeField] private TMP_Text _bestTag;
        [SerializeField] private TMP_Text _fragmentLabel;
        [SerializeField] private TMP_Text _fragmentValue;

        [Header("Stars (task 4.4b)")]
        [Tooltip("Optional. Three stars under the level name.")]
        [SerializeField] private StarRow _stars;
        [SerializeField] private TMP_Text _timeValue;
        [Tooltip("NEW BEST, or the best time.")]
        [SerializeField] private TMP_Text _timeTag;
        [Tooltip("Optional. The times for 3, 2 and 1 stars.")]
        [SerializeField] private TMP_Text _goalsValue;
        [Tooltip("Seconds after the panel appears before the first star lights up.")]
        [SerializeField, Min(0f)] private float _starDelay = 0.7f;
        [Tooltip("Seconds between one star lighting up and the next.")]
        [SerializeField, Min(0f)] private float _starStep = 0.65f;
        [Tooltip("A star lights up this many times bigger, then shrinks back.")]
        [SerializeField, Min(1f)] private float _starPopScale = 2f;
        [Tooltip("Seconds the pop takes to shrink back.")]
        [SerializeField, Min(0.01f)] private float _starPopTime = 0.25f;

        [Header("Rows (top to bottom)")]
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _mainMenuButton;

        [Header("Colours")]
        [Tooltip("Under / on par, new best, fragment found.")]
        [SerializeField] private Color _goodColor = Color.cyan;
        [Tooltip("Over par, fragment not found.")]
        [SerializeField] private Color _plainColor = Color.gray;

        private RectTransform[] _rowRects;
        private float[] _rowSlots;
        // Where the fragment line was built, and where it moves up to when the echo lines are hidden.
        private float _fragmentY;
        private float _echoesY;
        private bool _isReady;
        private int _starsToShow;
        private int _starsShown;
        private float _starTimer;
        private float _popTimer;

        public event Action NextPressed;
        public event Action ReplayPressed;
        public event Action MainMenuPressed;

        /// <summary>Raised as each earned star lights up: 0 for the first, 2 for the third. The presenter plays its sound.</summary>
        public event Action<int> StarLit;

        public bool IsShown => _screen != null && _screen.IsShown;

        private void Awake()
        {
            if (_backdrop == null || _screen == null || _nextButton == null || _replayButton == null || _mainMenuButton == null)
            {
                Debug.LogError($"{nameof(ResultsView)} needs the Backdrop, Screen and the three row buttons.", this);
                return;
            }

            _nextButton.onClick.AddListener(HandleNextClicked);
            _replayButton.onClick.AddListener(HandleReplayClicked);
            _mainMenuButton.onClick.AddListener(HandleMainMenuClicked);

            // The rows' places as built; a hidden row hands its place to the rows below it.
            _rowRects = new[]
            {
                (RectTransform)_nextButton.transform,
                (RectTransform)_replayButton.transform,
                (RectTransform)_mainMenuButton.transform,
            };
            _rowSlots = new float[_rowRects.Length];
            for (int i = 0; i < _rowRects.Length; i++)
            {
                _rowSlots[i] = _rowRects[i].anchoredPosition.y;
            }

            if (_fragmentLabel != null && _echoesValue != null)
            {
                _fragmentY = _fragmentLabel.rectTransform.anchoredPosition.y;
                _echoesY = _echoesValue.rectTransform.anchoredPosition.y;
            }

            SetBackdrop(false);
            _isReady = true;
        }

        public void Show(in ResultsInfo info)
        {
            if (!_isReady)
            {
                return;
            }

            SetText(_levelName, info.LevelName);
            SetText(_areaName, info.AreaName);

            ShowEchoLines(info);

            SetText(_fragmentLabel, info.HasFragment ? "FRAGMENT" : string.Empty);
            if (info.HasFragment)
            {
                SetText(_fragmentValue, info.IsFragmentFound ? info.FragmentTitle : NotFoundText,
                    info.IsFragmentFound ? _goodColor : _plainColor);
            }
            else
            {
                SetText(_fragmentValue, string.Empty);
            }

            ShowTime(info);
            LayOutRows(info.HasNextLevel);
            SetBackdrop(true);
            Button first = info.HasNextLevel ? _nextButton : _replayButton;
            _screen.Show(first.GetComponent<MenuRow>());
        }

        /// <summary>Call every frame while shown, with unscaled time: lights the stars one by one.</summary>
        public void Tick(float deltaTime)
        {
            if (!_isReady || _stars == null)
            {
                return;
            }

            UpdatePop(deltaTime);
            if (_starsShown >= _starsToShow)
            {
                return;
            }

            _starTimer -= deltaTime;
            if (_starTimer <= 0f)
            {
                _starsShown++;
                _stars.Show(_starsShown);
                _starTimer = _starStep;
                _popTimer = _starPopTime;
                StarLit?.Invoke(_starsShown - 1);
            }
        }

        public void Hide()
        {
            if (!_isReady)
            {
                return;
            }

            _screen.Hide();
            SetBackdrop(false);
        }

        /// <summary>Keeps the panel visible but stops clicks and keys, e.g. while the next scene loads.</summary>
        public void Lock()
        {
            if (_isReady)
            {
                _screen.Lock();
            }
        }

        /// <summary>Call every frame while shown, so the keyboard always has a row to move from.</summary>
        public void KeepSelection()
        {
            if (_isReady)
            {
                _screen.KeepSelection();
            }
        }

        // A level without echoes (1-1) has nothing to compare with par: hide both echo lines
        // and move the fragment line up into their place.
        private void ShowEchoLines(in ResultsInfo info)
        {
            SetActive(_echoesLabel, info.UsesEchoes);
            SetActive(_echoesValue, info.UsesEchoes);
            SetActive(_parTag, info.UsesEchoes);
            SetActive(_bestLabel, info.UsesEchoes);
            SetActive(_bestValue, info.UsesEchoes);
            SetActive(_bestTag, info.UsesEchoes);
            float fragmentY = info.UsesEchoes ? _fragmentY : _echoesY;
            SetY(_fragmentLabel, fragmentY);
            SetY(_fragmentValue, fragmentY);
            if (!info.UsesEchoes)
            {
                return;
            }

            ParResult par = ResultsMath.CompareToPar(info.Echoes, info.Par);
            SetText(_echoesValue, ResultsMath.FormatEchoes(info.Echoes, info.Par));
            SetText(_parTag, ResultsMath.ParLabel(par), par == ParResult.Over ? _plainColor : _goodColor);

            SetText(_bestValue, info.BestEchoes.ToString());
            SetText(_bestTag, info.IsNewBest ? "NEW BEST" : string.Empty, _goodColor);
        }

        private void ShowTime(in ResultsInfo info)
        {
            SetText(_timeValue, ResultsMath.FormatTime(info.Time));
            // NEW BEST when an older time was beaten; the older best when it was not; nothing on the first clear.
            string tag = info.IsNewBestTime ? "NEW BEST"
                : info.BestTime > 0f && info.BestTime < info.Time ? "BEST " + ResultsMath.FormatTime(info.BestTime)
                : string.Empty;
            SetText(_timeTag, tag, info.IsNewBestTime ? _goodColor : _plainColor);
            SetText(_goalsValue, ResultsMath.FormatGoals(info.GoldTime, info.SilverTime, info.BronzeTime));
            if (_stars != null)
            {
                _starsToShow = info.Stars;
                _starsShown = 0;
                _starTimer = _starDelay;
                _popTimer = 0f;
                _stars.Show(0);
                for (int i = 0; i < _stars.Count; i++)
                {
                    SetStarScale(i, 1f);
                }
            }
        }

        // The newest lit star starts big and eases back to its size: the "weight" of the ting.
        private void UpdatePop(float deltaTime)
        {
            if (_popTimer <= 0f)
            {
                return;
            }

            _popTimer = Mathf.Max(0f, _popTimer - deltaTime);
            float t = 1f - _popTimer / _starPopTime;
            // Ease out: fast at first, settling at the end.
            float eased = 1f - (1f - t) * (1f - t);
            SetStarScale(_starsShown - 1, Mathf.Lerp(_starPopScale, 1f, eased));
        }

        private void SetStarScale(int index, float scale)
        {
            RectTransform star = _stars.GetStar(index);
            if (star != null)
            {
                star.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private static void SetActive(TMP_Text text, bool isActive)
        {
            if (text != null)
            {
                text.gameObject.SetActive(isActive);
            }
        }

        private static void SetY(TMP_Text text, float y)
        {
            if (text == null)
            {
                return;
            }

            Vector2 position = text.rectTransform.anchoredPosition;
            position.y = y;
            text.rectTransform.anchoredPosition = position;
        }

        // Shown once per completed level, so the small setup work here is fine.
        private void LayOutRows(bool hasNext)
        {
            _nextButton.gameObject.SetActive(hasNext);
            Selectable previous = null;
            int slot = 0;
            for (int i = 0; i < _rowRects.Length; i++)
            {
                RectTransform rect = _rowRects[i];
                if (!rect.gameObject.activeSelf)
                {
                    continue;
                }

                Vector2 position = rect.anchoredPosition;
                position.y = _rowSlots[slot++];
                rect.anchoredPosition = position;

                var selectable = rect.GetComponent<Selectable>();
                Navigation navigation = selectable.navigation;
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnUp = previous;
                navigation.selectOnDown = null;
                navigation.selectOnLeft = null;
                navigation.selectOnRight = null;
                selectable.navigation = navigation;

                if (previous != null)
                {
                    Navigation above = previous.navigation;
                    above.selectOnDown = selectable;
                    previous.navigation = above;
                }

                previous = selectable;
            }
        }

        private void SetBackdrop(bool isVisible)
        {
            _backdrop.alpha = isVisible ? 1f : 0f;
            _backdrop.blocksRaycasts = isVisible;
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }

        private static void SetText(TMP_Text text, string value, Color color)
        {
            if (text != null)
            {
                text.text = value;
                text.color = color;
            }
        }

        private void HandleNextClicked()
        {
            NextPressed?.Invoke();
        }

        private void HandleReplayClicked()
        {
            ReplayPressed?.Invoke();
        }

        private void HandleMainMenuClicked()
        {
            MainMenuPressed?.Invoke();
        }
    }
}
