using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Draws a pixel sprite at its true pixel size on an object that is scaled to set its collider
    /// (e.g. a door scaled to (1, 6), a plate to (1, 0.25)). Sits on a child "Visual" object: it undoes the
    /// parent's scale and sets the SpriteRenderer (Tiled) to the parent's size instead, so pixels stay square
    /// and the sprite repeats (or 9-slices) to fill the shape. Colliders and gameplay are untouched.
    /// Runs in the Editor too, so a door stretched in a scene shows correctly without pressing Play.
    /// Assumes the parent is not rotated (puzzle objects never are).
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer))]
    public class PixelSpriteFit : MonoBehaviour
    {
        [Tooltip("Size of the parent's shape in units at scale 1 (the graybox sprite was 1 × 1).")]
        [SerializeField] private Vector2 _baseSize = Vector2.one;

        private SpriteRenderer _renderer;
        private Vector3 _fittedScale;

        private void OnEnable()
        {
            Fit();
        }

#if UNITY_EDITOR
        // Unity forbids changing SpriteRenderer.size inside OnValidate (it prints "SendMessage cannot be
        // called during ... OnValidate"), so the fit runs right after, once the Editor is idle.
        private void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall -= DelayedFit;
            UnityEditor.EditorApplication.delayCall += DelayedFit;
        }

        private void DelayedFit()
        {
            // The object may have been deleted or the prefab closed in the meantime.
            if (this != null)
            {
                Fit();
            }
        }

        // Edit mode only: follow scale changes made in the Scene view or Inspector.
        private void Update()
        {
            if (!Application.isPlaying && transform.parent != null && transform.parent.lossyScale != _fittedScale)
            {
                Fit();
            }
        }
#endif

        private void Fit()
        {
            Transform parent = transform.parent;
            if (parent == null)
            {
                return;
            }

            if (_renderer == null)
            {
                _renderer = GetComponent<SpriteRenderer>();
            }

            Vector3 scale = parent.lossyScale;
            if (Mathf.Approximately(scale.x, 0f) || Mathf.Approximately(scale.y, 0f))
            {
                return;
            }

            _fittedScale = scale;
            // Only write what differs, so opening a scene does not mark it as changed.
            var inverse = new Vector3(1f / scale.x, 1f / scale.y, 1f);
            if (transform.localScale != inverse)
            {
                transform.localScale = inverse;
            }

            if (_renderer.drawMode != SpriteDrawMode.Tiled)
            {
                _renderer.drawMode = SpriteDrawMode.Tiled;
                _renderer.tileMode = SpriteTileMode.Continuous;
            }

            var size = new Vector2(_baseSize.x * Mathf.Abs(scale.x), _baseSize.y * Mathf.Abs(scale.y));
            if (_renderer.size != size)
            {
                _renderer.size = size;
            }
        }
    }
}
