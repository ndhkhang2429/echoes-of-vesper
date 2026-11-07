using UnityEngine;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Plays a few sprite frames once, then hides (task 3.2: enemy explosion, bullet hit).
    /// Visual only: scaled time, so it freezes while the game is paused. Hidden until Play().
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class OneShotFlipbook : MonoBehaviour
    {
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Min(1f)] private float _framesPerSecond = 14f;

        private SpriteRenderer _renderer;
        private float _time;
        private int _shownFrame;
        private bool _isPlaying;

        /// <summary>True from Play() until the last frame has been shown.</summary>
        public bool IsPlaying => _isPlaying;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.enabled = false;
        }

        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }

            _time += Time.deltaTime;
            int frame = (int)(_time * _framesPerSecond);
            if (frame >= _frames.Length)
            {
                Stop();
                return;
            }

            if (frame != _shownFrame)
            {
                _shownFrame = frame;
                _renderer.sprite = _frames[frame];
            }
        }

        /// <summary>Starts from the first frame (restarts if already playing).</summary>
        public void Play()
        {
            if (_frames.Length == 0)
            {
                return;
            }

            _time = 0f;
            _shownFrame = 0;
            _renderer.sprite = _frames[0];
            _renderer.enabled = true;
            _isPlaying = true;
        }

        /// <summary>Hides at once.</summary>
        public void Stop()
        {
            _isPlaying = false;
            _renderer.enabled = false;
        }
    }
}
