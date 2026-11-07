using System;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Base class for anything driven by signals: door, moving platform, laser barrier.
    /// Listens to its sources and asks its ActivationLogicSO (AND / OR / TOGGLE) whether to be on.
    /// Reacts in the same tick the source changes, so the result only depends on the
    /// sources' state in that tick: the same run always opens the same door on the same tick.
    /// </summary>
    public abstract class SignalReceiver : MonoBehaviour, IResettable
    {
        [Header("Signal")]
        [Tooltip("Sources this receiver listens to. Drag pressure plates, levers... from the scene.")]
        [SerializeField] private SignalSource[] _sources = new SignalSource[0];
        [Tooltip("How the sources combine: Logic_And, Logic_Or or Logic_Toggle (Data/Settings).")]
        [SerializeField] private ActivationLogicSO _logic;

        private bool _startsActive;
        // False while the GameObject has never been active (switched off in the scene): Awake has not run,
        // so the subclass is not set up and resetting it would throw. The level's reset skips it (task 3.2).
        private bool _isAwake;

        /// <summary>True while the receiver is switched on (e.g. a door is open).</summary>
        public bool IsActive { get; private set; }

        /// <summary>Raised with the new value when the receiver switches during a run. A reset never raises it.</summary>
        public event Action<bool> OnActiveChanged;

        /// <summary>Number of source slots, including empty ones. Read by editor tools (signal gizmos).</summary>
        public int SourceCount => _sources.Length;

        /// <summary>The logic asset, or null if not assigned yet. Read by editor tools.</summary>
        public ActivationLogicSO Logic => _logic;

        /// <summary>The source in slot <paramref name="index"/>; null if the slot is empty.</summary>
        public SignalSource GetSource(int index)
        {
            return _sources[index];
        }

        protected virtual void Awake()
        {
            if (_logic == null)
            {
                Debug.LogError($"{name}: {nameof(SignalReceiver)} needs an Activation Logic asset.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] == null)
                {
                    Debug.LogError($"{name}: source {i} is empty. Remove the slot or assign a source.", this);
                }
            }

            _isAwake = true;
        }

        protected virtual void OnEnable()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] != null)
                {
                    _sources[i].OnSignalChanged += HandleSourceChanged;
                }
            }
        }

        protected virtual void OnDisable()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] != null)
                {
                    _sources[i].OnSignalChanged -= HandleSourceChanged;
                }
            }
        }

        /// <inheritdoc />
        public void CaptureState()
        {
            if (_logic == null || !_isAwake)
            {
                return;
            }

            _startsActive = _logic.EvaluateStart(CountActiveSources(), _sources.Length);
            IsActive = _startsActive;
            OnRunStart();
            ApplyState(IsActive);
        }

        /// <summary>Back to the starting state, without waiting for any source.</summary>
        public void RestoreState()
        {
            if (!_isAwake)
            {
                return;
            }

            IsActive = _startsActive;
            OnRunStart();
            ApplyState(IsActive);
        }

        /// <summary>
        /// Called at level load and at the start of every run, right before ApplyState.
        /// Override to put back state of your own (e.g. a moving platform returns to its first stop).
        /// </summary>
        protected virtual void OnRunStart()
        {
        }

        /// <summary>Makes the object match the new state (open the door, start the platform...).</summary>
        protected abstract void ApplyState(bool isActive);

        private void HandleSourceChanged(bool turnedOn)
        {
            bool next = _logic.Evaluate(CountActiveSources(), _sources.Length, turnedOn, IsActive);
            if (next == IsActive)
            {
                return;
            }

            IsActive = next;
            ApplyState(next);
            OnActiveChanged?.Invoke(next);
        }

        private int CountActiveSources()
        {
            int count = 0;
            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] != null && _sources[i].IsActive)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
