using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class CommandTests
    {
        /// <summary>Fake target that just remembers what was called.</summary>
        private class FakeControllable : IControllable
        {
            public float MoveInput;
            public int JumpPresses;
            public int JumpReleases;
            public int Interacts;

            public void SetMoveInput(float x) => MoveInput = x;
            public void PressJump() => JumpPresses++;
            public void ReleaseJump() => JumpReleases++;
            public void Interact() => Interacts++;
        }

        private FakeControllable _target;

        [SetUp]
        public void SetUp()
        {
            _target = new FakeControllable();
        }

        [TestCase(-1f, -1f)]
        [TestCase(-0.7f, -1f)]
        [TestCase(-0.2f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(0.3f, 0f)]
        [TestCase(0.8f, 1f)]
        [TestCase(1f, 1f)]
        public void MoveCommand_FromAxis_SnapsToDigitalDirection(float axis, float expected)
        {
            MoveCommand.FromAxis(axis).Execute(_target);

            Assert.AreEqual(expected, _target.MoveInput);
        }

        [Test]
        public void MoveCommand_FromAxis_ReusesCachedInstances()
        {
            Assert.AreSame(MoveCommand.Right, MoveCommand.FromAxis(0.9f));
            Assert.AreSame(MoveCommand.Left, MoveCommand.FromAxis(-0.9f));
            Assert.AreSame(MoveCommand.Stop, MoveCommand.FromAxis(0f));
        }

        [Test]
        public void ButtonCommands_CallMatchingMethodOnce()
        {
            JumpPressCommand.Instance.Execute(_target);
            JumpReleaseCommand.Instance.Execute(_target);
            InteractCommand.Instance.Execute(_target);

            Assert.AreEqual(1, _target.JumpPresses);
            Assert.AreEqual(1, _target.JumpReleases);
            Assert.AreEqual(1, _target.Interacts);
        }

        [Test]
        public void SameCommandList_ReplaysToSameResult()
        {
            // The core echo idea: one list of commands, two targets, identical outcome.
            ICommand[] run = { MoveCommand.Right, JumpPressCommand.Instance, JumpReleaseCommand.Instance, MoveCommand.Stop };
            var echo = new FakeControllable();

            foreach (ICommand command in run)
            {
                command.Execute(_target);
                command.Execute(echo);
            }

            Assert.AreEqual(_target.MoveInput, echo.MoveInput);
            Assert.AreEqual(_target.JumpPresses, echo.JumpPresses);
            Assert.AreEqual(_target.JumpReleases, echo.JumpReleases);
        }
    }
}