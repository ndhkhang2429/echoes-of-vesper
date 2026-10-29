using System;
using UnityEngine;

namespace EchoGame.Core.Audio
{
    /// <summary>
    /// One sound the game can play (jump, door, music...): its clips and how to play them.
    /// Code only ever plays cues, never AudioClips, so the sound design can be tuned here without code.
    /// One asset per sound in Data/Audio, named Cue_&lt;Name&gt;.
    /// </summary>
    [CreateAssetMenu(fileName = "Cue_", menuName = "EchoGame/Audio/Audio Cue")]
    public class AudioCueSO : ScriptableObject
    {
        [Tooltip("One clip is picked at random each time, never the same one twice in a row.")]
        [SerializeField] private AudioClip[] _clips = new AudioClip[0];

        [Tooltip("Mixer group the sound goes to. Sounds made by an echo are sent to Echo by the caller.")]
        [SerializeField] private AudioChannel _channel = AudioChannel.Sfx;

        [Header("Volume and pitch")]
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [Tooltip("Each play is up to this much quieter, at random.")]
        [SerializeField, Range(0f, 0.5f)] private float _volumeVariation;
        [SerializeField, Range(0.5f, 2f)] private float _pitch = 1f;
        [Tooltip("Each play is up to this much higher or lower, at random.")]
        [SerializeField, Range(0f, 0.5f)] private float _pitchVariation;

        [Header("Limits")]
        [Tooltip("Plays closer together than this (seconds) are skipped, e.g. Wren and an echo landing on the same tick.")]
        [SerializeField, Min(0f)] private float _minInterval = 0.03f;
        [Tooltip("Most copies of this cue playing at the same time. Extra plays are skipped.")]
        [SerializeField, Range(1, 8)] private int _maxVoices = 4;

        // Runtime only: lets PickClip avoid repeating itself.
        [NonSerialized] private int _lastClipIndex = -1;

        public int ClipCount => _clips.Length;
        public AudioChannel Channel => _channel;
        public float MinInterval => _minInterval;
        public int MaxVoices => _maxVoices;

        /// <summary>Picks the clip for the next play; null if the slot is empty.</summary>
        public AudioClip PickClip(System.Random random)
        {
            if (_clips.Length == 0)
            {
                return null;
            }

            _lastClipIndex = PickIndex(_clips.Length, _lastClipIndex, random.NextDouble());
            return _clips[_lastClipIndex];
        }

        /// <summary>Volume for the next play, with the random variation applied.</summary>
        public float PickVolume(System.Random random)
        {
            return _volume * (1f - _volumeVariation * (float)random.NextDouble());
        }

        /// <summary>Pitch for the next play, with the random variation applied.</summary>
        public float PickPitch(System.Random random)
        {
            return _pitch + _pitchVariation * (float)(random.NextDouble() * 2.0 - 1.0);
        }

        /// <summary>Volume without variation. Used for music.</summary>
        public float BaseVolume => _volume;

        /// <summary>
        /// Index of a clip out of <paramref name="count"/>, from a roll in [0, 1).
        /// With two or more clips it never returns <paramref name="lastIndex"/>.
        /// </summary>
        public static int PickIndex(int count, int lastIndex, double roll)
        {
            if (count <= 1)
            {
                return 0;
            }

            if (lastIndex < 0 || lastIndex >= count)
            {
                return Mathf.Min((int)(roll * count), count - 1);
            }

            // Pick among the other clips, then step over the last one.
            int index = Mathf.Min((int)(roll * (count - 1)), count - 2);
            return index >= lastIndex ? index + 1 : index;
        }
    }
}
