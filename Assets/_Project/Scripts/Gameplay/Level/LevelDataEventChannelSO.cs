using EchoGame.Core.Events;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Event channel carrying a LevelDataSO, e.g. EVT_LevelCompleted.
    /// Lives in Gameplay because Core must not know LevelDataSO.
    /// </summary>
    [CreateAssetMenu(fileName = "EVT_NewLevelEvent", menuName = "EchoGame/Events/Level Data Event Channel")]
    public class LevelDataEventChannelSO : EventChannelSO<LevelDataSO>
    {
    }
}
