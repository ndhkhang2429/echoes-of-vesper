using EchoGame.Core.Events;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Core.Settings;
using Unity.Cinemachine;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Turns every camera shake on or off with the SCREEN SHAKE setting (task 4.3). Sits on the follow camera
    /// next to its CinemachineImpulseListener and sets the listener's Gain to 1 or 0, so the death shake,
    /// the landing thump and enemy explosions all follow one switch without each source checking it.
    /// Reads the setting on enable and again whenever the settings menu raises its event channel,
    /// so a change in the pause menu works at once. Without a save service (Play From Boot off) it always shakes.
    /// Purely visual: the camera never touches physics, so it cannot affect echo playback.
    /// </summary>
    [RequireComponent(typeof(CinemachineImpulseListener))]
    public class ScreenShakeSetting : MonoBehaviour
    {
        [Header("Listens to")]
        [Tooltip("EVT_SettingsChanged, raised by the settings menu after any change.")]
        [SerializeField] private VoidEventChannelSO _settingsChanged;

        private CinemachineImpulseListener _listener;
        private ISaveService _save;

        private void Awake()
        {
            _listener = GetComponent<CinemachineImpulseListener>();
        }

        private void OnEnable()
        {
            ServiceLocator.TryGet(out _save);
            if (_settingsChanged != null)
            {
                _settingsChanged.OnRaised += Apply;
            }

            Apply();
        }

        private void OnDisable()
        {
            if (_settingsChanged != null)
            {
                _settingsChanged.OnRaised -= Apply;
            }
        }

        private void Apply()
        {
            bool isOn = _save == null || _save.Data.Settings.ScreenShake;
            _listener.Gain = GameSettings.ShakeGain(isOn);
        }
    }
}
