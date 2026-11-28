using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Common
{
    /// <summary>
    /// Scales a Screen Space Overlay canvas by the same zoom the Pixel Perfect Camera uses, so one
    /// canvas unit is one game pixel and the UI lines up with the game picture at every screen size.
    /// Fill Screen on (default, from task 5.1): biggest zoom that fits, may be fractional, matching
    /// Crop Frame = Stretch Fill (2560 x 1440 fills the screen at 6.67x instead of a 6x box).
    /// Fill Screen off: whole-number zoom, matching Crop Frame = Windowbox.
    /// Put the UI inside a centred child sized to the reference resolution, so it stays inside
    /// the game picture.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class PixelCanvasScaler : MonoBehaviour
    {
        [Tooltip("Must match Reference Resolution on the Pixel Perfect Camera.")]
        [SerializeField] private Vector2Int _referenceResolution = new Vector2Int(384, 216);

        [Tooltip("On: fractional zoom to fill the screen (Pixel Perfect Camera Crop Frame = Stretch Fill). " +
                 "Off: whole-number zoom (Crop Frame = Windowbox).")]
        [SerializeField] private bool _fillScreen = true;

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

        /// <summary>
        /// Biggest zoom, fractional allowed, at which the reference resolution still fits the
        /// screen (keeps aspect ratio), at least 1. Same rule as Crop Frame = Stretch Fill.
        /// </summary>
        public static float CalculateFillScale(int screenWidth, int screenHeight, Vector2Int referenceResolution)
        {
            float horizontal = screenWidth / (float)Mathf.Max(1, referenceResolution.x);
            float vertical = screenHeight / (float)Mathf.Max(1, referenceResolution.y);
            return Mathf.Max(1f, Mathf.Min(horizontal, vertical));
        }

        private void Apply()
        {
            _shownWidth = Screen.width;
            _shownHeight = Screen.height;
            _scaler.scaleFactor = _fillScreen
                ? CalculateFillScale(_shownWidth, _shownHeight, _referenceResolution)
                : CalculateZoom(_shownWidth, _shownHeight, _referenceResolution);
        }
    }
}
