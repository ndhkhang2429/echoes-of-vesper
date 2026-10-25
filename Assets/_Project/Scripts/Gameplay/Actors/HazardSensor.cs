using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Tells its owner when the character's body overlaps a hazard (GDD 7: spikes, pits; later lasers).
    /// Shared by Wren and echoes, like the motor: PlayerController dies, EchoController vanishes.
    /// Checks once per tick with an overlap query instead of OnTriggerEnter2D: a reset teleports
    /// characters without exit callbacks, and the same positions always give the same answer,
    /// so an echo meets a hazard on exactly the tick Wren did.
    /// Runs after LevelManager (-100) and before pressure plates (-50), so a character that vanishes
    /// this tick no longer presses a plate, and before the motor (100), so a death stops it this tick.
    /// </summary>
    [DefaultExecutionOrder(-60)]
    [RequireComponent(typeof(Collider2D))]
    public class HazardSensor : MonoBehaviour
    {
        private const int OverlapCapacity = 4;

        [Tooltip("Layers that count as hazards: Hazard.")]
        [SerializeField] private LayerMask _hazardLayers;

        private readonly List<Collider2D> _overlaps = new List<Collider2D>(OverlapCapacity);
        private Collider2D _body;
        private ContactFilter2D _filter;

        /// <summary>Raised on every tick the body overlaps a hazard. Listeners must ignore repeats.</summary>
        public event Action OnHazardTouched;

        /// <summary>True if the body overlapped a hazard on the last check.</summary>
        public bool IsTouchingHazard { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Collider2D>();
            if (_hazardLayers.value == 0)
            {
                Debug.LogWarning($"{name}: {nameof(HazardSensor)} has no hazard layers, it will never trigger.", this);
            }

            _filter = new ContactFilter2D();
            _filter.SetLayerMask(_hazardLayers);
            // Hazards are trigger areas.
            _filter.useTriggers = true;
        }

        private void OnDisable()
        {
            IsTouchingHazard = false;
        }

        private void FixedUpdate()
        {
            IsTouchingHazard = _body.Overlap(_filter, _overlaps) > 0;
            if (IsTouchingHazard)
            {
                OnHazardTouched?.Invoke();
            }
        }
    }
}
