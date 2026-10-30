using EchoGame.Core.Events;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Event channel carrying a MemoryFragmentSO, e.g. EVT_FragmentCollected.
    /// Lives in Gameplay because Core must not know MemoryFragmentSO.
    /// </summary>
    [CreateAssetMenu(fileName = "EVT_NewFragmentEvent", menuName = "EchoGame/Events/Fragment Event Channel")]
    public class FragmentEventChannelSO : EventChannelSO<MemoryFragmentSO>
    {
    }
}
