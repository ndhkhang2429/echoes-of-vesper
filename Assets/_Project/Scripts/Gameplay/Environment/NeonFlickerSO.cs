using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// How neon signs flicker (task 2.17): long calm stretches fully lit, then a short burst of quick
    /// off / on blinks, like a tube that is about to fail. Shared by every NeonFlicker of a district.
    /// </summary>
    [CreateAssetMenu(fileName = "NeonFlicker_", menuName = "EchoGame/Environment/Neon Flicker")]
    public class NeonFlickerSO : ScriptableObject
    {
        [Tooltip("Seconds a sign stays steadily lit between two bursts (random in this range).")]
        [SerializeField] private Vector2 _calmRange = new Vector2(2f, 9f);
        [Tooltip("Number of off / on blinks in one burst (x = min, y = max, both included).")]
        [SerializeField] private Vector2Int _blinksRange = new Vector2Int(1, 4);
        [Tooltip("Seconds of one 'off' or one 'on' moment inside a burst.")]
        [SerializeField] private Vector2 _blinkRange = new Vector2(0.04f, 0.12f);
        [Tooltip("Brightness while 'off' (0 = black, 1 = no change). The tube never goes fully dark.")]
        [SerializeField, Range(0f, 1f)] private float _offBrightness = 0.3f;
        [Tooltip("Frames per second of the sign's own animation (SpriteFrameAnimator).")]
        [SerializeField, Min(0.1f)] private float _framesPerSecond = 6f;

        public Vector2 CalmRange => _calmRange;
        public Vector2Int BlinksRange => _blinksRange;
        public Vector2 BlinkRange => _blinkRange;
        public float OffBrightness => _offBrightness;
        public float FramesPerSecond => _framesPerSecond;
    }
}
