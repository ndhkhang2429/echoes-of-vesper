using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Common
{
    /// <summary>
    /// Scales a Screen Space Overlay canvas by the same whole number the Pixel Perfect Camera
    /// uses (Upscale Render Texture + Windowbox), so one canvas unit is one game pixel and the
    /// UI's pixels line up with the game's pixels at every screen size.
    /// Put the UI inside a centred child sized to the reference resolution, so it stays inside
    /// the windowbox like the game picture does.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class PixelCanvasScaler : MonoBehaviour
    {
        [Tooltip("Must match Reference Resolution on the Pixel Perfect Camera.")]
        [SerializeField] private Vector2Int _referenceResolution = new Vector2Int(384, 216);

        private CanvasScaler _scaler;
        private int _shownWidth;
        private int _shownHeight;

        private void Awake()
        {
            _scaler = GetComponent<CanvasScaler>();
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        }

        private void OnEnable()
        {
            Apply();
        }

        // The game window can be resized at any time; checking two ints per frame is free.
        private void Update()
        {
            if (Screen.width != _shownWidth || Screen.height != _shownHeight)
            {
                Apply();
            }
        }

        /// <summary>
        /// Biggest whole zoom at which the reference resolution still fits the screen, at least 1.
        /// Same rule as the Pixel Perfect Camera, so the canvas and the game picture match.
        /// </summary>
        public static int CalculateZoom(int screenWidth, int screenHeight, Vector2Int referenceResolution)
        {
            int horizontal = screenWidth / Mathf.Max(1, referenceResolution.x);
            int vertical = screenHeight / Mathf.Max(1, referenceResolution.y);
            return Mathf.Max(1, Mathf.Min(horizontal, vertical));
        }

        private void Apply()
        {
            _shownWidth = Screen.width;
            _shownHeight = Screen.height;
            _scaler.scaleFactor = CalculateZoom(_shownWidth, _shownHeight, _referenceResolution);
        }
    }
}
