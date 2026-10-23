using System;
using UnityEngine;

namespace EchoGame.Core.Events
{
    /// <summary>
    /// Event channel without a payload, e.g. "run ended" or "level completed".
    /// </summary>
    [CreateAssetMenu(fileName = "EVT_NewVoidEvent", menuName = "EchoGame/Events/Void Event Channel")]
    public class VoidEventChannelSO : ScriptableObject
    {
        [Tooltip("What this channel is for. Documentation only.")]
        [TextArea]
        [SerializeField] private string _description;

        /// <summary>Invoked every time the channel is raised.</summary>
        public event Action OnRaised;

        /// <summary>Notifies all current listeners.</summary>
        public void Raise()
        {
            OnRaised?.Invoke();
        }
    }
}