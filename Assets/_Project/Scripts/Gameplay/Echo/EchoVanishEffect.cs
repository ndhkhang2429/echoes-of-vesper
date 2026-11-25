using EchoGame.Gameplay.Wardrobe;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Plays the dissolve when an echo vanishes on a hazard, is replaced (FIFO) or is removed (Q / R)
    /// (GDD 4.3, 4.5). The echo itself still hides on the exact tick, so gameplay is unchanged;
    /// a visual-only copy (a "ghost") takes the echo's last pose and dissolves in its place.
    /// Ghosts are created once in Awake and reused, so nothing is allocated while playing.
    /// Task 4.4d: each ghost also has an accessory rig (Accessories/Socket/Head, Neck, the same shape as the echo's),
    /// so a hat or a scarf dissolves with the echo instead of popping away.
    /// </summary>
    [RequireComponent(typeof(EchoManager))]
    public class EchoVanishEffect : MonoBehaviour
    {
        private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

        [Tooltip("Seconds from whole to fully gone.")]
        [SerializeField, Min(0.05f)] private float _duration = 0.4f;
        [Tooltip("Ghosts that can dissolve at the same time. R removes every echo at once, so use at least the level's max echoes.")]
        [SerializeField, Min(1)] private int _poolSize = 4;

        private EchoManager _echoManager;
        private SpriteRenderer[] _ghosts;
        private Transform[] _ghostAccessories;
        private Transform[] _ghostSockets;
        private SpriteRenderer[] _ghostHeads;
        private SpriteRenderer[] _ghostNecks;
        private bool[] _hasAccessories;
        private float[] _elapsed;
        private MaterialPropertyBlock _block;

        private void Awake()
        {
            _echoManager = GetComponent<EchoManager>();
            _block = new MaterialPropertyBlock();
            _ghosts = new SpriteRenderer[_poolSize];
            _elapsed = new float[_poolSize];
            _ghostAccessories = new Transform[_poolSize];
            _ghostSockets = new Transform[_poolSize];
            _ghostHeads = new SpriteRenderer[_poolSize];
            _ghostNecks = new SpriteRenderer[_poolSize];
            _hasAccessories = new bool[_poolSize];

            for (int i = 0; i < _poolSize; i++)
            {
                var ghostObject = new GameObject($"EchoGhost_{i:00}");
                ghostObject.transform.SetParent(transform, false);
                ghostObject.SetActive(false);
                _ghosts[i] = ghostObject.AddComponent<SpriteRenderer>();

                _ghostAccessories[i] = CreateChild("Accessories", ghostObject.transform);
                _ghostSockets[i] = CreateChild("Socket", _ghostAccessories[i]);
                _ghostHeads[i] = CreateChild("Head", _ghostSockets[i]).gameObject.AddComponent<SpriteRenderer>();
                _ghostNecks[i] = CreateChild("Neck", _ghostSockets[i]).gameObject.AddComponent<SpriteRenderer>();
                _ghostAccessories[i].gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _echoManager.OnEchoVanished += Play;
            _echoManager.OnEchoRemoved += Play;
        }

        private void OnDisable()
        {
            _echoManager.OnEchoVanished -= Play;
            _echoManager.OnEchoRemoved -= Play;

            for (int i = 0; i < _ghosts.Length; i++)
            {
                _ghosts[i].gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            for (int i = 0; i < _ghosts.Length; i++)
            {
                SpriteRenderer ghost = _ghosts[i];
                if (!ghost.gameObject.activeSelf)
                {
                    continue;
                }

                _elapsed[i] += Time.deltaTime;
                float progress = _elapsed[i] / _duration;
                if (progress >= 1f)
                {
                    ghost.gameObject.SetActive(false);
                    continue;
                }

                SetDissolve(ghost, progress);
                if (_hasAccessories[i])
                {
                    SetDissolve(_ghostHeads[i], progress);
                    SetDissolve(_ghostNecks[i], progress);
                }
            }
        }

        /// <summary>Copies the echo's current look onto a free ghost and starts dissolving it.</summary>
        private void Play(EchoController echo)
        {
            SpriteRenderer source = echo.Renderer;
            if (source == null || source.sprite == null)
            {
                return;
            }

            int index = PickGhost();
            SpriteRenderer ghost = _ghosts[index];
            Transform from = source.transform;
            // Ghosts sit under LevelRig (scale 1), so the world scale can be used as local scale.
            ghost.transform.SetPositionAndRotation(from.position, from.rotation);
            ghost.transform.localScale = from.lossyScale;
            ghost.sprite = source.sprite;
            ghost.flipX = source.flipX;
            ghost.color = source.color;
            ghost.sharedMaterial = source.sharedMaterial;
            ghost.sortingLayerID = source.sortingLayerID;
            ghost.sortingOrder = source.sortingOrder;

            CharacterOutfit outfit = echo.Outfit;
            _hasAccessories[index] = outfit != null
                && outfit.CopyAccessoriesTo(_ghostAccessories[index], _ghostSockets[index], _ghostHeads[index], _ghostNecks[index]);
            if (outfit == null)
            {
                _ghostAccessories[index].gameObject.SetActive(false);
            }

            _elapsed[index] = 0f;
            SetDissolve(ghost, 0f);
            if (_hasAccessories[index])
            {
                SetDissolve(_ghostHeads[index], 0f);
                SetDissolve(_ghostNecks[index], 0f);
            }
            ghost.gameObject.SetActive(true);
        }

        /// <summary>A hidden ghost, or the one closest to finishing when all are busy.</summary>
        private int PickGhost()
        {
            int oldest = 0;
            for (int i = 0; i < _ghosts.Length; i++)
            {
                if (!_ghosts[i].gameObject.activeSelf)
                {
                    return i;
                }

                if (_elapsed[i] > _elapsed[oldest])
                {
                    oldest = i;
                }
            }

            return oldest;
        }

        private static Transform CreateChild(string childName, Transform parent)
        {
            var child = new GameObject(childName).transform;
            child.SetParent(parent, false);
            return child;
        }

        private void SetDissolve(SpriteRenderer ghost, float amount)
        {
            ghost.GetPropertyBlock(_block);
            _block.SetFloat(DissolveId, amount);
            ghost.SetPropertyBlock(_block);
        }
    }
}
