using System.Collections.Generic;
using EchoGame.Gameplay.Environment;
using NUnit.Framework;
using Cell = EchoGame.Gameplay.Environment.SupportPillarPlanner.Cell;
using Piece = EchoGame.Gameplay.Environment.SupportPillarPlanner.Piece;

namespace EchoGame.Tests
{
    public class SupportPillarPlannerTests
    {
        // Rows top first, like a level blueprint: '#' slab, '=' other ground, 'S' blocked, '.' empty.
        private static List<SupportPillarPlanner.Placement> Plan(params string[] rows)
        {
            int width = rows[0].Length;
            int height = rows.Length;
            return SupportPillarPlanner.Plan(width, height, (x, y) =>
            {
                if (x < 0 || x >= width || y < 0 || y >= height)
                {
                    return Cell.Empty;
                }

                switch (rows[height - 1 - y][x])
                {
                    case '.': return Cell.Empty;
                    case '#': return Cell.Slab;
                    case '=': return Cell.Solid;
                    default: return Cell.Blocked;
                }
            });
        }

        private static Dictionary<(int, int), Piece> ByCell(List<SupportPillarPlanner.Placement> plan)
        {
            var cells = new Dictionary<(int, int), Piece>();
            foreach (SupportPillarPlanner.Placement placement in plan)
            {
                cells.Add((placement.X, placement.Y), placement.Piece);
            }

            return cells;
        }

        [Test]
        public void NarrowSlab_GetsOnePillarInTheMiddle_DownToTheFloor_WithBraces()
        {
            var cells = ByCell(Plan(
                "...####...",
                "..........",
                "..........",
                "..........",
                "=========="));
            Assert.AreEqual(Piece.PillarTop, cells[(5, 3)]);
            Assert.AreEqual(Piece.PillarMid, cells[(5, 2)]);
            Assert.AreEqual(Piece.PillarBottom, cells[(5, 1)]);
            Assert.AreEqual(Piece.BraceLeftBottomLeft, cells[(3, 1)]);
            Assert.AreEqual(Piece.BraceLeftTopRight, cells[(4, 2)]);
            Assert.AreEqual(Piece.BraceRightBottomLeft, cells[(6, 1)]);
            Assert.AreEqual(Piece.BraceRightTopRight, cells[(7, 2)]);
            Assert.AreEqual(11, cells.Count);
        }

        [Test]
        public void WideSlab_GetsAPillarNearEachEnd()
        {
            var cells = ByCell(Plan(
                "########",
                "........",
                "########"));
            Assert.AreEqual(2, cells.Count);
            Assert.AreEqual(Piece.PillarTop, cells[(1, 1)]);
            Assert.AreEqual(Piece.PillarTop, cells[(6, 1)]);
        }

        [Test]
        public void ShortDrop_HasNoBraces()
        {
            var cells = ByCell(Plan(
                "..###..",
                ".......",
                ".......",
                "======="));
            Assert.AreEqual(2, cells.Count);
            Assert.AreEqual(Piece.PillarTop, cells[(3, 2)]);
            Assert.AreEqual(Piece.PillarBottom, cells[(3, 1)]);
        }

        [Test]
        public void NoPillar_OverTheVoid_UnderTinySlabs_OrThroughObjects()
        {
            Assert.AreEqual(0, Plan("..###..", ".......", ".......").Count, "nothing to stand on");
            Assert.AreEqual(0, Plan("..##...", ".......", "=======").Count, "slab too narrow");
            Assert.AreEqual(0, Plan("..###..", "...S...", "=======").Count, "start cell in the way");
        }

        [Test]
        public void GroundThatContinuesBelow_IsNotAnOverhang()
        {
            Assert.AreEqual(0, Plan("#####", "#####", "=====").Count);
        }
    }
}
