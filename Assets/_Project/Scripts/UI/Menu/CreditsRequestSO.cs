using System;
using UnityEngine;

namespace EchoGame.UI.Menu
{
    /// <summary>
    /// A one-shot note carried from the ending to the main menu (task 4.4): the ending card calls Request()
    /// before it loads MainMenu, and MainMenuPresenter calls Consume() in Start to open the credits instead of
    /// the title. Not saved: the field is runtime only and Consume() clears it.
    /// </summary>
    [CreateAssetMenu(fileName = "CreditsRequest", menuName = "EchoGame/UI/Credits Request")]
    public class CreditsRequestSO : ScriptableObject
    {
        [NonSerialized] private bool _isPending;

        public void Request()
        {
            _isPending = true;
        }

        /// <summary>True once after Request(); false after that.</summary>
        public bool Consume()
        {
            bool wasPending = _isPending;
            _isPending = false;
            return wasPending;
        }

        // Cleared whenever the asset loads. Normally Consume() clears it right after the ending loads MainMenu.
        private void OnEnable()
        {
            _isPending = false;
        }
    }
}
