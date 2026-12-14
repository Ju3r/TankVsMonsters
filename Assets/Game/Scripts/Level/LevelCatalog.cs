using System.Collections.Generic;
using UnityEngine;

namespace TankVsMonsters.Levels
{
    [CreateAssetMenu(fileName = FileName, menuName = MenuName)]
    public class LevelCatalog : ScriptableObject
    {
        public const string LevelsFieldName = nameof(_levels);

        private const string FileName = "LevelCatalog";
        private const string MenuName = "Game/Level Catalog";

        [SerializeField] private List<LevelDescriptor> _levels = new();

        public int Count => _levels?.Count ?? 0;

        public LevelDescriptor GetLevel(int index)
        {
            if (_levels == null || index < 0 || index >= _levels.Count)
            {
                return null;
            }

            return _levels[index];
        }

        public int GetLevelIndex(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName) || _levels == null)
            {
                return -1;
            }

            for (int i = 0; i < _levels.Count; i++)
            {
                if (_levels[i] != null && _levels[i].SceneName == sceneName)
                {
                    return i;
                }
            }

            return -1;
        }

        public List<LevelDescriptor> BuildLevels()
        {
            List<LevelDescriptor> result = new(Count);

            if (_levels == null)
            {
                return result;
            }

            foreach (LevelDescriptor level in _levels)
            {
                if (level != null)
                {
                    result.Add(level);
                }
            }

            return result;
        }
    }
}