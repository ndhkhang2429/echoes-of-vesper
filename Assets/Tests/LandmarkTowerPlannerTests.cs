using System.Collections.Generic;
using EchoGame.Gameplay.Environment;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class LandmarkTowerPlannerTests
    {
        [Test]
        public void Column_IsOneTowerFromRoofToFoot()
        {
            var problems = new List<string>();
            List<LandmarkTowerPlanner.Tower> towers = LandmarkTowerPlanner.Find(new[]
            {
                "........",
                "..OOOO..",
                "..OOOO..",
                "..OOOO..",
                "========",
            }, "OU", problems);

            Assert.IsEmpty(problems);
            Assert.AreEqual(1, towers.Count);
            Assert.AreEqual('O', towers[0].Kind);
            Assert.AreEqual(2, towers[0].X);
            Assert.AreEqual(3, towers[0].TopY);
            Assert.AreEqual(1, towers[0].BottomY);
        }

        [Test]
        public void TwoKindsSideBySide_AreTwoTowers()
        {
            var problems = new List<string>();
            List<LandmarkTowerPlanner.Tower> towers = LandmarkTowerPlanner.Find(new[]
            {
                "....UUUU",
                "OOOOUUUU",
                "OOOOUUUU",
            }, "OU", problems);

            Assert.IsEmpty(problems);
            Assert.AreEqual(2, towers.Count);
            Assert.AreEqual('U', towers[0].Kind);
            Assert.AreEqual(2, towers[0].TopY);
            Assert.AreEqual('O', towers[1].Kind);
            Assert.AreEqual(1, towers[1].TopY);
            Assert.AreEqual(0, towers[1].BottomY);
        }

        [Test]
        public void WrongWidth_IsReported()
        {
            var problems = new List<string>();
            List<LandmarkTowerPlanner.Tower> towers = LandmarkTowerPlanner.Find(new[] { ".OOO....", ".OOO...." }, "OU", problems);

            Assert.IsEmpty(towers);
            Assert.AreEqual(2, problems.Count);
        }

        [Test]
        public void ShiftedRow_IsReported()
        {
            var problems = new List<string>();
            List<LandmarkTowerPlanner.Tower> towers = LandmarkTowerPlanner.Find(new[] { "OOOO....", ".OOOO..." }, "OU", problems);

            Assert.AreEqual(1, towers.Count);
            Assert.AreEqual(towers[0].TopY, towers[0].BottomY, "the tower stops at its last straight row");
            Assert.AreEqual(1, problems.Count);
        }
    }
}
