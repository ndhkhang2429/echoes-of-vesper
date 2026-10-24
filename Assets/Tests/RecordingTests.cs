using System;
using EchoGame.Gameplay.Commands;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class RecordingTests
    {
        private Recording _recording;

        [SetUp]
        public void SetUp()
        {
            _recording = new Recording(16);
        }

        [Test]
        public void Add_KeepsOrderAndTicks()
        {
            _recording.Add(0, MoveCommand.Right);
            _recording.Add(5, JumpPressCommand.Instance);
            _recording.Add(5, JumpReleaseCommand.Instance);
            _recording.Add(9, MoveCommand.Stop);

            Assert.AreEqual(4, _recording.Count);
            Assert.AreSame(MoveCommand.Right, _recording[0].Command);
            Assert.AreEqual(0, _recording[0].Tick);
            Assert.AreSame(JumpPressCommand.Instance, _recording[1].Command);
            Assert.AreSame(JumpReleaseCommand.Instance, _recording[2].Command);
            Assert.AreEqual(5, _recording[2].Tick);
            Assert.AreEqual(9, _recording[3].Tick);
        }

        [Test]
        public void Add_TickGoingBackwards_Throws()
        {
            _recording.Add(5, MoveCommand.Left);

            Assert.Throws<ArgumentOutOfRangeException>(() => _recording.Add(4, MoveCommand.Stop));
        }

        [Test]
        public void Add_NullCommand_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _recording.Add(0, null));
        }

        [Test]
        public void Finish_SetsLastTickAndLocks()
        {
            _recording.Add(3, MoveCommand.Right);
            _recording.Finish(120);

            Assert.IsTrue(_recording.IsFinished);
            Assert.AreEqual(120, _recording.LastTick);
            Assert.AreEqual(121, _recording.TickCount);
            Assert.Throws<InvalidOperationException>(() => _recording.Add(121, MoveCommand.Stop));
        }

        [Test]
        public void Finish_BeforeLastCommand_ExtendsToLastCommandTick()
        {
            // A death stop is stamped on the next tick, after the last completed step.
            _recording.Add(41, MoveCommand.Stop);
            _recording.Finish(40);

            Assert.AreEqual(41, _recording.LastTick);
        }

        [Test]
        public void Finish_Empty_LastTickIsNotNegative()
        {
            _recording.Finish(-1);

            Assert.AreEqual(0, _recording.Count);
            Assert.AreEqual(0, _recording.LastTick);
        }
    }
}
