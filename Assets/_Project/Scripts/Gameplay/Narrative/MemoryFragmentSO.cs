using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// One page of Iris's journal (02_Story section 9): a title and 3–6 short sentences, found as an
    /// optional pickup in one level. One asset per page in Data/Fragments, named FRG_&lt;number&gt;, listed in
    /// order in the FragmentCatalog. The save file stores <see cref="Id"/>, never the asset name.
    /// </summary>
    [CreateAssetMenu(fileName = "FRG_", menuName = "EchoGame/Narrative/Memory Fragment")]
    public class MemoryFragmentSO : ScriptableObject
    {
        /// <summary>Rough limit for one journal page; the journal also warns when the text really overflows.</summary>
        public const int MaxBodyCharacters = 480;

        [Tooltip("Stable id stored in the save file, e.g. \"frag_01\". Never change it after release.")]
        [SerializeField] private string _id = "";
        [Tooltip("Order in the journal, from 1.")]
        [SerializeField, Min(1)] private int _number = 1;
        [Tooltip("Page title, e.g. \"Day One\".")]
        [SerializeField] private string _title = "";
        [Tooltip("Level id where it is found, same as LevelDataSO Level Id, e.g. \"1-01\".")]
        [SerializeField] private string _levelId = "";
        [Tooltip("The journal page, 3–6 short sentences in Iris's voice (02_Story section 7).")]
        [SerializeField, TextArea(4, 10)] private string _body = "";

        public string Id => _id;
        public int Number => _number;
        public string Title => _title;
        public string LevelId => _levelId;
        public string Body => _body;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_id))
            {
                Debug.LogWarning($"{name}: the fragment has no Id, so it cannot be saved.", this);
            }

            if (_body != null && _body.Length > MaxBodyCharacters)
            {
                Debug.LogWarning($"{name}: the page is {_body.Length} characters, more than {MaxBodyCharacters}. Shorten it so it fits the journal.", this);
            }
        }
    }
}
