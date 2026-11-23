using EchoGame.UI.Menu;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    /// <summary>Task 4.4: the credits text, the roll, and the one-shot request from the ending.</summary>
    public class CreditsTests
    {
        private static CreditsSection Section(string heading, string lines)
        {
            return new CreditsSection { Heading = heading, Lines = lines };
        }

        [Test]
        public void BuildText_HeadingInColour_LinesUnder_GapBetweenSections()
        {
            string text = CreditsMath.BuildText(new[] { Section("ART", "One\nTwo"), Section("MUSIC", "Three") }, "78DCFF");
            Assert.AreEqual("<color=#78DCFF>ART</color>\nOne\nTwo\n\n<color=#78DCFF>MUSIC</color>\nThree", text);
        }

        [Test]
        public void BuildText_SkipsEmptySections_AndTrimsEdges_KeepsInnerGap()
        {
            string text = CreditsMath.BuildText(new[]
            {
                Section("", ""),
                Section("  A ", "\n x \r\n\r\n y \n"),
                Section("", "Thanks"),
            }, "FFFFFF");
            Assert.AreEqual("<color=#FFFFFF>A</color>\nx\n\ny\n\nThanks", text);
        }

        [Test]
        public void BuildText_NullOrEmpty_GivesEmptyString()
        {
            Assert.AreEqual(string.Empty, CreditsMath.BuildText(null, "FFFFFF"));
            Assert.AreEqual(string.Empty, CreditsMath.BuildText(new CreditsSection[0], "FFFFFF"));
        }

        [Test]
        public void Advance_MovesUp_ThenRestartsUnderTheWindow()
        {
            Assert.AreEqual(5f, CreditsMath.Advance(0f, 5f, 300f, 140f), 1e-5f);
            Assert.AreEqual(300f, CreditsMath.Advance(299f, 1f, 300f, 140f), 1e-5f);
            Assert.AreEqual(-140f, CreditsMath.Advance(299f, 2f, 300f, 140f), 1e-5f);
            Assert.AreEqual(-139f, CreditsMath.Advance(-140f, 1f, 300f, 140f), 1e-5f);
        }

        [Test]
        public void Request_IsConsumedOnce()
        {
            var request = ScriptableObject.CreateInstance<CreditsRequestSO>();
            try
            {
                Assert.IsFalse(request.Consume());
                request.Request();
                Assert.IsTrue(request.Consume());
                Assert.IsFalse(request.Consume());
            }
            finally
            {
                Object.DestroyImmediate(request);
            }
        }
    }
}
