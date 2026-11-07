using EchoGame.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class TargetSelectorTests
    {
        // Rejects any target left of x = 0 (stands in for a wall or a "same floor" rule).
        private sealed class RightSideOnly : ITargetFilter
        {
            public int Calls;

            public bool CanTarget(Vector2 eye, Vector2 target)
            {
                Calls++;
                return target.x >= 0f;
            }
        }

        [Test]
        public void Empty_FindsNothing()
        {
            var selector = new TargetSelector();
            Assert.IsFalse(selector.TryPickNearest(Vector2.zero, 10f, null, out _));
        }

        [Test]
        public void PicksNearest()
        {
            var selector = new TargetSelector();
            selector.Add(new Vector2(5f, 0f));
            selector.Add(new Vector2(2f, 0f));
            selector.Add(new Vector2(0f, 4f));

            Assert.IsTrue(selector.TryPickNearest(Vector2.zero, 10f, null, out Vector2 target));
            Assert.AreEqual(new Vector2(2f, 0f), target);
        }

        [Test]
        public void OutOfRange_FindsNothing_EdgeCounts()
        {
            var selector = new TargetSelector();
            selector.Add(new Vector2(6f, 0f));

            Assert.IsFalse(selector.TryPickNearest(Vector2.zero, 5.9f, null, out _));
            Assert.IsTrue(selector.TryPickNearest(Vector2.zero, 6f, null, out _));
        }

        [Test]
        public void Tie_FirstCandidateWins()
        {
            // Wren is always added first, so at equal distance Wren is picked over an echo, every time.
            var selector = new TargetSelector();
            selector.Add(new Vector2(-3f, 0f));
            selector.Add(new Vector2(3f, 0f));

            Assert.IsTrue(selector.TryPickNearest(Vector2.zero, 10f, null, out Vector2 target));
            Assert.AreEqual(new Vector2(-3f, 0f), target);
        }

        [Test]
        public void Filter_RejectsNearer_PicksFartherVisible()
        {
            var selector = new TargetSelector();
            selector.Add(new Vector2(-1f, 0f));
            selector.Add(new Vector2(4f, 0f));

            Assert.IsTrue(selector.TryPickNearest(Vector2.zero, 10f, new RightSideOnly(), out Vector2 target));
            Assert.AreEqual(new Vector2(4f, 0f), target);
        }

        [Test]
        public void Filter_OnlyAskedAboutCandidatesThatWouldWin()
        {
            var selector = new TargetSelector();
            selector.Add(new Vector2(1f, 0f));
            selector.Add(new Vector2(5f, 0f));
            selector.Add(new Vector2(20f, 0f));
            var filter = new RightSideOnly();

            selector.TryPickNearest(Vector2.zero, 10f, filter, out _);

            // (1, 0) accepted; (5, 0) is farther and (20, 0) out of range, so no more raycasts.
            Assert.AreEqual(1, filter.Calls);
        }

        [Test]
        public void Clear_RemovesCandidates()
        {
            var selector = new TargetSelector();
            selector.Add(Vector2.one);
            selector.Clear();

            Assert.AreEqual(0, selector.Count);
            Assert.IsFalse(selector.TryPickNearest(Vector2.zero, 10f, null, out _));
        }
    }
}
