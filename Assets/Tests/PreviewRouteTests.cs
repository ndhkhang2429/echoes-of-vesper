using System.Collections.Generic;
using EchoGame.Gameplay.Level;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class PreviewRouteTests
    {
        private const float Tolerance = 0.0001f;
        private static readonly Rect Anywhere = new Rect(-1000f, -1000f, 2000f, 2000f);

        [Test]
        public void Route_GoesFromExit_ThroughPointsInOrder_ToWren()
        {
            // Exit on the right, Wren on the left: points are visited right to left, whatever their list order.
            var points = new List<Vector2> { new Vector2(20f, 0f), new Vector2(60f, 0f), new Vector2(40f, 0f) };
            var route = new List<Vector2>();
            PreviewRoute.Build(new Vector2(80f, 0f), Vector2.zero, points, Anywhere, 5f, route);

            Vector2[] expected = { new Vector2(80f, 0f), new Vector2(60f, 0f), new Vector2(40f, 0f), new Vector2(20f, 0f), Vector2.zero };
            Assert.AreEqual(expected.Length, route.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], route[i], $"stop {i}");
            }
        }

        [Test]
        public void PointsCloseToThePreviousStop_AreSkipped_AndWrenIsAlwaysLast()
        {
            var points = new List<Vector2> { new Vector2(78f, 0f), new Vector2(40f, 0f), new Vector2(2f, 0f) };
            var route = new List<Vector2>();
            PreviewRoute.Build(new Vector2(80f, 0f), Vector2.zero, points, Anywhere, 5f, route);

            Assert.AreEqual(3, route.Count);
            Assert.AreEqual(new Vector2(80f, 0f), route[0]);
            Assert.AreEqual(new Vector2(40f, 0f), route[1]);
            Assert.AreEqual(Vector2.zero, route[2]);
        }

        [Test]
        public void LevelSmallerThanTheView_CollapsesToOnePoint()
        {
            // 20 x 10 level, 24 x 13.5 view: the camera can only be at the centre, so the route has no length.
            Rect area = PreviewRoute.CameraCentres(new Rect(0f, 0f, 20f, 10f), new Vector2(24f, 13.5f));
            var route = new List<Vector2>();
            PreviewRoute.Build(new Vector2(18f, 2f), new Vector2(1f, 2f), new List<Vector2> { new Vector2(10f, 8f) }, area, 5f, route);

            Assert.AreEqual(0f, PreviewRoute.Length(route), Tolerance);
        }

        [Test]
        public void CameraCentres_KeepHalfAViewFromEachEdge()
        {
            Rect area = PreviewRoute.CameraCentres(new Rect(0f, 0f, 100f, 30f), new Vector2(24f, 13.5f));
            Assert.AreEqual(12f, area.xMin, Tolerance);
            Assert.AreEqual(88f, area.xMax, Tolerance);
            Assert.AreEqual(6.75f, area.yMin, Tolerance);
            Assert.AreEqual(23.25f, area.yMax, Tolerance);
        }

        [Test]
        public void Sample_WalksAlongTheSegments()
        {
            var route = new List<Vector2> { Vector2.zero, new Vector2(10f, 0f), new Vector2(10f, 10f) };
            Assert.AreEqual(20f, PreviewRoute.Length(route), Tolerance);
            Assert.AreEqual(new Vector2(5f, 0f), PreviewRoute.Sample(route, 5f));
            Assert.AreEqual(new Vector2(10f, 5f), PreviewRoute.Sample(route, 15f));
            Assert.AreEqual(new Vector2(10f, 10f), PreviewRoute.Sample(route, 99f));
            Assert.AreEqual(Vector2.zero, PreviewRoute.Sample(route, -1f));
        }

        [Test]
        public void TravelSeconds_StaysBetweenMinAndMax()
        {
            Assert.AreEqual(2f, PreviewRoute.TravelSeconds(28f, 14f, 1.5f, 7f), Tolerance);
            Assert.AreEqual(1.5f, PreviewRoute.TravelSeconds(5f, 14f, 1.5f, 7f), Tolerance);
            Assert.AreEqual(7f, PreviewRoute.TravelSeconds(500f, 14f, 1.5f, 7f), Tolerance);
        }

        [Test]
        public void Ease_StartsAndEndsSlowly()
        {
            Assert.AreEqual(0f, PreviewRoute.Ease(0f), Tolerance);
            Assert.AreEqual(0.5f, PreviewRoute.Ease(0.5f), Tolerance);
            Assert.AreEqual(1f, PreviewRoute.Ease(1f), Tolerance);
            Assert.Less(PreviewRoute.Ease(0.1f), 0.1f);
        }
    }
}
