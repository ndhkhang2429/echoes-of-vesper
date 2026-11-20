namespace EchoGame.Gameplay.Level
{
    /// <summary>Before Start: the level has not captured its starting state yet.</summary>
    public sealed class LevelLoadingState : LevelState
    {
        public LevelLoadingState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.Loading;
    }

    /// <summary>
    /// Everything is in its starting state. The first run starts on the next physics step,
    /// or, after a scene transition, once the screen has finished fading in.
    /// Gameplay input is off while waiting, so Wren cannot move before tick 0.
    /// On entering it starts the level preview flyover (task 4.1b); the world is frozen while it plays
    /// (no physics step, so FixedTick does not even run), and the first run starts on the step after it ends.
    /// </summary>
    public sealed class LevelReadyState : LevelState
    {
        public LevelReadyState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.Ready;

        public override void Enter()
        {
            Manager.SetGameplayInput(false);
            Manager.BeginPreview();
        }

        public override LevelState FixedTick()
        {
            return Manager.IsSceneTransitioning || Manager.IsPreviewing ? this : Manager.RunningState;
        }

        public override void Exit()
        {
            // Anything that moved while waiting (an Always On platform, an enemy on patrol, Wren falling onto the
            // floor) goes back to its starting state, so run 1 starts exactly like every later run (task 3.2).
            Manager.ResetLevel();
            Manager.SetGameplayInput(true);
        }
    }

    /// <summary>A run is being played and recorded.</summary>
    public sealed class LevelRunningState : LevelState
    {
        public LevelRunningState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.Running;

        public override void Enter()
        {
            Manager.BeginRun();
        }

        public override LevelState FixedTick()
        {
            if (Manager.IsOutOfTime)
            {
                Manager.SetEndRequest(RunEndReason.TimeUp, 0);
                return Manager.EndingRunState;
            }

            return this;
        }
    }

    /// <summary>
    /// The run is over but still recording, e.g. while Wren lies dead.
    /// Waits the requested number of whole ticks, then resets on a tick boundary.
    /// </summary>
    public sealed class LevelEndingRunState : LevelState
    {
        private int _ticksLeft;

        public LevelEndingRunState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.EndingRun;

        public override void Enter()
        {
            _ticksLeft = Manager.EndDelayTicks;
        }

        public override LevelState FixedTick()
        {
            if (_ticksLeft > 0)
            {
                _ticksLeft--;
                return this;
            }

            return Manager.ResettingState;
        }
    }

    /// <summary>
    /// Ends the recording, puts every IResettable back, then starts the next run
    /// in the same physics step, so nothing moves in between.
    /// </summary>
    public sealed class LevelResettingState : LevelState
    {
        public LevelResettingState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.Resetting;

        public override void Enter()
        {
            Manager.FinishRun();
            Manager.ResetLevel();
        }

        public override LevelState FixedTick()
        {
            return Manager.RunningState;
        }
    }

    /// <summary>
    /// Wren reached the exit gate. Recording has stopped and Wren stands still; echoes keep replaying.
    /// Gameplay input is off (no R, Esc or J): the results screen decides what happens next and calls
    /// LevelManager.RequestRestart for Replay.
    /// </summary>
    public sealed class LevelCompletedState : LevelState
    {
        public LevelCompletedState(LevelManager manager) : base(manager) { }

        public override LevelStateId Id => LevelStateId.Completed;

        public override void Enter()
        {
            Manager.SetGameplayInput(false);
            Manager.CompleteLevel();
        }

        public override void Exit()
        {
            Manager.SetGameplayInput(true);
        }
    }
}
