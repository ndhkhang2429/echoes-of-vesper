using UnityEngine;
using UnityEngine.Rendering;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// One background layer that follows the camera by a fraction of its movement (task 2.2).
    /// Follow 0 = fixed in the world (moves like the level), 1 = glued to the camera (looks infinitely far).
    /// The SpriteRenderer uses Draw Mode = Tiled and is wider than the view, so the layer jumps back by
    /// one sprite width whenever the camera has moved past one repeat: the city never runs out.
    /// Purely visual: it never touches physics, so it cannot affect echo playback.
    /// It updates right before the camera renders (after every LateUpdate, including the
    /// Cinemachine brain from task 2.3), so the layer never lags one frame behind the camera.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ParallaxLayer : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Tooltip("Camera to follow. Empty = Camera.main.")]
        [SerializeField] private Camera _camera;

        [Tooltip("How much of the camera movement this layer copies. Far layers close to 1, near layers lower.")]
        [SerializeField] private Vector2 _follow = new Vector2(0.5f, 0.5f);

        [Tooltip("Repeat horizontally (needs Draw Mode = Tiled, wider than the view).")]
        [SerializeField] private bool _loopX = true;

        private Transform _cameraTransform;
        private Vector3 _layerStart;
        private Vector3 _cameraStart;
        private float _repeatWidth;

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }
            _cameraTransform = _camera.transform;

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            _repeatWidth = spriteRenderer.sprite.bounds.size.x * transform.lossyScale.x;

            _layerStart = transform.position;
            _cameraStart = _cameraTransform.position;
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera != _camera)
            {
                return;
            }

            Vector3 cameraDelta = _cameraTransform.position - _cameraStart;
            float x = _layerStart.x + cameraDelta.x * _follow.x;
            float y = _layerStart.y + cameraDelta.y * _follow.y;

            if (_loopX && _repeatWidth > 0f)
            {
                // Distance the camera has moved relative to this layer, in whole repeats.
                float drift = cameraDelta.x * (1f - _follow.x);
                x += Mathf.Floor(drift / _repeatWidth + 0.5f) * _repeatWidth;
            }

            // Snap to the pixel grid so layers do not shimmer against the tiles.
            x = Mathf.Round(x * PixelsPerUnit) / PixelsPerUnit;
            y = Mathf.Round(y * PixelsPerUnit) / PixelsPerUnit;
            transform.position = new Vector3(x, y, _layerStart.z);
        }
    }
}
