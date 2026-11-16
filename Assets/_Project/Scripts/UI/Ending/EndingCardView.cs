using TMPro;
using UnityEngine;

namespace EchoGame.UI.Ending
{
    /// <summary>
    /// The last screen of the game (task 3.8; View in MVP, EndingCardPresenter drives it): a black screen,
    /// ARC's last terminal line typed out, "THE END" and a key hint. Only draws; holds no flow.
    /// </summary>
    public class EndingCardView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _line;
        [SerializeField] private CanvasGroup _endGroup;
        [SerializeField] private GameObject _hint;

        /// <summary>Letters in the terminal line.</summary>
        public int LineLength { get; private set; }

        private void Awake()
        {
            _line.ForceMeshUpdate();
            LineLength = _line.textInfo.characterCount;
            SetBlack(0f);
            SetVisibleLetters(0);
            SetEndAlpha(0f);
            SetHint(false);
        }

        public void SetBlack(float alpha)
        {
            _group.alpha = alpha;
            _group.blocksRaycasts = alpha > 0f;
        }

        public void SetVisibleLetters(int count)
        {
            _line.maxVisibleCharacters = count;
        }

        public void SetEndAlpha(float alpha)
        {
            _endGroup.alpha = alpha;
        }

        public void SetHint(bool isShown)
        {
            if (_hint.activeSelf != isShown)
            {
                _hint.SetActive(isShown);
            }
        }
    }
}
