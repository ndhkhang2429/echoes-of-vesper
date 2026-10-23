using EchoGame.Gameplay.Input;
using UnityEngine;

namespace EchoGame.Gameplay.Sandbox
{
    /// <summary>
    /// Sandbox-only: logs every action raised by the InputReaderSO.
    /// </summary>
    public class InputReaderTestLogger : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputReaderSO _inputReader;

        private void OnEnable()
        {
            _inputReader.EnableGameplayInput();
            _inputReader.OnMoveChanged += HandleMove;
            _inputReader.OnJumpPressed += HandleJumpPressed;
            _inputReader.OnJumpReleased += HandleJumpReleased;
            _inputReader.OnInteractPressed += HandleInteract;
            _inputReader.OnEndRunPressed += HandleEndRun;
            _inputReader.OnDeleteEchoPressed += HandleDeleteEcho;
            _inputReader.OnRestartPressed += HandleRestart;
            _inputReader.OnPausePressed += HandlePause;
        }

        private void OnDisable()
        {
            _inputReader.OnMoveChanged -= HandleMove;
            _inputReader.OnJumpPressed -= HandleJumpPressed;
            _inputReader.OnJumpReleased -= HandleJumpReleased;
            _inputReader.OnInteractPressed -= HandleInteract;
            _inputReader.OnEndRunPressed -= HandleEndRun;
            _inputReader.OnDeleteEchoPressed -= HandleDeleteEcho;
            _inputReader.OnRestartPressed -= HandleRestart;
            _inputReader.OnPausePressed -= HandlePause;
        }

        private void HandleMove(float value)
        {
            Debug.Log($"[Input] Move: {value:0.00}", this);
        }

        private void HandleJumpPressed()
        {
            Debug.Log("[Input] Jump pressed", this);
        }

        private void HandleJumpReleased()
        {
            Debug.Log("[Input] Jump released", this);
        }

        private void HandleInteract()
        {
            Debug.Log("[Input] Interact", this);
        }

        private void HandleEndRun()
        {
            Debug.Log("[Input] EndRun", this);
        }

        private void HandleDeleteEcho()
        {
            Debug.Log("[Input] DeleteEcho", this);
        }

        private void HandleRestart()
        {
            Debug.Log("[Input] Restart", this);
        }

        private void HandlePause()
        {
            Debug.Log("[Input] Pause", this);
        }
    }
}