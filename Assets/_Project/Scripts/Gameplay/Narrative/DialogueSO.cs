using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// A short conversation shown in the dialogue box: an ARC terminal or a level's opening lines
    /// (02_Story section 6). One asset per conversation, in Data/Dialogue, named DLG_&lt;level&gt;_&lt;name&gt;.
    /// </summary>
    [CreateAssetMenu(fileName = "DLG_", menuName = "EchoGame/Narrative/Dialogue")]
    public class DialogueSO : ScriptableObject
    {
        /// <summary>
        /// Rough limit for one box: about 3 lines of the body font. The dialogue box also warns at
        /// runtime when a line really wraps to more than 3 lines.
        /// </summary>
        public const int MaxCharactersPerLine = 180;

        [Tooltip("Stable id, e.g. \"1-02_Recorder\". Kept for the save file and logs; never change it after release.")]
        [SerializeField] private string _id = "";
        [SerializeField] private DialogueLine[] _lines = new DialogueLine[0];

        public string Id => _id;
        public int LineCount => _lines.Length;

        public DialogueLine GetLine(int index)
        {
            return _lines[index];
        }

        private void OnValidate()
        {
            for (int i = 0; i < _lines.Length; i++)
            {
                if (_lines[i].Speaker == null)
                {
                    Debug.LogWarning($"{name}: line {i + 1} has no speaker.", this);
                }

                if (_lines[i].Text != null && _lines[i].Text.Length > MaxCharactersPerLine)
                {
                    Debug.LogWarning($"{name}: line {i + 1} is {_lines[i].Text.Length} characters, " +
                                     $"more than {MaxCharactersPerLine}. Split it so it fits in 3 lines.", this);
                }
            }
        }
    }
}
