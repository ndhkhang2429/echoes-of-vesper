using EchoGame.UI.Journal;
using EchoGame.UI.Menu;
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

        [Test]
        public void Scrolling_19PagesIn13Slots_ReachesEveryPage()
        {
            // Task 3.9 (07 backlog #22): the journal scrolls its 13 row slots over the 19 pages.
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(12, 0, 13, 19));
            Assert.AreEqual(1, MenuMath.FirstVisibleRow(13, 0, 13, 19));
            Assert.AreEqual(6, MenuMath.FirstVisibleRow(18, 0, 13, 19));
            // Wrapping from the last page back to the first jumps to the top.
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(JournalMath.Step(18, 1, 19), 6, 13, 19));
            // Wrapping from the first page to the last jumps to the bottom.
            Assert.AreEqual(6, MenuMath.FirstVisibleRow(JournalMath.Step(0, -1, 19), 0, 13, 19));
        }
    }
}
