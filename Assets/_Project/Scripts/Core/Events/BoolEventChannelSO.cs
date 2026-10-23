using UnityEngine;

namespace EchoGame.Core.Events
{
    /// <summary>Event channel carrying a bool, e.g. pause toggled.</summary>
    [CreateAssetMenu(fileName = "EVT_NewBoolEvent", menuName = "EchoGame/Events/Bool Event Channel")]
    public class BoolEventChannelSO : EventChannelSO<bool>
    {
    }
}