using EchoGame.Gameplay.Environment;
using NUnit.Framework;
using Kind = EchoGame.Gameplay.Environment.LayeredGroundRules.Kind;

namespace EchoGame.Tests
{
    public class LayeredGroundRulesTests
    {
        [Test]
        public void RoofOnTop_FacadeSecond_StoneUnderneath()
        {
            Assert.AreEqual(Kind.Top, LayeredGroundRules.KindOf(0, true, 0));
            Assert.AreEqual(Kind.Upper, LayeredGroundRules.KindOf(1, true, 0));
            Assert.AreEqual(Kind.Band0, LayeredGroundRules.KindOf(2, true, 0));
            Assert.AreEqual(Kind.Fill0, LayeredGroundRules.KindOf(3, true, 0));
        }

        [Test]
        public void NothingBelow_UsesTheBottomVariant()
        {
            Assert.AreEqual(Kind.Thin, LayeredGroundRules.KindOf(0, false, 0), "one tile thick slab");
            Assert.AreEqual(Kind.Under, LayeredGroundRules.KindOf(1, false, 0));
            Assert.AreEqual(Kind.BandBottom0, LayeredGroundRules.KindOf(2, false, 0));
            Assert.AreEqual(Kind.FillBottom0, LayeredGroundRules.KindOf(3, false, 0));
        }

        [Test]
        public void StoneCourse_AlternatesWithWorldY_AlsoBelowZero()
        {
            Assert.AreEqual(Kind.Fill1, LayeredGroundRules.KindOf(3, true, 1));
            Assert.AreEqual(Kind.Fill0, LayeredGroundRules.KindOf(3, true, 2));
            Assert.AreEqual(Kind.Fill1, LayeredGroundRules.KindOf(3, true, -1));
            Assert.AreEqual(Kind.Band0, LayeredGroundRules.KindOf(2, true, -2));
        }

        [Test]
        public void Edges_MarkOpenSides()
        {
            Assert.AreEqual(0, LayeredGroundRules.EdgeOf(true, true));
            Assert.AreEqual(1, LayeredGroundRules.EdgeOf(false, true));
            Assert.AreEqual(2, LayeredGroundRules.EdgeOf(true, false));
            Assert.AreEqual(3, LayeredGroundRules.EdgeOf(false, false));
        }

        [Test]
        public void PatternColumn_RepeatsEveryFourCells_AlsoBelowZero()
        {
            int at0 = LayeredGroundRules.SpriteIndex(0, 0, 0, true, true, true);
            Assert.AreEqual(at0, LayeredGroundRules.SpriteIndex(4, 0, 0, true, true, true));
            Assert.AreEqual(at0, LayeredGroundRules.SpriteIndex(-4, 0, 0, true, true, true));
            Assert.AreEqual(LayeredGroundRules.SpriteIndex(3, 0, 0, true, true, true),
                LayeredGroundRules.SpriteIndex(-1, 0, 0, true, true, true));
        }

        [Test]
        public void EveryIndexIsInTheSheet_AndNamesMatchTheSheetOrder()
        {
            for (int depth = 0; depth <= 3; depth++)
            {
                for (int x = -5; x <= 5; x++)
                {
                    int index = LayeredGroundRules.SpriteIndex(x, x, depth, x % 2 == 0, x > 0, x < 3);
                    Assert.That(index, Is.InRange(0, LayeredGroundRules.SpriteCount - 1));
                }
            }

            Assert.AreEqual("p_top_0_n", LayeredGroundRules.SpriteName("p_", 0));
            Assert.AreEqual("p_top_1_lr", LayeredGroundRules.SpriteName("p_", LayeredGroundRules.Index(Kind.Top, 1, 3)));
            Assert.AreEqual("p_fillb1_3_r", LayeredGroundRules.SpriteName("p_", LayeredGroundRules.SpriteCount - 2));
        }
    }
}
