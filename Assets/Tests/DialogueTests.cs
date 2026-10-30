using EchoGame.UI.Dialogue;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class DialogueTests
    {
        private const float Cps = 40f;
        private const float Letter = 1f / Cps;

        [Test]
        public void DelayAfter_PlainLetter_IsOneLetter()
        {
            Assert.AreEqual(Letter, DialogueMath.DelayAfter('a', 'b', Cps), 1e-6f);
        }

        [Test]
        public void DelayAfter_SentenceEnd_PausesLonger()
        {
            Assert.AreEqual(Letter * DialogueMath.SentencePause, DialogueMath.DelayAfter('.', ' ', Cps), 1e-6f);
            Assert.AreEqual(Letter * DialogueMath.SentencePause, DialogueMath.DelayAfter('?', '\0', Cps), 1e-6f);
        }

        [Test]
        public void DelayAfter_PunctuationInsideAWord_DoesNotPause()
        {
            // "19:47" and the first dots of "..." type at normal speed.
            Assert.AreEqual(Letter, DialogueMath.DelayAfter(':', '4', Cps), 1e-6f);
            Assert.AreEqual(Letter, DialogueMath.DelayAfter('.', '.', Cps), 1e-6f);
        }

        [Test]
        public void DelayAfter_Comma_PausesLessThanSentence()
        {
            float comma = DialogueMath.DelayAfter(',', ' ', Cps);
            Assert.Greater(comma, Letter);
            Assert.Less(comma, DialogueMath.DelayAfter('.', ' ', Cps));
        }

        [Test]
        public void DelayAfter_EmDash_PausesEvenInsideAWord()
        {
            // ARC's glitch: "Route confir— route confirmed."
            Assert.AreEqual(Letter * DialogueMath.BreakPause, DialogueMath.DelayAfter('—', 'r', Cps), 1e-6f);
        }

        [Test]
        public void IsVoiced_OnlyLettersAndDigits()
        {
            Assert.IsTrue(DialogueMath.IsVoiced('a'));
            Assert.IsTrue(DialogueMath.IsVoiced('9'));
            Assert.IsFalse(DialogueMath.IsVoiced(' '));
            Assert.IsFalse(DialogueMath.IsVoiced('.'));
        }
    }
}
