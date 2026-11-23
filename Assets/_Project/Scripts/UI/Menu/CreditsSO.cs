using System;
using UnityEngine;

namespace EchoGame.UI.Menu
{
    /// <summary>One block of the credits: a heading (may be empty) and its lines, one per line of the text box.</summary>
    [Serializable]
    public struct CreditsSection
    {
        [Tooltip("Drawn in the accent colour. Leave empty for a block without a heading.")]
        public string Heading;

        [Tooltip("One credit per line. Long lines wrap.")]
        [TextArea(1, 6)]
        public string Lines;
    }

    /// <summary>
    /// The credits text (task 4.4, from 05_Assets section 8), kept as data so a new asset or name is added in the
    /// Inspector without touching code. Read once by CreditsMenu when the screen is built.
    /// </summary>
    [CreateAssetMenu(fileName = "Credits", menuName = "EchoGame/UI/Credits")]
    public class CreditsSO : ScriptableObject
    {
        [SerializeField] private CreditsSection[] _sections = new CreditsSection[0];

        public CreditsSection[] Sections => _sections;

        /// <summary>Used by the editor builder to fill a new asset with the default credits.</summary>
        public void SetSections(CreditsSection[] sections)
        {
            _sections = sections ?? new CreditsSection[0];
        }
    }
}
