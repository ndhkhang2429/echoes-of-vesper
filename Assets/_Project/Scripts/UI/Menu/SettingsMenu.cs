using System;
using EchoGame.Core.Audio;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Core.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The settings screen (GDD 10), used by both the main menu and the pause menu: music and sound
    /// volume (10 steps each), fullscreen on / off, Back. Every change applies at once (GameSettings);
    /// the save file is written when the screen closes, not on every slider step.
    /// Without a save service (Play From Boot off) the changes last until Play stops.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private MenuScreen _screen;

        [Header("Rows")]
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private TMP_Text _musicValue;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private TMP_Text _sfxValue;
        [SerializeField] private Button _fullscreenButton;
        [SerializeField] private TMP_Text _fullscreenValue;
        [SerializeField] private Button _backButton;

        [Header("Feel")]
        [Tooltip("Optional. Played on each volume step, at the new volume, so the player hears the change.")]
        [SerializeField] private AudioCueSO _stepCue;

        private readonly SettingsData _withoutSave = new SettingsData();
        private ISaveService _save;
        private IAudioService _audio;
        private bool _isDirty;

        /// <summary>Raised after the screen closes (Back).</summary>
        public event Action Closed;

        public bool IsOpen => _screen.IsShown;

        private SettingsData Data => _save != null ? _save.Data.Settings : _withoutSave;

        private void Awake()
        {
            if (_screen == null || _musicSlider == null || _sfxSlider == null || _fullscreenButton == null || _backButton == null)
            {
                Debug.LogError($"{nameof(SettingsMenu)} needs its Screen, both sliders, the Fullscreen and the Back button.", this);
                enabled = false;
                return;
            }

            ConfigureSlider(_musicSlider);
            ConfigureSlider(_sfxSlider);
            _musicSlider.onValueChanged.AddListener(HandleMusicChanged);
            _sfxSlider.onValueChanged.AddListener(HandleSfxChanged);
            _fullscreenButton.onClick.AddListener(HandleFullscreenPressed);
            _backButton.onClick.AddListener(Close);
        }

        private void OnEnable()
        {
            // Both optional: missing when Play From Boot is off.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
        }

        private void OnDisable()
        {
            SaveIfChanged();
        }

        private void Update()
        {
            _screen.KeepSelection();
        }

        /// <summary>Shows the settings with the current values, on the first row.</summary>
        public void Open()
        {
            if (!enabled)
            {
                return;
            }

            int musicStep = MenuMath.VolumeToStep(Data.MusicVolume);
            int sfxStep = MenuMath.VolumeToStep(Data.SfxVolume);
            _musicSlider.SetValueWithoutNotify(musicStep);
            _sfxSlider.SetValueWithoutNotify(sfxStep);
            SetText(_musicValue, MenuMath.FormatPercent(musicStep));
            SetText(_sfxValue, MenuMath.FormatPercent(sfxStep));
            ShowFullscreen();
            _screen.Show();
        }

        /// <summary>Hides the screen, saves what changed, and raises Closed. Does nothing if it is not open.</summary>
        public void Close()
        {
            if (!_screen.IsShown)
            {
                return;
            }

            SaveIfChanged();
            _screen.Hide();
            Closed?.Invoke();
        }

        private static void ConfigureSlider(Slider slider)
        {
            slider.minValue = 0f;
            slider.maxValue = MenuMath.VolumeSteps;
            slider.wholeNumbers = true;
        }

        private void HandleMusicChanged(float value)
        {
            int step = Mathf.RoundToInt(value);
            Data.MusicVolume = MenuMath.StepToVolume(step);
            SetText(_musicValue, MenuMath.FormatPercent(step));
            OnVolumeChanged();
        }

        private void HandleSfxChanged(float value)
        {
            int step = Mathf.RoundToInt(value);
            Data.SfxVolume = MenuMath.StepToVolume(step);
            SetText(_sfxValue, MenuMath.FormatPercent(step));
            OnVolumeChanged();
        }

        private void OnVolumeChanged()
        {
            _isDirty = true;
            GameSettings.ApplyVolumes(Data, _audio);
            if (_audio != null && _stepCue != null)
            {
                _audio.Play(_stepCue);
            }
        }

        private void HandleFullscreenPressed()
        {
            Data.Fullscreen = !Data.Fullscreen;
            _isDirty = true;
            GameSettings.ApplyFullscreen(Data.Fullscreen);
            ShowFullscreen();
        }

        private void ShowFullscreen()
        {
            SetText(_fullscreenValue, Data.Fullscreen ? "ON" : "OFF");
        }

        private void SaveIfChanged()
        {
            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            if (_save != null)
            {
                _save.Save();
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }
    }
}
