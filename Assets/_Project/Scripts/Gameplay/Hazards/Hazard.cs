using UnityEngine;

namespace EchoGame.Gameplay.Hazards
{
    /// <summary>
    /// A trigger area that kills Wren and makes echoes vanish (GDD 7: spikes, pits).
    /// Has no logic of its own: each character's HazardSensor finds it through the Hazard layer.
    /// This component only checks the setup and draws the area in the Scene view,
    /// which matters for pits because they have no sprite.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        private const string HazardLayerName = "Hazard";

        [Header("Editor")]
        [SerializeField] private Color _gizmoColor = new Color(1f, 0.2f, 0.2f, 0.35f);

        private void Awake()
        {
            if (!GetComponent<Collider2D>().isTrigger)
            {
                Debug.LogWarning($"{name}: the hazard's collider should be a trigger.", this);
            }

            if (gameObject.layer != LayerMask.NameToLayer(HazardLayerName))
            {
                Debug.LogWarning($"{name}: put the hazard on the '{HazardLayerName}' layer, or nothing will touch it.", this);
            }
        }

        // Unity calls this when the component is added: set up the trigger and layer right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            int layer = LayerMask.NameToLayer(HazardLayerName);
            if (layer >= 0)
            {
                gameObject.layer = layer;
            }
        }

        private void OnDrawGizmos()
        {
            if (!TryGetComponent(out Collider2D area))
            {
                return;
            }

            Bounds bounds = area.bounds;
            Gizmos.color = _gizmoColor;
            Gizmos.DrawCube(bounds.center, bounds.size);
        }
    }
}
