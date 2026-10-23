using EchoGame.Core.Events;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: raises test channels so listeners can be verified.
    /// </summary>
    public class EventChannelTestSender : MonoBehaviour
    {
        [Header("Channels")]
        [SerializeField] private VoidEventChannelSO _pingChannel;
        [SerializeField] private IntEventChannelSO _numberChannel;

        [Header("Payload")]
        [Tooltip("Value sent on the int channel.")]
        [SerializeField] private int _numberToSend = 42;

        private void Start()
        {
            RaiseTestEvents();
        }

        /// <summary>Raises both test channels. Also callable from the component menu.</summary>
        [ContextMenu("Raise Test Events")]
        public void RaiseTestEvents()
        {
            Debug.Log("[Sender] Raising test events.", this);
            _pingChannel.Raise();
            _numberChannel.Raise(_numberToSend);
        }
    }
}