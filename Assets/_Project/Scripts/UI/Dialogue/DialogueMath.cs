using UnityEngine;

namespace EchoGame.UI.Dialogue
{
    /// <summary>Small pure helpers of the dialogue box, kept apart so EditMode tests can check them.</summary>
    public static class DialogueMath
    {
        /// <summary>Pause after the end of a sentence, in "letters" of typing time.</summary>
        public const float SentencePause = 8f;
        /// <summary>Pause after a comma, colon or semicolon, in "letters" of typing time.</summary>
        public const float ClausePause = 4f;
        /// <summary>Pause after a dash or an ellipsis (ARC's glitch: "Route confir— route confirmed.").</summary>
        public const float BreakPause = 6f;

        /// <summary>
        /// Seconds to wait after showing <paramref name="current"/> before showing the next letter.
        /// Punctuation only pauses at the end of a word, so "19:47" or "..." in the middle type
        /// at normal speed. <paramref name="next"/> is '\0' at the end of the text.
        /// </summary>
        public static float DelayAfter(char current, char next, float charactersPerSecond)
        {
            float letter = 1f / Mathf.Max(1f, charactersPerSecond);
            bool isWordEnd = next == '\0' || char.IsWhiteSpace(next);
            switch (current)
            {
                case '.':
                case '!':
                case '?':
                    return isWordEnd ? letter * SentencePause : letter;
                case ',':
                case ';':
                case ':':
                    return isWordEnd ? letter * ClausePause : letter;
                case '—': // em dash
                case '…': // ellipsis
                    return letter * BreakPause;
                default:
                    return letter;
            }
        }

        /// <summary>True for letters and digits: the ones that make a voice blip.</summary>
        public static bool IsVoiced(char c)
        {
            return char.IsLetterOrDigit(c);
        }
    }
}
