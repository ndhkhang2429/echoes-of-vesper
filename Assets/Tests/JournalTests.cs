using EchoGame.UI.Journal;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class JournalTests
    {
        [Test]
        public void Step_WrapsAroundBothEnds()
        {
            Assert.AreEqual(1, JournalMath.Step(0, 1, 5));
            Assert.AreEqual(0, JournalMath.Step(4, 1, 5));
            Assert.AreEqual(4, JournalMath.Step(0, -1, 5));
            Assert.AreEqual(0, JournalMath.Step(3, 1, 0));
        }

        [Test]
        public void FormatLevel_DropsLeadingZero()
        {
            Assert.AreEqual("1-2", JournalMath.FormatLevel("1-02"));
            Assert.AreEqual("3-3", JournalMath.FormatLevel("3-3"));
            Assert.AreEqual("sandbox", JournalMath.FormatLevel("sandbox"));
            Assert.AreEqual(string.Empty, JournalMath.FormatLevel(null));
        }

        [Test]
        public void ToastAlpha_HoldsThenFades()
        {
            Assert.AreEqual(1f, JournalMath.ToastAlpha(2f, 0.5f));
            Assert.AreEqual(0.5f, JournalMath.ToastAlpha(0.25f, 0.5f), 1e-6f);
            Assert.AreEqual(0f, JournalMath.ToastAlpha(0f, 0.5f));
            Assert.AreEqual(0f, JournalMath.ToastAlpha(-1f, 0.5f));
        }
    }
}
