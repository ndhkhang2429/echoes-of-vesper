using EchoGame.UI.Menu;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class MenuTests
    {
        [Test]
        public void VolumeSteps_RoundTrip()
        {
            Assert.AreEqual(10, MenuMath.VolumeToStep(1f));
            Assert.AreEqual(0, MenuMath.VolumeToStep(0f));
            Assert.AreEqual(4, MenuMath.VolumeToStep(0.38f));
            Assert.AreEqual(10, MenuMath.VolumeToStep(3f));
            Assert.AreEqual(0.7f, MenuMath.StepToVolume(7), 1e-6f);
            Assert.AreEqual(1f, MenuMath.StepToVolume(12), 1e-6f);
        }

        [Test]
        public void FormatPercent_UsesTensOfPercent()
        {
            Assert.AreEqual("0%", MenuMath.FormatPercent(0));
            Assert.AreEqual("70%", MenuMath.FormatPercent(7));
            Assert.AreEqual("100%", MenuMath.FormatPercent(10));
        }

        [Test]
        public void FormatRecord_ShowsBestOnlyWhenCompleted()
        {
            Assert.AreEqual("PAR 2", MenuMath.FormatRecord(false, 0, 2));
            Assert.AreEqual("BEST 1 ECHO  PAR 1", MenuMath.FormatRecord(true, 1, 1));
            Assert.AreEqual("BEST 3 ECHOES  PAR 2", MenuMath.FormatRecord(true, 3, 2));
            Assert.AreEqual("BEST 0 ECHOES  PAR 0", MenuMath.FormatRecord(true, 0, 0));
        }

        [Test]
        public void FirstVisibleRow_KeepsSelectionInView()
        {
            // 18 rows, 14 shown.
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(0, 0, 14, 18));
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(13, 0, 14, 18));
            Assert.AreEqual(1, MenuMath.FirstVisibleRow(14, 0, 14, 18));
            Assert.AreEqual(4, MenuMath.FirstVisibleRow(17, 0, 14, 18));
            // Moving back up only scrolls once the row leaves the top.
            Assert.AreEqual(4, MenuMath.FirstVisibleRow(5, 4, 14, 18));
            Assert.AreEqual(3, MenuMath.FirstVisibleRow(3, 4, 14, 18));
        }

        [Test]
        public void FirstVisibleRow_NeverScrollsShortLists()
        {
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(11, 3, 14, 12));
            Assert.AreEqual(0, MenuMath.FirstVisibleRow(0, 0, 14, 0));
        }
    }
}
