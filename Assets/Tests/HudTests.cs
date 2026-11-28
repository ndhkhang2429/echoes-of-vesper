using EchoGame.UI.Common;
using EchoGame.UI.Hud;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class HudTests
    {
        private static readonly Vector2Int Reference = new Vector2Int(384, 216);

        [TestCase(1920, 1080, 5)]
        [TestCase(1280, 720, 3)]
        [TestCase(1366, 768, 3)]
        [TestCase(2560, 1440, 6)]
        [TestCase(3840, 1600, 7)]
        [TestCase(300, 200, 1)]
        public void CalculateZoom_MatchesPixelPerfectCamera(int width, int height, int expected)
        {
            Assert.AreEqual(expected, PixelCanvasScaler.CalculateZoom(width, height, Reference));
        }

        [TestCase(1920, 1080, 5f)]
        [TestCase(2560, 1440, 6.6667f)]
        [TestCase(3440, 1440, 6.6667f)]
        [TestCase(1280, 800, 3.3333f)]
        [TestCase(300, 200, 1f)]
        public void CalculateFillScale_FitsScreenKeepingAspect(int width, int height, float expected)
        {
            Assert.AreEqual(expected, PixelCanvasScaler.CalculateFillScale(width, height, Reference), 0.001f);
        }

        [Test]
        public void FillPixels_FullAndEmpty()
        {
            Assert.AreEqual(122, HudMath.FillPixels(1f, 122));
            Assert.AreEqual(0, HudMath.FillPixels(0f, 122));
        }

        [Test]
        public void FillPixels_RoundsUpSoTheBarIsOnlyEmptyAtZero()
        {
            Assert.AreEqual(1, HudMath.FillPixels(0.0001f, 122));
            Assert.AreEqual(61, HudMath.FillPixels(0.5f, 122));
        }

        [Test]
        public void FillPixels_ClampsOutOfRange()
        {
            Assert.AreEqual(122, HudMath.FillPixels(1.5f, 122));
            Assert.AreEqual(0, HudMath.FillPixels(-0.5f, 122));
        }

        [Test]
        public void IsBlinkOn_FirstHalfOnSecondHalfOff()
        {
            Assert.IsTrue(HudMath.IsBlinkOn(0.1f, 2f));
            Assert.IsFalse(HudMath.IsBlinkOn(0.3f, 2f));
            Assert.IsTrue(HudMath.IsBlinkOn(0.6f, 2f));
        }

        [Test]
        public void BannerAlpha_HoldsThenFades()
        {
            Assert.AreEqual(1f, HudMath.BannerAlpha(1.5f, 2f, 1f));
            Assert.AreEqual(0.5f, HudMath.BannerAlpha(2.5f, 2f, 1f), 0.0001f);
            Assert.AreEqual(0f, HudMath.BannerAlpha(4f, 2f, 1f));
        }
    }
}
