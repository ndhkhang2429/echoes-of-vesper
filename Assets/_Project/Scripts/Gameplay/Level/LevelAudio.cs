using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Echo;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Level-wide sounds and music (GDD 11), on the LevelRig: starts the level's music, plays the
    /// "rewind" when a run ends, a chime when echoes appear, the dissolve when an echo vanishes or
    /// is removed, Wren's death and the level-complete jingle.
    /// Listens to the global event channels and to the EchoManager in the same rig.
    /// Sound only. Silent when no audio service is registered (e.g. Play From Boot switched off).
    /// </summary>
    public class LevelAudio : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelManager _levelManager;
        [SerializeField] private EchoManager _echoManager;

        [Header("Listening to")]
        [SerializeField] private VoidEventChannelSO _runStarted;
        [SerializeField] private VoidEventChannelSO _runEnded;
        [SerializeField] private VoidEventChannelSO _playerDied;
        [SerializeField] private LevelDataEventChannelSO _levelCompleted;

        [Header("Cues")]
        [SerializeField] private AudioCueSO _runEndCue;
        [SerializeField] private AudioCueSO _echoSpawnCue;
        [SerializeField] private AudioCueSO _echoVanishCue;
        [SerializeField] private AudioCueSO _deathCue;
        [SerializeField] private AudioCueSO _levelCompleteCue;

        private IAudioService _audio;

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _audio);
            if (_runStarted != null)
            {
                _runStarted.OnRaised += HandleRunStarted;
            }

            if (_runEnded != null)
            {
                _runEnded.OnRaised += HandleRunEnded;
            }

            if (_playerDied != null)
            {
                _playerDied.OnRaised += HandlePlayerDied;
            }

            if (_levelCompleted != null)
            {
                _levelCompleted.OnRaised += HandleLevelCompleted;
            }

            if (_echoManager != null)
            {
                _echoManager.OnEchoVanished += HandleEchoGone;
                _echoManager.OnEchoRemoved += HandleEchoGone;
            }
        }

        private void OnDisable()
        {
            if (_runStarted != null)
            {
                _runStarted.OnRaised -= HandleRunStarted;
            }

            if (_runEnded != null)
            {
                _runEnded.OnRaised -= HandleRunEnded;
            }

            if (_playerDied != null)
            {
                _playerDied.OnRaised -= HandlePlayerDied;
            }

            if (_levelCompleted != null)
            {
                _levelCompleted.OnRaised -= HandleLevelCompleted;
            }

            if (_echoManager != null)
            {
                _echoManager.OnEchoVanished -= HandleEchoGone;
                _echoManager.OnEchoRemoved -= HandleEchoGone;
            }
        }

        private void Start()
        {
            if (_audio != null && _levelManager != null && _levelManager.LevelData != null)
            {
                // Same cue as the level before (same area): the music just keeps going.
                _audio.PlayMusic(_levelManager.LevelData.Music);
            }
        }

        private void HandleRunStarted()
        {
            if (_echoManager != null && _echoManager.Count > 0)
            {
                Play(_echoSpawnCue);
            }
        }

        private void HandleRunEnded()
        {
            Play(_runEndCue);
        }

        private void HandlePlayerDied()
        {
            Play(_deathCue);
        }

        private void HandleLevelCompleted(LevelDataSO level)
        {
            Play(_levelCompleteCue);
        }

        private void HandleEchoGone(EchoController echo)
        {
            if (_audio != null && _echoVanishCue != null)
            {
                _audio.PlayAt(_echoVanishCue, echo.transform.position);
            }
        }

        private void Play(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.Play(cue);
            }
        }
    }
}
