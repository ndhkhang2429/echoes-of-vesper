using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Optional pickup holding one page of Iris's journal (GDD 6, 02_Story 9). Wren walks into it and it is
    /// saved at once, then EVT_FragmentCollected tells the journal. Echoes pass through it: the layer Pickup
    /// only touches Player, and the collect check filters by layer too.
    /// Never part of the tick logic: it moves nothing, blocks nothing and is not reset by a new run,
    /// so it cannot make echoes drift. A fragment found on an earlier visit shows as a faint outline.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MemoryFragment : MonoBehaviour
    {
        private const float PixelsPerUnit = 16f;

        [Header("Content")]
        [SerializeField] private MemoryFragmentSO _fragment;

        [Header("Who can collect")]
        [Tooltip("Layers that pick it up: Player only, never Echo.")]
        [SerializeField] private LayerMask _collectedBy;

        [Header("Broadcasting on")]
        [SerializeField] private FragmentEventChannelSO _fragmentCollected;

        [Header("Visuals")]
        [Tooltip("Child that bobs up and down (holds the sprite and the glow).")]
        [SerializeField] private Transform _visual;
        [SerializeField] private SpriteRenderer _sprite;
        [Tooltip("Shimmer frames, played in a loop. Frame 0 is the resting shard.")]
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Min(1f)] private float _framesPerSecond = 8f;
        [Tooltip("How far it bobs up and down, in game pixels.")]
        [SerializeField, Min(0)] private int _bobPixels = 2;
        [Tooltip("Seconds for one bob up and down.")]
        [SerializeField, Min(0.1f)] private float _bobPeriod = 2f;
        [Tooltip("Optional Light 2D (child Glow). Off once collected.")]
        [SerializeField] private Behaviour _glow;
        [Tooltip("Optional looping particles around it (child Motes).")]
        [SerializeField] private ParticleSystem _motes;
        [Tooltip("Optional one-shot particles when collected (child Burst).")]
        [SerializeField] private ParticleSystem _burst;
        [Tooltip("Sprite alpha of a fragment already found on an earlier visit.")]
        [SerializeField, Range(0f, 1f)] private float _foundAlpha = 0.3f;

        [Header("Audio")]
        [Tooltip("Optional. Played where it is collected.")]
        [SerializeField] private AudioCueSO _collectCue;

        private Collider2D _trigger;
        private ISaveService _save;
        private IAudioService _audio;
        private float _visualBaseY;
        private int _shownFrame = -1;
        private int _shownBob = int.MinValue;
        private bool _isCollected;

        public MemoryFragmentSO Fragment => _fragment;
        public bool IsCollected => _isCollected;

        private void Awake()
        {
            _trigger = GetComponent<Collider2D>();
            if (!_trigger.isTrigger)
            {
                Debug.LogWarning($"{name}: the fragment's collider should be a trigger.", this);
            }

            if (_fragment == null)
            {
                Debug.LogWarning($"{name}: {nameof(MemoryFragment)} has no Fragment; it cannot be collected.", this);
            }

            if (_visual != null)
            {
                _visualBaseY = _visual.localPosition.y;
            }
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Start()
        {
            // Both optional: missing when Play From Boot is off, then nothing is saved and it is silent.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
            if (_save != null && _fragment != null && _save.Data.HasFragment(_fragment.Id))
            {
                ShowAlreadyFound();
            }
        }

        // Scaled time on purpose: the fragment freezes with the rest of the level while paused.
        private void Update()
        {
            if (_isCollected || _sprite == null)
            {
                return;
            }

            float time = Time.time;
            if (_frames.Length > 0)
            {
                int frame = Mathf.FloorToInt(time * _framesPerSecond) % _frames.Length;
                if (frame != _shownFrame)
                {
                    _shownFrame = frame;
                    _sprite.sprite = _frames[frame];
                }
            }

            if (_visual != null)
            {
                // Whole game pixels only, so the sprite never sits between two screen pixels.
                int bob = Mathf.RoundToInt(Mathf.Sin(time * 2f * Mathf.PI / _bobPeriod) * _bobPixels);
                if (bob != _shownBob)
                {
                    _shownBob = bob;
                    Vector3 position = _visual.localPosition;
                    position.y = _visualBaseY + bob / PixelsPerUnit;
                    _visual.localPosition = position;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isCollected || _fragment == null || (_collectedBy.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            Collect();
        }

        private void Collect()
        {
            _isCollected = true;
            // Saved right away (one small file write), so quitting the level does not lose the page.
            if (_save != null && _save.Data.AddFragment(_fragment.Id))
            {
                _save.Save();
            }

            if (_fragmentCollected != null)
            {
                _fragmentCollected.Raise(_fragment);
            }

            if (_audio != null && _collectCue != null)
            {
                _audio.PlayAt(_collectCue, transform.position);
            }

            if (_sprite != null)
            {
                _sprite.enabled = false;
            }

            SetGlow(false);
            if (_motes != null)
            {
                _motes.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }

            if (_burst != null)
            {
                _burst.Play(true);
            }
        }

        // Found on an earlier visit: a faint, still outline that cannot be collected again.
        private void ShowAlreadyFound()
        {
            _isCollected = true;
            _trigger.enabled = false;
            if (_sprite != null)
            {
                if (_frames.Length > 0)
                {
                    _sprite.sprite = _frames[0];
                }

                Color color = _sprite.color;
                color.a = _foundAlpha;
                _sprite.color = color;
            }

            SetGlow(false);
            if (_motes != null)
            {
                _motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void SetGlow(bool isOn)
        {
            if (_glow != null)
            {
                _glow.enabled = isOn;
            }
        }
    }
}
