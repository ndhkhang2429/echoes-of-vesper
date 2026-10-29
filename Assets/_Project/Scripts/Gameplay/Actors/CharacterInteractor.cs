using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Uses the nearest IInteractable the character's body overlaps when the interact command runs.
    /// Shared by Wren and echoes, like the motor: an echo that replays E on the same tick
    /// from the same spot uses the same lever (GDD 4.4, 4.5).
    /// Queries only on the press, so it costs nothing on other ticks. The command runs before the motor
    /// (Wren at order 0, echoes at 50), so both read where the body stood at the end of the last physics step.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class CharacterInteractor : MonoBehaviour
    {
        private const int OverlapCapacity = 4;

        [Tooltip("Layers of things that can be used with E: Interactable.")]
        [SerializeField] private LayerMask _interactableLayers;

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private CharacterMotor _motor;
        private Collider2D _body;
        private ContactFilter2D _filter;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            _body = GetComponent<Collider2D>();
            if (_interactableLayers.value == 0)
            {
                Debug.LogWarning($"{name}: {nameof(CharacterInteractor)} has no interactable layers, E will do nothing.", this);
            }

            _filter = new ContactFilter2D();
            _filter.SetLayerMask(_interactableLayers);
            // Interaction zones are trigger areas.
            _filter.useTriggers = true;
        }

        private void OnEnable()
        {
            _motor.OnInteractPressed += HandleInteractPressed;
        }

        private void OnDisable()
        {
            _motor.OnInteractPressed -= HandleInteractPressed;
        }

        private void HandleInteractPressed()
        {
            int count = _body.Overlap(_filter, _overlaps);
            IInteractable nearest = null;
            float nearestDistance = float.MaxValue;
            Vector2 from = _motor.Position;

            for (int i = 0; i < count; i++)
            {
                // Only on a press, never every tick, so the lookup stays off the hot path.
                if (!_overlaps[i].TryGetComponent(out IInteractable target))
                {
                    continue;
                }

                float distance = ((Vector2)_overlaps[i].bounds.center - from).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = target;
                }
            }

            // One press uses one thing, so two levers side by side never flip together.
            nearest?.Interact(this);
        }
    }
}
