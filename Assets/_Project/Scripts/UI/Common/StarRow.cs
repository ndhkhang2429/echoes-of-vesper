using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Common
{
    /// <summary>
    /// Three small star images (task 4.4b): the first N lit, the rest dim. Used on the results screen and in
    /// the level select rows. Only changes colours, so it never allocates.
    /// </summary>
    public class StarRow : MonoBehaviour
    {
        [Tooltip("Left to right. Usually 3.")]
        [SerializeField] private Image[] _stars = new Image[0];
        [SerializeField] private Color _litColor = new Color32(255, 214, 92, 255);
        [SerializeField] private Color _dimColor = new Color32(52, 58, 92, 255);

        public int Count => _stars.Length;

        /// <summary>The star's rect, e.g. to scale it for a pop; null when out of range.</summary>
        public RectTransform GetStar(int index)
        {
            return index >= 0 && index < _stars.Length && _stars[index] != null ? _stars[index].rectTransform : null;
        }

        /// <summary>Lights the first <paramref name="litCount"/> stars and dims the others.</summary>
        public void Show(int litCount)
        {
            for (int i = 0; i < _stars.Length; i++)
            {
                if (_stars[i] != null)
                {
                    _stars[i].color = i < litCount ? _litColor : _dimColor;
                }
            }
        }

        public void SetVisible(bool isVisible)
        {
            if (gameObject.activeSelf != isVisible)
            {
                gameObject.SetActive(isVisible);
            }
        }
    }
}
