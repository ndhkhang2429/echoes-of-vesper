namespace EchoGame.Gameplay.Player
{
    /// <summary>Standing still on the ground.</summary>
    public sealed class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Idle;

        public override PlayerState CheckTransitions()
        {
            if (!Controller.IsGrounded)
            {
                return Controller.IsRising ? Controller.JumpState : Controller.FallState;
            }

            return Controller.IsMovingHorizontally ? Controller.RunState : this;
        }
    }

    /// <summary>Moving along the ground.</summary>
    public sealed class PlayerRunState : PlayerState
    {
        public PlayerRunState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Run;

        public override PlayerState CheckTransitions()
        {
            if (!Controller.IsGrounded)
            {
                // Walking off a ledge falls; only a real take-off counts as a jump.
                return Controller.IsRising ? Controller.JumpState : Controller.FallState;
            }

            return Controller.IsMovingHorizontally ? this : Controller.IdleState;
        }
    }

    /// <summary>Airborne and moving up.</summary>
    public sealed class PlayerJumpState : PlayerState
    {
        public PlayerJumpState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Jump;

        public override PlayerState CheckTransitions()
        {
            if (Controller.IsGrounded)
            {
                return Controller.GroundedState;
            }

            return Controller.IsRising ? this : Controller.FallState;
        }
    }

    /// <summary>Airborne and moving down.</summary>
    public sealed class PlayerFallState : PlayerState
    {
        public PlayerFallState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Fall;

        public override PlayerState CheckTransitions()
        {
            if (Controller.IsGrounded)
            {
                return Controller.GroundedState;
            }

            // Coyote jump: take-off straight from a fall.
            return Controller.IsRising ? Controller.JumpState : this;
        }
    }

    /// <summary>Killed by a hazard. Ignores input until the run is reset.</summary>
    public sealed class PlayerDeadState : PlayerState
    {
        public PlayerDeadState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Dead;

        public override bool AcceptsInput => false;

        public override void Enter()
        {
            Controller.StopMotor();
        }

        public override PlayerState CheckTransitions()
        {
            return this;
        }
    }

    /// <summary>Reached the exit gate. Stands still and ignores input until the level restarts.</summary>
    public sealed class PlayerFinishedState : PlayerState
    {
        public PlayerFinishedState(PlayerController controller) : base(controller) { }

        public override PlayerStateId Id => PlayerStateId.Finished;

        public override bool AcceptsInput => false;

        public override void Enter()
        {
            Controller.StopMotor();
        }

        public override PlayerState CheckTransitions()
        {
            // After the exit gate's E (task 4.1c): walk to the gate's centre, then stand still.
            Controller.TickExitWalk();
            return this;
        }
    }
}
