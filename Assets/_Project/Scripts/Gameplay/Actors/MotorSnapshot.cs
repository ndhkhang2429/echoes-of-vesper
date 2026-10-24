using UnityEngine;

namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Everything that decides how a CharacterMotor moves on its next tick.
    /// Memento: the motor captures and restores it, so an echo can start a replay
    /// from exactly the state the player started the run in.
    /// </summary>
    public readonly struct MotorSnapshot
    {
        public readonly Vector2 Position;
        public readonly Vector2 Velocity;
        public readonly float MoveInput;
        public readonly bool IsJumpHeld;
        public readonly bool IsJumping;
        public readonly int CoyoteTicksLeft;
        public readonly int JumpBufferTicksLeft;
        public readonly int FacingDirection;

        internal MotorSnapshot(
            Vector2 position,
            Vector2 velocity,
            float moveInput,
            bool isJumpHeld,
            bool isJumping,
            int coyoteTicksLeft,
            int jumpBufferTicksLeft,
            int facingDirection)
        {
            Position = position;
            Velocity = velocity;
            MoveInput = moveInput;
            IsJumpHeld = isJumpHeld;
            IsJumping = isJumping;
            CoyoteTicksLeft = coyoteTicksLeft;
            JumpBufferTicksLeft = jumpBufferTicksLeft;
            FacingDirection = facingDirection;
        }
    }
}
