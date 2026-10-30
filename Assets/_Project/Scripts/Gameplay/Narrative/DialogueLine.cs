using System;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>One box of text in a dialogue: who speaks and what they say (at most 3 lines on screen).</summary>
    [Serializable]
    public struct DialogueLine
    {
        [SerializeField] private SpeakerSO _speaker;
        [TextArea(2, 4)]
        [SerializeField] private string _text;

        public DialogueLine(SpeakerSO speaker, string text)
        {
            _speaker = speaker;
            _text = text;
        }

        public SpeakerSO Speaker => _speaker;
        public string Text => _text;
    }
}
