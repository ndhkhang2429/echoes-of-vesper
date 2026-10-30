using EchoGame.Core.Events;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Event channel carrying a DialogueSO, e.g. EVT_DialogueRequested.
    /// Lives in Gameplay because Core must not know DialogueSO.
    /// </summary>
    [CreateAssetMenu(fileName = "EVT_NewDialogueEvent", menuName = "EchoGame/Events/Dialogue Event Channel")]
    public class DialogueEventChannelSO : EventChannelSO<DialogueSO>
    {
    }
}
