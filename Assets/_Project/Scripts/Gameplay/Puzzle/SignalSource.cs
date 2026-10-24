using System;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Base class for anything that sends an on/off signal: pressure plate, lever, button.
    /// Receivers in the same scene reference their sources directly (drag and drop)
    /// and listen to OnSignalChanged; no global event channel is involved.
    /// Every source starts each run switched off. RestoreState never raises OnSignalChanged,
    /// so a reset cannot trigger gameplay; receivers restore their own state the same way.
    /// </summary>
    public abstract class SignalSource : MonoBehaviour, IResettable
    {
        /// <summary>True while the source is sending its signal.</summary>
        public bool IsActive { get; private set; }

        /// <summary>Raised with the new value every time IsActive changes during a run.</summary>
        public event Action<bool> OnSignalChanged;

        /// <inheritdoc />
        public virtual void CaptureState()
        {
            ApplyState(false);
        }

        /// <summary>Switches the source off without raising OnSignalChanged.</summary>
        public virtual void RestoreState()
        {
            IsActive = false;
            ApplyState(false);
        }

        /// <summary>Changes the signal. Raises OnSignalChanged only if the value really changed.</summary>
        protected void SetActive(bool isActive)
        {
            if (isActive == IsActive)
            {
                return;
            }

            IsActive = isActive;
            ApplyState(isActive);
            OnSignalChanged?.Invoke(isActive);
        }

        /// <summary>Updates visuals (colour, sprite) to match the signal. Never raises events.</summary>
        protected abstract void ApplyState(bool isActive);
    }
}
