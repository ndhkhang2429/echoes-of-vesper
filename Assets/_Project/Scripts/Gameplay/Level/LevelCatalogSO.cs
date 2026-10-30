using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Every level of the game in play order, grouped by area (GDD 8). The level select lists it and
    /// LevelProgress unlocks along it. One asset: Data/Levels/LevelCatalog. Only levels whose scene exists
    /// belong here; add a level when its scene is in the Scene List.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "EchoGame/Level/Level Catalog")]
    public class LevelCatalogSO : ScriptableObject
    {
        [Serializable]
        private class Area
        {
            [Tooltip("Area name shown to the player, e.g. \"The Undercity\".")]
            public string Name = "";
            public LevelDataSO[] Levels = new LevelDataSO[0];
        }

        [SerializeField] private Area[] _areas = new Area[0];

        // Flattened once, so lookups never allocate.
        [NonSerialized] private List<LevelDataSO> _levels;
        [NonSerialized] private List<string> _levelIds;
        [NonSerialized] private List<int> _areaOfLevel;

        public int Count
        {
            get
            {
                EnsureBuilt();
                return _levels.Count;
            }
        }

        /// <summary>Level ids in play order, for LevelProgress.</summary>
        public IReadOnlyList<string> LevelIds
        {
            get
            {
                EnsureBuilt();
                return _levelIds;
            }
        }

        public LevelDataSO Get(int index)
        {
            EnsureBuilt();
            return index >= 0 && index < _levels.Count ? _levels[index] : null;
        }

        public int IndexOf(LevelDataSO level)
        {
            EnsureBuilt();
            return level != null ? _levels.IndexOf(level) : -1;
        }

        /// <summary>Name of the area the level at <paramref name="index"/> belongs to.</summary>
        public string AreaNameOf(int index)
        {
            EnsureBuilt();
            return index >= 0 && index < _levels.Count ? _areas[_areaOfLevel[index]].Name : string.Empty;
        }

        private void OnEnable()
        {
            _levels = null;
        }

        private void OnValidate()
        {
            // Rebuild after an edit in the Inspector.
            _levels = null;
        }

        private void EnsureBuilt()
        {
            if (_levels != null)
            {
                return;
            }

            _levels = new List<LevelDataSO>();
            _levelIds = new List<string>();
            _areaOfLevel = new List<int>();
            for (int a = 0; a < _areas.Length; a++)
            {
                if (_areas[a] == null || _areas[a].Levels == null)
                {
                    continue;
                }

                foreach (LevelDataSO level in _areas[a].Levels)
                {
                    if (level == null)
                    {
                        Debug.LogWarning($"{name}: an empty level slot in area {a + 1}, skipped.", this);
                        continue;
                    }

                    if (_levels.Contains(level))
                    {
                        Debug.LogWarning($"{name}: {level.name} is listed twice, the second one is skipped.", this);
                        continue;
                    }

                    _levels.Add(level);
                    _levelIds.Add(level.LevelId);
                    _areaOfLevel.Add(a);
                }
            }
        }
    }
}
