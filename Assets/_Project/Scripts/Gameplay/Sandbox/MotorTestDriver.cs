using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Input;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: turns input into commands and runs them on a CharacterMotor.
    /// Replaced by PlayerController in task 1.5.
    /// </summary>
    public class MotorTestDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private CharacterMotor _motor;

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnMoveChanged += HandleMove;
            _inputReader.OnJumpPressed += HandleJumpPressed;
            _inputReader.OnJumpReleased += HandleJumpReleased;
        }

        private void OnDisable()
        {
            _inputReader.OnMoveChanged -= HandleMove;
            _inputReader.OnJumpPressed -= HandleJumpPressed;
            _inputReader.OnJumpReleased -= HandleJumpReleased;
        }

        private void HandleMove(float value)
        {
            MoveCommand.FromAxis(value).Execute(_motor);
        }

        private void HandleJumpPressed()
        {
            JumpPressCommand.Instance.Execute(_motor);
        }

        private void HandleJumpReleased()
        {
            JumpReleaseCommand.Instance.Execute(_motor);
        }
    }
}
