using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>
    /// Where a character's head is in every animation frame (task 4.4d), so hats and scarves follow it. Made by
    /// EchoGame → Wardrobe → Build Accessories, which finds the head itself (HeadFinder); a frame that looks wrong
    /// can be fixed by hand here and marked Locked, so the next build keeps it.
    /// One entry per frame, listing the frame in every colour set (same shape, other colours), so the pose is found
    /// whatever colours are worn. Read by CharacterOutfit (in game) and WardrobeMenu (preview) when the frame changes.
    /// </summary>
    [CreateAssetMenu(fileName = "AccessoryAnchors_", menuName = "EchoGame/Wardrobe/Accessory Anchors")]
    public class AccessoryAnchorsSO : ScriptableObject
    {
        [Serializable]
        public struct Frame
        {
            [Tooltip("The frame, first the original, then its copy in each colour set.")]
            public Sprite[] Sprites;
            [Tooltip("Corner of the head (the Socket) in pixels from the sprite's pivot (Wren: between the feet).")]
            public Vector2 Socket;
            [Tooltip("Quarter turns counter-clockwise: 0 upright, 1 = 90°, 2 = upside down, 3 = 270°.")]
            [Range(0, 3)] public int QuarterTurns;
            [Tooltip("Hide the accessories on this frame.")]
            public bool Hidden;
            [Tooltip("Keep this frame as it is when the anchors are built again (after a fix by hand).")]
            public bool Locked;
            [Tooltip("Builder only: how many head pixels matched, out of the template's.")]
            public int Score;
        }

        [SerializeField, Min(1f)] private float _pixelsPerUnit = 16f;
        [Tooltip("Template pixels; the score of each frame is out of this.")]
        [SerializeField] private int _templateSize;
        [SerializeField] private Frame[] _frames = new Frame[0];

        // Built on first use; holds Sprite keys only, so a lookup never allocates.
        [NonSerialized] private Dictionary<Sprite, int> _lookup;

        public float PixelsPerUnit => _pixelsPerUnit;
        public int TemplateSize => _templateSize;
        public int Count => _frames.Length;

        public Frame Get(int index)
        {
            return _frames[index];
        }

        /// <summary>
        /// The Socket's local position and rotation for <paramref name="sprite"/>. False for an unknown or hidden frame
        /// (then the accessories hide).
        /// </summary>
        public bool TryGetPose(Sprite sprite, out Vector3 localPosition, out Quaternion localRotation)
        {
            if (sprite != null)
            {
                if (_lookup == null)
                {
                    BuildLookup();
                }

                if (_lookup.TryGetValue(sprite, out int index) && !_frames[index].Hidden)
                {
                    Frame frame = _frames[index];
                    localPosition = new Vector3(frame.Socket.x / _pixelsPerUnit, frame.Socket.y / _pixelsPerUnit, 0f);
                    localRotation = Quaternion.Euler(0f, 0f, 90f * frame.QuarterTurns);
                    return true;
                }
            }

            localPosition = Vector3.zero;
            localRotation = Quaternion.identity;
            return false;
        }

        private void BuildLookup()
        {
            _lookup = new Dictionary<Sprite, int>(_frames.Length * 8);
            for (int i = 0; i < _frames.Length; i++)
            {
                Sprite[] sprites = _frames[i].Sprites;
                if (sprites == null)
                {
                    continue;
                }

                for (int s = 0; s < sprites.Length; s++)
                {
                    if (sprites[s] != null && !_lookup.ContainsKey(sprites[s]))
                    {
                        _lookup.Add(sprites[s], i);
                    }
                }
            }
        }

        // Domain reload is off: forget the lookup whenever the asset changes or is loaded again.
        private void OnEnable()
        {
            _lookup = null;
        }

        private void OnValidate()
        {
            _lookup = null;
        }

#if UNITY_EDITOR
        public void EditorSetFrames(float pixelsPerUnit, int templateSize, Frame[] frames)
        {
            _pixelsPerUnit = pixelsPerUnit;
            _templateSize = templateSize;
            _frames = frames;
            _lookup = null;
        }
#endif
    }
}
