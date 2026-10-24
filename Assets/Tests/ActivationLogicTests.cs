using EchoGame.Gameplay.Puzzle;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    public class ActivationLogicTests
    {
        private AndActivationLogicSO _and;
        private OrActivationLogicSO _or;
        private ToggleActivationLogicSO _toggle;

        [SetUp]
        public void SetUp()
        {
            _and = ScriptableObject.CreateInstance<AndActivationLogicSO>();
            _or = ScriptableObject.CreateInstance<OrActivationLogicSO>();
            _toggle = ScriptableObject.CreateInstance<ToggleActivationLogicSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_and);
            Object.DestroyImmediate(_or);
            Object.DestroyImmediate(_toggle);
        }

        [Test]
        public void And_IsOnOnlyWhenEverySourceIsOn()
        {
            Assert.IsFalse(_and.Evaluate(0, 2, false, false));
            Assert.IsFalse(_and.Evaluate(1, 2, true, false));
            Assert.IsTrue(_and.Evaluate(2, 2, true, false));
            Assert.IsFalse(_and.Evaluate(1, 2, false, true));
        }

        [Test]
        public void And_WithNoSources_IsOff()
        {
            Assert.IsFalse(_and.EvaluateStart(0, 0));
        }

        [Test]
        public void Or_IsOnWhileAnySourceIsOn()
        {
            Assert.IsFalse(_or.Evaluate(0, 2, false, true));
            Assert.IsTrue(_or.Evaluate(1, 2, true, false));
            Assert.IsTrue(_or.Evaluate(1, 2, false, true));
            Assert.IsTrue(_or.Evaluate(2, 2, true, true));
        }

        [Test]
        public void Toggle_FlipsOnEachTurnOn_IgnoresTurnOff()
        {
            bool state = _toggle.EvaluateStart(0, 1);
            Assert.IsFalse(state);

            state = _toggle.Evaluate(1, 1, true, state);
            Assert.IsTrue(state, "First press turns it on.");

            state = _toggle.Evaluate(0, 1, false, state);
            Assert.IsTrue(state, "Releasing changes nothing.");

            state = _toggle.Evaluate(1, 1, true, state);
            Assert.IsFalse(state, "Second press turns it off.");
        }

        [Test]
        public void StartState_MatchesSourcesAtLoad()
        {
            Assert.IsFalse(_or.EvaluateStart(0, 1));
            Assert.IsTrue(_or.EvaluateStart(1, 1));
            Assert.IsFalse(_toggle.EvaluateStart(1, 1), "Toggle always starts off.");
        }
    }
}
