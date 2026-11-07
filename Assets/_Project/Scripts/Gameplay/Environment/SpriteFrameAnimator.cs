using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Loops a few sprite frames on a SpriteRenderer (task 2.17: animated neon signs). Lighter than an
    /// Animator + clip per sign, and allocation-free. Scaled time, so it freezes while the game is paused.
    /// Starts on a random frame so two copies of the same sign are not in step.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFrameAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [Tooltip("Frames per second (the prefab builder copies it from the Neon Flicker settings).")]
        [SerializeField, Min(0f)] private float _framesPerSecond = 6f;

        private SpriteRenderer _renderer;
        private float _time;
        private int _shownFrame = -1;

        public void SetFrames(Sprite[] frames, float framesPerSecond)
        {
            _frames = frames;
            _framesPerSecond = framesPerSecond;
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (_frames.Length > 0 && _framesPerSecond > 0f)
            {
                _time = (Mathf.Abs(GetInstanceID()) % _frames.Length) / _framesPerSecond;
            }
        }

        private void Update()
        {
            if (_frames.Length < 2 || _framesPerSecond <= 0f)
            {
                return;
            }

            _time += Time.deltaTime;
            int frame = (int)(_time * _framesPerSecond) % _frames.Length;
            if (frame != _shownFrame)
            {
                _shownFrame = frame;
                _renderer.sprite = _frames[frame];
            }
        }
    }
}
