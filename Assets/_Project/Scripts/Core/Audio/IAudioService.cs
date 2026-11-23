using UnityEngine;

namespace EchoGame.Core.Audio
{
    /// <summary>Plays sound effects and music. Registered in the ServiceLocator by the Boot scene.</summary>
    public interface IAudioService
    {
        /// <summary>Plays a cue in the centre, on the cue's own channel.</summary>
        void Play(AudioCueSO cue);

        /// <summary>Plays a cue panned left / right by where <paramref name="position"/> is on screen, on the cue's own channel.</summary>
        void PlayAt(AudioCueSO cue, Vector2 position);

        /// <summary>Same as PlayAt, but sent to <paramref name="channel"/> (e.g. Echo for a sound an echo makes).</summary>
        void PlayAt(AudioCueSO cue, Vector2 position, AudioChannel channel);

        /// <summary>Crossfades to this music, looping. Does nothing if it is already playing.</summary>
        void PlayMusic(AudioCueSO music);

        /// <summary>Fades the music out.</summary>
        void StopMusic();

        /// <summary>
        /// Layered music (task 4.2): <paramref name="echoCount"/> = echoes on screen in the level,
        /// -1 = not in a level (music untouched). The change glides in over MusicLayersSO.SmoothTime.
        /// </summary>
        void SetMusicLayer(int echoCount);

        /// <summary>
        /// Sets a volume from 0 (silent) to 1 (the level set in the Audio Mixer). For the settings menu.
        /// Relative to the mixer, so the designed mix (e.g. Music at -3.5 dB) stays as it is at 1.
        /// </summary>
        void SetVolume(AudioBus bus, float volume);

        /// <summary>Current volume of a bus, from 0 to 1, as SetVolume uses it.</summary>
        float GetVolume(AudioBus bus);
    }
}
