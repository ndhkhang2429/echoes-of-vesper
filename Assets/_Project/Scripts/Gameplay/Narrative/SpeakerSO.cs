using EchoGame.Core.Audio;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Who says a dialogue line: the name shown in the box, its colour, an optional portrait
    /// and how fast the text types out. One asset per character, in Data/Dialogue/Speakers.
    /// </summary>
    [CreateAssetMenu(fileName = "SPK_", menuName = "EchoGame/Narrative/Speaker")]
    public class SpeakerSO : ScriptableObject
    {
        [Header("Name")]
        [Tooltip("Name shown above the text, in English, e.g. \"ARC\".")]
        [SerializeField] private string _displayName = "";
        [SerializeField] private Color _nameColor = Color.white;

        [Header("Portrait")]
        [Tooltip("Optional. Frames of a small talking portrait (e.g. ARC's monitor face). " +
                 "The first frame is shown when the line is done; all frames loop while it types.")]
        [SerializeField] private Sprite[] _portraitFrames = new Sprite[0];

        [Header("Voice")]
        [Tooltip("Characters typed per second.")]
        [SerializeField, Range(5f, 120f)] private float _charactersPerSecond = 40f;
        [Tooltip("Optional. Short blip played while the text types.")]
        [SerializeField] private AudioCueSO _voiceCue;
        [Tooltip("The blip plays once every this many letters (spaces do not count).")]
        [SerializeField, Range(1, 8)] private int _voiceEveryLetters = 2;

        public string DisplayName => _displayName;
        public Color NameColor => _nameColor;
        public bool HasPortrait => _portraitFrames.Length > 0 && _portraitFrames[0] != null;
        public int PortraitFrameCount => _portraitFrames.Length;
        public float CharactersPerSecond => _charactersPerSecond;
        public AudioCueSO VoiceCue => _voiceCue;
        public int VoiceEveryLetters => _voiceEveryLetters;

        /// <summary>Portrait frame <paramref name="index"/>, wrapped around the frame count.</summary>
        public Sprite GetPortraitFrame(int index)
        {
            return _portraitFrames[index % _portraitFrames.Length];
        }
    }
}
