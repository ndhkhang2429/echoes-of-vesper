using System;
using System.Collections.Generic;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class RecordingPlaybackTests
    {
        /// <summary>Fake target that logs each call with the tick it happened on.</summary>
        private class TickLogger : IControllable
        {
            public readonly List<string> Log = new List<string>();
            public int Tick;

            public void SetMoveInput(float x) => Log.Add($"{Tick}:Move{x}");
            public void PressJump() => Log.Add($"{Tick}:Press");
            public void ReleaseJump() => Log.Add($"{Tick}:Release");
            public void Interact() => Log.Add($"{Tick}:Interact");
        }

        private RecordingPlayback _playback;
        private TickLogger _target;

        [SetUp]
        public void SetUp()
        {
            _playback = new RecordingPlayback();
            _target = new TickLogger();
        }

        [Test]
        public void Step_RunsEachCommandOnItsTick_InRecordedOrder()
        {
            var recording = new Recording(8);
            recording.Add(0, MoveCommand.Right);
            recording.Add(2, JumpPressCommand.Instance);
            recording.Add(2, JumpReleaseCommand.Instance);
            recording.Add(4, MoveCommand.Stop);
            recording.Finish(5);

            _playback.Begin(recording);
            int steps = StepUntilFinished();

            Assert.AreEqual(6, steps, "One step per tick, 0..LastTick.");
            CollectionAssert.AreEqual(
                new[] { "0:Move1", "2:Press", "2:Release", "4:Move0" },
                _target.Log);
        }

        [Test]
        public void Step_AfterLastTick_ReturnsFalseAndDoesNothing()
        {
            var recording = new Recording(1);
            recording.Add(0, InteractCommand.Instance);
            recording.Finish(0);
            _playback.Begin(recording);

            Assert.IsTrue(_playback.Step(_target));
            Assert.IsTrue(_playback.IsFinished);
            Assert.IsFalse(_playback.Step(_target));
            Assert.AreEqual(1, _target.Log.Count);
        }

        [Test]
        public void Step_CommandOnLastTick_IsStillPlayed()
        {
            // A death stop recorded one tick after the last completed step.
            var recording = new Recording(1);
            recording.Add(41, MoveCommand.Stop);
            recording.Finish(40);

            _playback.Begin(recording);
            StepUntilFinished();

            CollectionAssert.AreEqual(new[] { "41:Move0" }, _target.Log);
        }

        [Test]
        public void Step_EmptyRecording_StillLastsTickCount()
        {
            var recording = new Recording(0);
            recording.Finish(3);

            _playback.Begin(recording);

            Assert.AreEqual(4, StepUntilFinished());
            Assert.AreEqual(0, _target.Log.Count);
        }

        [Test]
        public void Begin_Again_RestartsFromTickZero()
        {
            var recording = new Recording(1);
            recording.Add(1, JumpPressCommand.Instance);
            recording.Finish(2);

            _playback.Begin(recording);
            StepUntilFinished();
            _playback.Begin(recording);
            StepUntilFinished();

            CollectionAssert.AreEqual(new[] { "1:Press", "1:Press" }, _target.Log);
        }

        [Test]
        public void Begin_UnfinishedRecording_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _playback.Begin(new Recording(1)));
        }

        [Test]
        public void Begin_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _playback.Begin(null));
        }

        [Test]
        public void Nothing_Loaded_IsFinished()
        {
            Assert.IsTrue(_playback.IsFinished);
            Assert.IsFalse(_playback.Step(_target));
        }

        /// <summary>Steps like FixedUpdate would, tagging each call with its tick. Returns the step count.</summary>
        private int StepUntilFinished()
        {
            int steps = 0;
            _target.Tick = _playback.CurrentTick;
            while (_playback.Step(_target))
            {
                steps++;
                _target.Tick = _playback.CurrentTick;
            }

            return steps;
        }
    }
}
