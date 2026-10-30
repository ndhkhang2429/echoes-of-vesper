using System;
using UnityEngine;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// Slowly drifts the main menu's city layers sideways, each at its own speed (a parallax that needs no
    /// camera). Each layer is a horizontally tiled UI Image one tile wider than the frame, moved in whole
    /// pixels and wrapped every tile, so it loops forever without a seam. Runs on unscaled time.
    /// </summary>
    public class MenuBackdrop : MonoBehaviour
    {
        [Serializable]
        private class Layer
        {
            public RectTransform Rect;
            [Tooltip("Game pixels per second, to the left.")]
            public float Speed = 2f;
            [Tooltip("Width of one tile of the layer's sprite, in game pixels.")]
            public float TileWidth = 1f;
        }

        [SerializeField] private Layer[] _layers = new Layer[0];

        private int[] _shownOffsets;

        private void Awake()
        {
            _shownOffsets = new int[_layers.Length];
            for (int i = 0; i < _shownOffsets.Length; i++)
            {
                _shownOffsets[i] = int.MinValue;
            }
        }

        private void Update()
        {
            float time = Time.unscaledTime;
            for (int i = 0; i < _layers.Length; i++)
            {
                Layer layer = _layers[i];
                if (layer.Rect == null || layer.TileWidth < 1f)
                {
                    continue;
                }

                int offset = -Mathf.FloorToInt(Mathf.Repeat(time * layer.Speed, layer.TileWidth));
                if (offset == _shownOffsets[i])
                {
                    continue;
                }

                _shownOffsets[i] = offset;
                Vector2 position = layer.Rect.anchoredPosition;
                position.x = offset;
                layer.Rect.anchoredPosition = position;
            }
        }
    }
}
