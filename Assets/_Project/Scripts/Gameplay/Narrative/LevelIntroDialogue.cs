using EchoGame.Core.Events;
using EchoGame.Gameplay.Level;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Plays the level's opening lines (LevelDataSO.IntroDialogue, 02_Story section 6) once, when the
    /// first run starts, i.e. after the screen has faded in. Restarting with R does not play it again.
    /// Child object LevelDialogue of LevelRig. Does nothing when the level has no intro.
    /// </summary>
    public class LevelIntroDialogue : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelManager _levelManager;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _runStarted;

        [Header("Broadcasting on")]
        [SerializeField] private DialogueEventChannelSO _dialogueRequested;

        private bool _hasPlayed;

        private void Awake()
        {
            if (_levelManager == null || _runStarted == null || _dialogueRequested == null)
            {
                Debug.LogError($"{nameof(LevelIntroDialogue)} needs the Level Manager, EVT_RunStarted and EVT_DialogueRequested.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _runStarted.OnRaised += HandleRunStarted;
        }

        private void OnDisable()
        {
            _runStarted.OnRaised -= HandleRunStarted;
        }

        private void HandleRunStarted()
        {
            if (_hasPlayed)
            {
                return;
            }

            _hasPlayed = true;
            DialogueSO intro = _levelManager.LevelData.IntroDialogue;
            if (intro != null)
            {
                _dialogueRequested.Raise(intro);
            }
        }
    }
}
