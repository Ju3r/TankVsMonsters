using TankVsMonsters.Navigation;
using TankVsMonsters.Progress;
using TankVsMonsters.Settings;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TankVsMonsters.Levels
{
    [DisallowMultipleComponent]
    public class LevelNavigator : MonoBehaviour
    {
        [SerializeField] private string _menuSceneName = DefaultGameSettings.MainMenuSceneName;
        [SerializeField] private string _nextSceneName;
        [SerializeField] private LevelCatalog _catalog;

        public bool HasNext => string.IsNullOrEmpty(GetNextSceneName()) == false;

        private void Awake()
        {
            if (_catalog != null)
            {
                LevelCatalogIndex.Catalog = _catalog;
            }
        }

        public void Restart()
        {
            SceneLoader.Load(SceneManager.GetActiveScene().name);
        }

        public void LoadNext()
        {
            SceneLoader.Load(GetNextSceneName());
        }

        public void LoadMenu()
        {
            SceneLoader.Load(_menuSceneName);
        }

        private string GetNextSceneName()
        {
            if (string.IsNullOrEmpty(_nextSceneName) == false)
            {
                return _nextSceneName;
            }

            LevelDescriptor nextLevel = GetNextLevel();

            return nextLevel != null ? nextLevel.SceneName : null;
        }

        private LevelDescriptor GetNextLevel()
        {
            LevelCatalog catalog = _catalog != null ? _catalog : LevelCatalogIndex.Catalog;

            if (catalog == null)
            {
                return null;
            }

            int nextLevelIndex = catalog.GetLevelIndex(SceneManager.GetActiveScene().name) + 1;

            if (nextLevelIndex >= catalog.Count || PlayerProgress.IsUnlocked(nextLevelIndex) == false)
            {
                return null;
            }

            return catalog.GetLevel(nextLevelIndex);
        }
    }
}