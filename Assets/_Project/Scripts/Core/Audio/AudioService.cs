using UnityEngine;
using UnityEngine.Audio;

namespace EchoGame.Core.Audio
{
    /// <summary>
    /// Plays every sound in the game. Lives on the Services object in the Boot scene (kept across scenes)
    /// and is registered as IAudioService by the Bootstrapper.
    /// Sound effects use a fixed pool of AudioSources made in Awake, so playing never allocates;
    /// when every voice is busy the oldest one is reused. Music uses two sources that crossfade
    /// and keeps playing through scene loads.
    /// Has its own random generator: UnityEngine.Random stays for gameplay only, so sound can
    /// never change what happens in a run (and never make an echo drift).
    /// </summary>
    public class AudioService : MonoBehaviour, IAudioService
    {
        // Exposed parameter names in mx_Main. Must match the mixer exactly.
        private const string MasterVolumeParam = "MasterVolume";
        private const string MusicVolumeParam = "MusicVolume";
        private const string SfxVolumeParam = "SfxVolume";
        private const string UiVolumeParam = "UiVolume";
        // Layered music (4.2): Lowpass Simple "Cutoff freq" and Echo "Wetmix" on the Music group.
        private const string MusicCutoffParam = "MusicCutoff";
        private const string MusicEchoWetParam = "MusicEchoWet";

        [Header("Mixer")]
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField] private AudioMixerGroup _echoGroup;
        [SerializeField] private AudioMixerGroup _uiGroup;
        [SerializeField] private AudioMixerGroup _musicGroup;

        [Header("Sound effects")]
        [Tooltip("How many sound effects can play at the same time.")]
        [SerializeField, Range(4, 64)] private int _voiceCount = 24;
        [Tooltip("Pan of a sound at the left / right screen edge (0 = always centre, 1 = fully one side).")]
        [SerializeField, Range(0f, 1f)] private float _panAmount = 0.5f;
        [Tooltip("Sounds further off screen than this many screen half-widths are silent; they fade out from the screen edge.")]
        [SerializeField, Min(1.01f)] private float _silentDistance = 2f;

        [Header("Music")]
        [Tooltip("Seconds to fade music in or out (unscaled time).")]
        [SerializeField, Min(0f)] private float _musicFadeTime = 1.5f;
        [Tooltip("Filter and delay values per echo count (task 4.2). Empty = no layered music.")]
        [SerializeField] private MusicLayersSO _musicLayers;

        private AudioSource[] _voices;
        private AudioCueSO[] _voiceCues;
        private float[] _voiceStartTimes;

        private AudioSource _musicA;
        private AudioSource _musicB;
        // The source playing the current music; the other one is fading out or idle.
        private AudioSource _musicCurrent;
        private AudioCueSO _currentMusic;

        // Layered music: -1 = outside a level. Current values glide towards the layer's targets.
        private int _musicLayer = -1;
        private float _musicCutoff = MusicLayerMath.OpenCutoffHz;
        private float _musicEchoWet;
        private bool _musicLayersDirty = true;
        private bool _warnedMissingLayerParams;

        private System.Random _random;
        private Camera _camera;

        // Mixer level of each AudioBus before the settings changed it (index = (int)AudioBus).
        private readonly float[] _defaultDecibels = new float[4];
        private readonly bool[] _hasDefaultDecibels = new bool[4];

        private void Awake()
        {
            _random = new System.Random();

            _voices = new AudioSource[_voiceCount];
            _voiceCues = new AudioCueSO[_voiceCount];
            _voiceStartTimes = new float[_voiceCount];
            for (int i = 0; i < _voiceCount; i++)
            {
                _voices[i] = CreateSource($"Voice {i}");
            }

            _musicA = CreateSource("Music A");
            _musicB = CreateSource("Music B");
            _musicA.loop = true;
            _musicB.loop = true;
            _musicA.outputAudioMixerGroup = _musicGroup;
            _musicB.outputAudioMixerGroup = _musicGroup;
            _musicCurrent = _musicA;

            if (_mixer == null || _sfxGroup == null || _echoGroup == null || _uiGroup == null || _musicGroup == null)
            {
                Debug.LogWarning($"{nameof(AudioService)}: assign the mixer and all four groups, or sounds skip the mixer.", this);
            }
        }

        private void Update()
        {
            // Music fades. Unscaled, so they still finish while the game is paused.
            float dt = Time.unscaledDeltaTime;
            FadeMusicSource(_musicA, dt);
            FadeMusicSource(_musicB, dt);
            UpdateMusicLayers(dt);
        }

        /// <inheritdoc />
        public void Play(AudioCueSO cue)
        {
            if (cue != null)
            {
                PlayVoice(cue, cue.Channel, 0f, 1f);
            }
        }

        /// <inheritdoc />
        public void PlayAt(AudioCueSO cue, Vector2 position)
        {
            if (cue != null)
            {
                PlayAt(cue, position, cue.Channel);
            }
        }

        /// <inheritdoc />
        public void PlayAt(AudioCueSO cue, Vector2 position, AudioChannel channel)
        {
            if (cue == null)
            {
                return;
            }

            ComputeScreenPlacement(position, out float pan, out float gain);
            if (gain > 0f)
            {
                PlayVoice(cue, channel, pan, gain);
            }
        }

        /// <inheritdoc />
        public void PlayMusic(AudioCueSO music)
        {
            if (music == null || (music == _currentMusic && _musicCurrent.isPlaying))
            {
                return;
            }

            AudioClip clip = music.PickClip(_random);
            if (clip == null)
            {
                return;
            }

            // The old track fades out on its source while the new one fades in on the other.
            _musicCurrent = _musicCurrent == _musicA ? _musicB : _musicA;
            _currentMusic = music;
            _musicCurrent.clip = clip;
            _musicCurrent.volume = 0f;
            _musicCurrent.pitch = 1f;
            _musicCurrent.Play();
        }

        /// <inheritdoc />
        public void StopMusic()
        {
            _currentMusic = null;
        }

        /// <inheritdoc />
        public void SetMusicLayer(int echoCount)
        {
            _musicLayer = echoCount < 0 ? -1 : echoCount;
        }

        /// <inheritdoc />
        public void SetVolume(AudioBus bus, float volume)
        {
            if (_mixer == null)
            {
                return;
            }

            // Relative to the mix set in the mixer (e.g. Music at -3.5 dB), so 1 keeps that mix.
            float decibels = DefaultDecibels(bus) + AudioMath.LinearToDecibels(Mathf.Clamp01(volume));
            _mixer.SetFloat(ParamFor(bus), Mathf.Max(AudioMath.MinDecibels, decibels));
        }

        /// <inheritdoc />
        public float GetVolume(AudioBus bus)
        {
            if (_mixer != null && _mixer.GetFloat(ParamFor(bus), out float decibels))
            {
                return Mathf.Clamp01(AudioMath.DecibelsToLinear(decibels - DefaultDecibels(bus)));
            }

            return 1f;
        }

        // Reads each bus's level from the mixer the first time it is needed, before anything has changed it.
        // Not read in Awake: the mixer may not answer that early.
        private float DefaultDecibels(AudioBus bus)
        {
            int index = (int)bus;
            if (!_hasDefaultDecibels[index])
            {
                _hasDefaultDecibels[index] = true;
                _defaultDecibels[index] = _mixer.GetFloat(ParamFor(bus), out float decibels) ? decibels : 0f;
            }

            return _defaultDecibels[index];
        }

        private void PlayVoice(AudioCueSO cue, AudioChannel channel, float pan, float gain)
        {
            if (cue.ClipCount == 0)
            {
                return;
            }

            float now = Time.unscaledTime;
            int playing = 0;
            for (int i = 0; i < _voices.Length; i++)
            {
                if (_voiceCues[i] != cue || !_voices[i].isPlaying)
                {
                    continue;
                }

                // Too soon after the same cue (e.g. two echoes stepping on one tick): one sound is enough.
                if (now - _voiceStartTimes[i] < cue.MinInterval)
                {
                    return;
                }

                playing++;
            }

            if (playing >= cue.MaxVoices)
            {
                return;
            }

            AudioClip clip = cue.PickClip(_random);
            if (clip == null)
            {
                return;
            }

            int voice = PickVoice();
            AudioSource source = _voices[voice];
            _voiceCues[voice] = cue;
            _voiceStartTimes[voice] = now;

            source.outputAudioMixerGroup = GroupFor(channel);
            source.clip = clip;
            source.volume = cue.PickVolume(_random) * gain;
            source.pitch = cue.PickPitch(_random);
            source.panStereo = pan;
            source.Play();
        }

        /// <summary>A free voice, or the one that started longest ago if all are busy.</summary>
        private int PickVoice()
        {
            int oldest = 0;
            for (int i = 0; i < _voices.Length; i++)
            {
                if (!_voices[i].isPlaying)
                {
                    return i;
                }

                if (_voiceStartTimes[i] < _voiceStartTimes[oldest])
                {
                    oldest = i;
                }
            }

            return oldest;
        }

        /// <summary>
        /// Pan from the horizontal position on screen; gain 1 on screen, fading to 0 at
        /// <see cref="_silentDistance"/> half-screens away, so far-off echoes do not clutter the mix.
        /// </summary>
        private void ComputeScreenPlacement(Vector2 position, out float pan, out float gain)
        {
            pan = 0f;
            gain = 1f;

            // Camera.main is cached by Unity; look again only after a scene change destroyed the old one.
            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                {
                    return;
                }
            }

            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;
            Vector3 center = _camera.transform.position;
            float x = (position.x - center.x) / halfWidth;
            float y = (position.y - center.y) / halfHeight;

            pan = Mathf.Clamp(x, -1f, 1f) * _panAmount;

            float distance = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            gain = 1f - Mathf.InverseLerp(1f, _silentDistance, distance);
        }

        private void FadeMusicSource(AudioSource source, float dt)
        {
            if (!source.isPlaying)
            {
                return;
            }

            bool isCurrent = source == _musicCurrent && _currentMusic != null;
            float target = isCurrent ? _currentMusic.BaseVolume : 0f;
            float step = _musicFadeTime > 0f ? dt / _musicFadeTime : 1f;
            source.volume = Mathf.MoveTowards(source.volume, target, step);

            if (!isCurrent && source.volume <= 0f)
            {
                source.Stop();
                source.clip = null;
            }
        }

        /// <summary>
        /// Glides the Music group's filter cutoff and delay mix towards the current layer. Writes the
        /// mixer only while a value is still moving, so a settled level costs nothing.
        /// </summary>
        private void UpdateMusicLayers(float dt)
        {
            if (_mixer == null || _musicLayers == null)
            {
                return;
            }

            float targetCutoff = _musicLayers.CutoffFor(_musicLayer);
            float targetWet = _musicLayers.EchoWetFor(_musicLayer);
            if (!_musicLayersDirty && _musicCutoff == targetCutoff && _musicEchoWet == targetWet)
            {
                return;
            }

            float factor = MusicLayerMath.GlideFactor(dt, _musicLayers.SmoothTime);
            _musicCutoff = MusicLayerMath.GlideCutoff(_musicCutoff, targetCutoff, factor);
            _musicEchoWet = MusicLayerMath.GlideMix(_musicEchoWet, targetWet, factor);
            _musicLayersDirty = false;

            bool ok = _mixer.SetFloat(MusicCutoffParam, _musicCutoff);
            ok &= _mixer.SetFloat(MusicEchoWetParam, _musicEchoWet);
            if (!ok && !_warnedMissingLayerParams)
            {
                _warnedMissingLayerParams = true;
                Debug.LogWarning($"{nameof(AudioService)}: expose \"{MusicCutoffParam}\" and \"{MusicEchoWetParam}\" in mx_Main for layered music.", this);
            }
        }

        private AudioMixerGroup GroupFor(AudioChannel channel)
        {
            switch (channel)
            {
                case AudioChannel.Echo:
                    return _echoGroup;
                case AudioChannel.Ui:
                    return _uiGroup;
                case AudioChannel.Music:
                    return _musicGroup;
                default:
                    return _sfxGroup;
            }
        }

        private static string ParamFor(AudioBus bus)
        {
            switch (bus)
            {
                case AudioBus.Music:
                    return MusicVolumeParam;
                case AudioBus.Sfx:
                    return SfxVolumeParam;
                case AudioBus.Ui:
                    return UiVolumeParam;
                default:
                    return MasterVolumeParam;
            }
        }

        private AudioSource CreateSource(string sourceName)
        {
            var child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
