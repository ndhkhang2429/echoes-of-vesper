using System;
using UnityEngine;
using UnityEngine.UI;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// The controls screen (task 2.16, asked for after the first playtest): a fixed list of every key and
    /// what it does, and Back. Used by both the main menu and the pause menu, like SettingsMenu.
    /// The list itself is plain text built by ControlsScreenBuilder; this only shows, hides and reports Back.
    /// </summary>
    public class ControlsMenu : MonoBehaviour
    {
        [SerializeField] private MenuScreen _screen;
        [SerializeField] private Button _backButton;

        /// <summary>Raised after the screen closes (Back or Esc).</summary>
        public event Action Closed;

        public bool IsOpen => _screen != null && _screen.IsShown;

        private void Awake()
        {
            if (_screen == null || _backButton == null)
            {
                Debug.LogError($"{nameof(ControlsMenu)} needs its Screen and the Back button.", this);
                enabled = false;
                return;
            }

            _backButton.onClick.AddListener(Close);
        }

        private void Update()
        {
            if (_screen.IsShown)
            {
                _screen.KeepSelection();
            }
        }

        public void Open()
        {
            if (enabled)
            {
                _screen.Show();
            }
        }

        /// <summary>Hides the screen and raises Closed. Does nothing if it is not open.</summary>
        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            _screen.Hide();
            Closed?.Invoke();
        }
    }
}
