using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// How an exit gate looks and how Wren goes through it (task 4.1c). The gate's code never changes between
    /// worlds: chapter 1 uses a shutter door that rolls up (ExitGateStyle_Vesper); a later world can use a cave
    /// mouth by making another asset with a single frame (no opening) and the same "take Wren inside".
    /// Data only, shared by every gate that uses it.
    /// </summary>
    [CreateAssetMenu(fileName = "ExitGateStyle", menuName = "EchoGame/Puzzle/Exit Gate Style")]
    public class ExitGateStyleSO : ScriptableObject
    {
        [Header("Frames")]
        [Tooltip("Closed first, fully open last. One frame = the gate never changes (e.g. a cave mouth).")]
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [Tooltip("Seconds from closed to fully open (and back).")]
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.3f;

        [Header("Opening")]
        [Tooltip("The gate opens while Wren is this close, in tiles, sideways from its centre.")]
        [SerializeField, Min(0f)] private float _openDistance = 2.5f;
        [Tooltip("...and this close up or down from the gate's root.")]
        [SerializeField, Min(0f)] private float _openHeight = 3f;
        [Tooltip("Gate Light brightness while closed, as a part of its brightness when open.")]
        [SerializeField, Range(0f, 1f)] private float _closedLight = 0.45f;

        [Header("Going in")]
        [Tooltip("True: after E, Wren walks to the centre and fades into the gate, then it closes. "
            + "The finale (3-F) never takes Wren in: the ending needs her.")]
        [SerializeField] private bool _takesWrenInside = true;
        [Tooltip("Seconds Wren takes to fade into the gate once she stands in its centre.")]
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.35f;
        [Tooltip("Seconds to wait for Wren to reach the centre before fading anyway (e.g. something in the way).")]
        [SerializeField, Min(0f)] private float _maxWalkSeconds = 0.8f;

        public int FrameCount => _frames.Length;
        public float OpenSeconds => _openSeconds;
        public float OpenDistance => _openDistance;
        public float OpenHeight => _openHeight;
        public float ClosedLight => _closedLight;
        public bool TakesWrenInside => _takesWrenInside;
        public float FadeSeconds => _fadeSeconds;
        public float MaxWalkSeconds => _maxWalkSeconds;

        /// <summary>The frame to show for an opening amount from 0 (closed) to 1 (open). Null when there are no frames.</summary>
        public Sprite FrameAt(float openAmount)
        {
            int index = ExitGateMath.FrameIndex(openAmount, _frames.Length);
            return index >= 0 ? _frames[index] : null;
        }
    }

    /// <summary>Small pure helpers of the exit gate, kept apart so EditMode tests can check them.</summary>
    public static class ExitGateMath
    {
        /// <summary>
        /// Index of the frame for an opening amount (0 closed, 1 open): closed only at 0, open only at 1,
        /// the frames in between spread evenly. -1 when there are no frames.
        /// </summary>
        public static int FrameIndex(float openAmount, int frameCount)
        {
            if (frameCount <= 0)
            {
                return -1;
            }

            if (frameCount == 1 || openAmount <= 0f)
            {
                return 0;
            }

            if (openAmount >= 1f)
            {
                return frameCount - 1;
            }

            // The in-between frames share the open range (0, 1) evenly.
            int middle = frameCount - 2;
            if (middle == 0)
            {
                return openAmount < 0.5f ? 0 : 1;
            }

            return 1 + Mathf.Min(middle - 1, Mathf.FloorToInt(openAmount * middle));
        }

        /// <summary>True when a point is inside the box that opens the gate (half width, half height around the root).</summary>
        public static bool IsNear(Vector2 gate, Vector2 point, float distance, float height)
        {
            return Mathf.Abs(point.x - gate.x) <= distance && Mathf.Abs(point.y - gate.y) <= height;
        }
    }
}
