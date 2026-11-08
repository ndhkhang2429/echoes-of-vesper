using EchoGame.Gameplay.Environment;
using UnityEngine;

namespace EchoGame.Gameplay.Enemies
{
    /// <summary>
    /// Draws an enemy from its brain's public state (visual only, Update, never changes gameplay):
    /// aim frames while it holds its weapon up (looped, or played once and held), run frames while moving, idle frames otherwise; blinks red while
    /// warning; flips to the facing; can bob the sprite up and down (the drone hovers); hides the body and plays
    /// the explosion when it blows up. The bob moves only the sprite, never the hitbox.
    /// Frame-by-frame like SpriteFrameAnimator, so no Animator Controller per enemy.
    /// </summary>
    public class EnemyAnimator : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Header("References")]
        [SerializeField] private EnemyBrain _brain;
        [SerializeField] private SpriteRenderer _renderer;
        [Tooltip("Optional. Played when the enemy blows up.")]
        [SerializeField] private OneShotFlipbook _explosion;

        [Header("Frames")]
        [SerializeField] private Sprite[] _idleFrames = new Sprite[0];
        [Tooltip("Optional. Empty = idle frames.")]
        [SerializeField] private Sprite[] _moveFrames = new Sprite[0];
        [Tooltip("Optional. Shown while aiming (cop). Empty = idle frames.")]
        [SerializeField] private Sprite[] _alertFrames = new Sprite[0];
        [Tooltip("Tick to play the alert frames once and hold the last one (the egg turret opens its shell).")]
        [SerializeField] private bool _alertFramesPlayOnce;
        [SerializeField, Min(0f)] private float _framesPerSecond = 10f;
        [Tooltip("Speed of the alert frames. 0 = same as Frames Per Second.")]
        [SerializeField, Min(0f)] private float _alertFramesPerSecond;
        [Tooltip("Tick if the source art looks to the left (Warped City drone and cop do).")]
        [SerializeField] private bool _spriteFacesLeft = true;

        [Header("Alert")]
        [SerializeField] private Color _alertColor = new Color(1f, 0.3f, 0.3f, 1f);
        [Tooltip("Red blinks per second while warning.")]
        [SerializeField, Min(0f)] private float _alertBlinksPerSecond = 8f;

        [Header("Hover")]
        [Tooltip("Up-and-down bob of the sprite, in units (1 px = 0.0625). 0 = off. Stops during a dive.")]
        [SerializeField, Min(0f)] private float _bobAmplitude;
        [Tooltip("Bobs per second.")]
        [SerializeField, Min(0f)] private float _bobPerSecond = 1.2f;

        private float _time;
        private float _aimTime;
        private Sprite _shownSprite;
        private Transform _visual;
        private Vector3 _visualHome;

        private void Awake()
        {
            if (_renderer != null)
            {
                _visual = _renderer.transform;
                _visualHome = _visual.localPosition;
            }
        }

        private void OnEnable()
        {
            if (_brain == null || _renderer == null)
            {
                Debug.LogError($"{name}: {nameof(EnemyAnimator)} needs the Brain and a Sprite Renderer.", this);
                enabled = false;
                return;
            }

            _brain.OnExploded += HandleExploded;
            _brain.OnRestored += HandleRestored;
        }

        private void OnDisable()
        {
            if (_brain == null)
            {
                return;
            }

            _brain.OnExploded -= HandleExploded;
            _brain.OnRestored -= HandleRestored;
        }

        private void Update()
        {
            if (_brain.IsDestroyed)
            {
                _renderer.enabled = false;
                return;
            }

            _renderer.enabled = true;
            _time += Time.deltaTime;

            _aimTime = _brain.IsAiming ? _aimTime + Time.deltaTime : 0f;
            Sprite[] frames = PickFrames();
            if (frames.Length > 0)
            {
                int frame = PickFrameIndex(frames);
                if (frames[frame] != _shownSprite)
                {
                    _shownSprite = frames[frame];
                    _renderer.sprite = _shownSprite;
                }
            }

            _renderer.flipX = _spriteFacesLeft ? _brain.Facing > 0 : _brain.Facing < 0;

            bool isRed = _brain.IsAlerted && (int)(_time * _alertBlinksPerSecond * 2f) % 2 == 0;
            _renderer.color = isRed ? _alertColor : Color.white;

            UpdateBob();
        }

        // Whole pixels only, so the hovering sprite never blurs between pixels.
        private void UpdateBob()
        {
            if (_bobAmplitude <= 0f || _visual == _brain.transform)
            {
                return;
            }

            float offset = 0f;
            if (_brain.CurrentStateId != EnemyStateId.Dive)
            {
                offset = Mathf.Sin(_time * _bobPerSecond * Mathf.PI * 2f) * _bobAmplitude;
                offset = Mathf.Round(offset * PixelsPerUnit) / PixelsPerUnit;
            }

            _visual.localPosition = _visualHome + new Vector3(0f, offset, 0f);
        }

        private int PickFrameIndex(Sprite[] frames)
        {
            if (frames != _alertFrames)
            {
                return (int)(_time * _framesPerSecond) % frames.Length;
            }

            float fps = _alertFramesPerSecond > 0f ? _alertFramesPerSecond : _framesPerSecond;
            int frame = (int)(_aimTime * fps);
            return _alertFramesPlayOnce ? Mathf.Min(frame, frames.Length - 1) : frame % frames.Length;
        }

        private Sprite[] PickFrames()
        {
            if (_brain.IsAiming && _alertFrames.Length > 0)
            {
                return _alertFrames;
            }

            if (_brain.IsMoving && _moveFrames.Length > 0)
            {
                return _moveFrames;
            }

            return _idleFrames;
        }

        private void HandleExploded()
        {
            if (_explosion != null)
            {
                _explosion.Play();
            }
        }

        private void HandleRestored()
        {
            if (_explosion != null)
            {
                _explosion.Stop();
            }
        }
    }
}
