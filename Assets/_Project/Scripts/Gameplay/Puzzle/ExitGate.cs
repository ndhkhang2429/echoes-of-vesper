using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Finishes the level when Wren walks in (GDD 4.6). Echoes pass through without effect.
    /// Filters by layer, so no GetComponent is needed when something enters.
    /// LevelManager ignores the request unless a run is in progress (e.g. not while Wren lies dead).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitGate : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelManager _levelManager;

        [Header("Detection")]
        [Tooltip("Layers that finish the level: Player only. Never Echo.")]
        [SerializeField] private LayerMask _completedBy;

        private void Awake()
        {
            if (_levelManager == null)
            {
                Debug.LogError($"{name}: {nameof(ExitGate)} needs the Level Manager.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled || (_completedBy.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            _levelManager.RequestComplete();
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }
    }
}
