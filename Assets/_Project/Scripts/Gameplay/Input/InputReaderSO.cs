using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoGame.Gameplay.Input
{
    /// <summary>
    /// Single entry point for player input. Wraps the generated EchoInputActions
    /// and re-raises each action as a plain C# event, so gameplay code never
    /// touches the Input System directly.
    /// </summary>
    [CreateAssetMenu(fileName = "InputReader", menuName = "EchoGame/Input/Input Reader")]
    public class InputReaderSO : ScriptableObject, EchoInputActions.IGameplayActions
    {
        private EchoInputActions _actions;

        /// <summary>Raised when the horizontal axis changes. Value in [-1, 1].</summary>
        public event Action<float> OnMoveChanged;
        public event Action OnJumpPressed;
        public event Action OnJumpReleased;
        public event Action OnInteractPressed;
        public event Action OnEndRunPressed;
        public event Action OnDeleteEchoPressed;
        public event Action OnRestartPressed;
        public event Action OnPausePressed;

        /// <summary>Latest horizontal axis value, for polling once per tick.</summary>
        public float MoveValue { get; private set; }

        private void OnEnable()
        {
            if (_actions == null)
            {
                _actions = new EchoInputActions();
                _actions.Gameplay.AddCallbacks(this);
            }

            EnableGameplayInput();
        }

        private void OnDisable()
        {
            if (_actions == null)
            {
                return;
            }

            _actions.Gameplay.RemoveCallbacks(this);
            _actions.Disable();
            if (Application.isPlaying)
            {
                _actions.Dispose();
            }
            else
            {
                DestroyImmediate(_actions.asset);
            }
            _actions = null;
        }

        /// <summary>Turns on the Gameplay action map.</summary>
        public void EnableGameplayInput()
        {
            _actions.Gameplay.Enable();
        }

        /// <summary>Turns off the Gameplay action map and clears the held axis.</summary>
        public void DisableGameplayInput()
        {
            _actions.Gameplay.Disable();
            MoveValue = 0f;
        }

        // IGameplayActions callbacks (called by the generated class).

        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                return;
            }

            // Canceled reads 0, so releasing the key or stick resets the axis.
            MoveValue = context.ReadValue<float>();
            OnMoveChanged?.Invoke(MoveValue);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnJumpPressed?.Invoke();
            }
            else if (context.canceled)
            {
                OnJumpReleased?.Invoke();
            }
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnInteractPressed?.Invoke();
            }
        }

        public void OnEndRun(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnEndRunPressed?.Invoke();
            }
        }

        public void OnDeleteEcho(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnDeleteEchoPressed?.Invoke();
            }
        }

        public void OnRestart(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnRestartPressed?.Invoke();
            }
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnPausePressed?.Invoke();
            }
        }
    }
}