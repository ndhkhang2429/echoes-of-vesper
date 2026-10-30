using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// Every Memory Fragment in the game, in journal order (asset Data/Fragments/FragmentCatalog).
    /// The journal lists these, found or not, so the player sees how many pages are left.
    /// </summary>
    [CreateAssetMenu(fileName = "FragmentCatalog", menuName = "EchoGame/Narrative/Fragment Catalog")]
    public class MemoryFragmentCatalogSO : ScriptableObject
    {
        [SerializeField] private MemoryFragmentSO[] _fragments = new MemoryFragmentSO[0];

        public int Count => _fragments.Length;

        public MemoryFragmentSO Get(int index)
        {
            return _fragments[index];
        }

        /// <summary>Position of <paramref name="fragment"/> in the journal, or -1.</summary>
        public int IndexOf(MemoryFragmentSO fragment)
        {
            for (int i = 0; i < _fragments.Length; i++)
            {
                if (_fragments[i] == fragment)
                {
                    return i;
                }
            }

            return -1;
        }

        private void OnValidate()
        {
            for (int i = 0; i < _fragments.Length; i++)
            {
                if (_fragments[i] == null)
                {
                    Debug.LogWarning($"{name}: slot {i} is empty.", this);
                    continue;
                }

                for (int j = 0; j < i; j++)
                {
                    if (_fragments[j] != null && _fragments[j].Id == _fragments[i].Id)
                    {
                        Debug.LogWarning($"{name}: {_fragments[j].name} and {_fragments[i].name} share the id \"{_fragments[i].Id}\".", this);
                    }
                }
            }
        }
    }
}
