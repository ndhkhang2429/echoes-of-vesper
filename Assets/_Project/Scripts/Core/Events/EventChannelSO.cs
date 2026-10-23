using System;
using UnityEngine;

namespace EchoGame.Core.Events
{
    /// <summary>
    /// Base ScriptableObject event channel carrying a payload of type T.
    /// Raisers and listeners share the asset instead of referencing each other.
    /// </summary>
    public abstract class EventChannelSO<T> : ScriptableObject
    {
        [Tooltip("What this channel is for. Documentation only.")]
        [TextArea]
        [SerializeField] private string _description;

        /// <summary>Invoked every time the channel is raised.</summary>
        public event Action<T> OnRaised;

        /// <summary>Notifies all current listeners with the given value.</summary>
        public void Raise(T value)
        {
            OnRaised?.Invoke(value);
        }
    }
}