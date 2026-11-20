using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace EchoGame.Gameplay.Input
{
    /// <summary>
    /// Single entry point for player input. Wraps the generated EchoInputActions
    /// and re-raises each action as a plain C# event, so gameplay code never
    /// touches the Input System directly.
    /// The Dev map (debug tools) is separate from Gameplay, so it keeps working
    /// while gameplay input is off (e.g. after death or in menus).
    /// The Dialogue map (advance the dialogue box) is only on while a dialogue is open, and Gameplay is
    /// off then, so E / Space that advance the text never reach Wren.
    /// The Journal map (choose a page, close) works the same way while the journal is open.
    /// The Menu map (Back) is on while a menu is shown; moving and choosing in menus goes through the
    /// EventSystem's own UI input module in the Boot scene.
    /// "Any button" (skip the level preview, task 4.1b) is not an action map: it listens to every key,
    /// mouse and gamepad button, and is only on while the preview plays.
    /// </summary>
    [CreateAssetMenu(fileName = "InputReader", menuName = "EchoGame/Input/Input Reader")]
    public class InputReaderSO : ScriptableObject, EchoInputActions.IGameplayActions, EchoInputActions.IDevActions,
        EchoInputActions.IDialogueActions, EchoInputActions.IJournalActions, EchoInputActions.IMenuActions
    {
        private EchoInputActions _actions;
        private IDisposable _anyButtonListener;

        /// <summary>Raised when the horizontal axis changes. Value in [-1, 1].</summary>
        public event Action<float> OnMoveChanged;
        public event Action OnJumpPressed;
        public event Action OnJumpReleased;
        public event Action OnInteractPressed;
        public event Action OnEndRunPressed;
        public event Action OnDeleteEchoPressed;
        public event Action OnRestartPressed;
        public event Action OnPausePressed;

        /// <summary>Gameplay map: open Iris's journal (J / Tab).</summary>
        public event Action OnOpenJournalPressed;

        /// <summary>Dev map: show or hide the debug overlay.</summary>
        public event Action OnToggleOverlayPressed;

        /// <summary>Dev map: reload the current scene through the scene service.</summary>
        public event Action OnReloadScenePressed;

        /// <summary>Dialogue map: show the whole line, or go to the next one.</summary>
        public event Action OnAdvanceDialoguePressed;

        /// <summary>Journal map: select the page above.</summary>
        public event Action OnPreviousEntryPressed;

        /// <summary>Journal map: select the page below.</summary>
        public event Action OnNextEntryPressed;

        /// <summary>Journal map: close the journal (J / Tab / Esc).</summary>
        public event Action OnCloseJournalPressed;

        /// <summary>Menu map: leave the current menu screen (Esc / Backspace).</summary>
        public event Action OnMenuBackPressed;

        /// <summary>Any key, mouse or gamepad button was pressed while any-button input is on (skips the level preview).</summary>
        public event Action OnAnyButtonPressed;

        /// <summary>Latest horizontal axis value, for polling once per tick.</summary>
        public float MoveValue { get; private set; }

        private void OnEnable()
        {
            if (_actions == null)
            {
                _actions = new EchoInputActions();
                _actions.Gameplay.AddCallbacks(this);
                _actions.Dev.AddCallbacks(this);
                _actions.Dialogue.AddCallbacks(this);
                _actions.Journal.AddCallbacks(this);
                _actions.Menu.AddCallbacks(this);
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
            _actions.Dev.RemoveCallbacks(this);
            _actions.Dialogue.RemoveCallbacks(this);
            _actions.Journal.RemoveCallbacks(this);
            _actions.Menu.RemoveCallbacks(this);
            _actions.Disable();
            DisableAnyButtonInput();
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

        /// <summary>Turns on the Dev action map (debug tools). Not affected by DisableGameplayInput.</summary>
        public void EnableDevInput()
        {
            _actions.Dev.Enable();
        }

        /// <summary>
        /// Turns on the Dialogue action map. A key already held when it turns on (the E that opened
        /// the terminal) does not count as a press; it must be pressed again.
        /// </summary>
        public void EnableDialogueInput()
        {
            _actions.Dialogue.Enable();
        }

        /// <summary>Turns off the Dialogue action map.</summary>
        public void DisableDialogueInput()
        {
            _actions.Dialogue.Disable();
        }

        /// <summary>
        /// Turns on the Journal action map. Like the Dialogue map, the J still held from opening the
        /// journal does not count as a press, so it does not close it again at once.
        /// </summary>
        public void EnableJournalInput()
        {
            _actions.Journal.Enable();
        }

        /// <summary>Turns off the Journal action map.</summary>
        public void DisableJournalInput()
        {
            _actions.Journal.Disable();
        }

        /// <summary>
        /// Turns on the Menu action map. Like the other overlay maps, the Esc still held from opening
        /// the pause menu does not count as a press, so it does not close the menu again at once.
        /// </summary>
        public void EnableMenuInput()
        {
            _actions.Menu.Enable();
        }

        /// <summary>Turns off the Menu action map.</summary>
        public void DisableMenuInput()
        {
            _actions.Menu.Disable();
        }

        /// <summary>
        /// Starts listening to every button (any key, mouse button, gamepad button). Only a new press counts:
        /// a key still held from the menu does not. Subscribes once, so it allocates once per level, not per frame.
        /// </summary>
        public void EnableAnyButtonInput()
        {
            if (_anyButtonListener == null)
            {
                _anyButtonListener = InputSystem.onAnyButtonPress.Call(HandleAnyButtonPress);
            }
        }

        /// <summary>Stops listening to every button.</summary>
        public void DisableAnyButtonInput()
        {
            if (_anyButtonListener != null)
            {
                _anyButtonListener.Dispose();
                _anyButtonListener = null;
            }
        }

        private void HandleAnyButtonPress(InputControl control)
        {
            OnAnyButtonPressed?.Invoke();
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

        public void OnOpenJournal(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnOpenJournalPressed?.Invoke();
            }
        }

        // IDevActions callbacks.

        public void OnToggleOverlay(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnToggleOverlayPressed?.Invoke();
            }
        }

        public void OnReloadScene(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnReloadScenePressed?.Invoke();
            }
        }

        // IDialogueActions callbacks.

        public void OnAdvance(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnAdvanceDialoguePressed?.Invoke();
            }
        }

        // IJournalActions callbacks.

        public void OnPreviousEntry(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnPreviousEntryPressed?.Invoke();
            }
        }

        public void OnNextEntry(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnNextEntryPressed?.Invoke();
            }
        }

        public void OnCloseJournal(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnCloseJournalPressed?.Invoke();
            }
        }

        // IMenuActions callbacks.

        public void OnBack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnMenuBackPressed?.Invoke();
            }
        }
    }
}
