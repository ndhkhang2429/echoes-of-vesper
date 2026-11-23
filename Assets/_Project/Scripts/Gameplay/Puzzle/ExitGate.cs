using System;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Finishes the level when Wren stands in the gate and presses E (GDD 4.6; before task 4.1c, walking in was
    /// enough). An IInteractable on the Interactable layer, like the lever and the terminal: the press runs inside
    /// Wren's interact command on a tick, so the run ends on that tick and echoes are untouched (the winning run
    /// never becomes an echo). Echoes replay E here too but are ignored by layer.
    /// After the run has ended Wren walks to the centre and ExitGateView fades her into the gate; that part is
    /// visual only. The finale (3-F) keeps Wren outside, the ending needs her.
    /// The trigger messages only drive the "E" prompt (ExitGateView), never the result.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitGate : MonoBehaviour, IInteractable
    {
        [Header("References")]
        [SerializeField] private LevelManager _levelManager;

        [Header("Detection")]
        [Tooltip("Layers that may finish the level: Player only. Never Echo.")]
        [SerializeField] private LayerMask _completedBy;

        private int _wrenInside;

        /// <summary>Raised after the press that completed the level. ExitGateView then takes Wren inside.</summary>
        public event Action OnEntered;

        public LevelManager LevelManager => _levelManager;

        /// <summary>True while Wren stands where E would work. Drives the prompt.</summary>
        public bool IsWrenInside => _wrenInside > 0;

        private void Awake()
        {
            if (_levelManager == null)
            {
                Debug.LogError($"{name}: {nameof(ExitGate)} needs the Level Manager.", this);
                enabled = false;
            }

            if (_completedBy.value == 0)
            {
                Debug.LogWarning($"{name}: {nameof(ExitGate)} has no Completed By layer, nobody can finish the level.", this);
            }
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        /// <inheritdoc />
        public void Interact(CharacterInteractor interactor)
        {
            if (!enabled || !IsWren(interactor.gameObject.layer))
            {
                return;
            }

            // Only a run in progress completes (LevelManager checks), e.g. not a dead Wren.
            _levelManager.RequestComplete();
            if (_levelManager.CurrentStateId != LevelStateId.Completed)
            {
                return;
            }

            OnEntered?.Invoke();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsWren(other.gameObject.layer))
            {
                _wrenInside++;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsWren(other.gameObject.layer))
            {
                _wrenInside = Mathf.Max(0, _wrenInside - 1);
            }
        }

        private bool IsWren(int layer)
        {
            return (_completedBy.value & (1 << layer)) != 0;
        }
    }
}
