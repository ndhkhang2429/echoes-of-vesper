using UnityEngine;

namespace EchoGame.Gameplay.Puzzle
{
    /// <summary>
    /// Strategy: decides whether a SignalReceiver is on, from the state of its sources.
    /// One shared asset per rule (Logic_And, Logic_Or, Logic_Toggle), so it must never
    /// store per-receiver data: everything it needs is passed in.
    /// </summary>
    public abstract class ActivationLogicSO : ScriptableObject
    {
        /// <summary>Returns the receiver's new state after one of its sources changed.</summary>
        /// <param name="activeCount">Sources that are on right now.</param>
        /// <param name="sourceCount">All sources of the receiver.</param>
        /// <param name="turnedOn">True if the source that just changed turned on, false if it turned off.</param>
        /// <param name="wasActive">The receiver's state before this change.</param>
        public abstract bool Evaluate(int activeCount, int sourceCount, bool turnedOn, bool wasActive);

        /// <summary>The receiver's state at level load, before any source has changed.</summary>
        public virtual bool EvaluateStart(int activeCount, int sourceCount)
        {
            return Evaluate(activeCount, sourceCount, false, false);
        }
    }
}
