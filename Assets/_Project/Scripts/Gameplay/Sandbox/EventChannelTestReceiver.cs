using EchoGame.Core.Events;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: logs whatever arrives on the test channels.
    /// </summary>
    public class EventChannelTestReceiver : MonoBehaviour
    {
        [Header("Channels")]
        [SerializeField] private VoidEventChannelSO _pingChannel;
        [SerializeField] private IntEventChannelSO _numberChannel;

        private void OnEnable()
        {
            _pingChannel.OnRaised += HandlePing;
            _numberChannel.OnRaised += HandleNumber;
        }

        private void OnDisable()
        {
            _pingChannel.OnRaised -= HandlePing;
            _numberChannel.OnRaised -= HandleNumber;
        }

        private void HandlePing()
        {
            Debug.Log("[Receiver] Ping received.", this);
        }

        private void HandleNumber(int value)
        {
            Debug.Log($"[Receiver] Number received: {value}", this);
        }
    }
}