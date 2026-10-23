using UnityEngine;

namespace EchoGame.Core.Events
{
    /// <summary>Event channel carrying an int, e.g. echo count changed.</summary>
    [CreateAssetMenu(fileName = "EVT_NewIntEvent", menuName = "EchoGame/Events/Int Event Channel")]
    public class IntEventChannelSO : EventChannelSO<int>
    {
    }
}