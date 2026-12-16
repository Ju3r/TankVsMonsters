using TankVsMonsters.Economy;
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
            ChangeScene(SceneManager.GetActiveScene().name);
        }

        public void LoadNext()
        {
            ChangeScene(GetNextSceneName());
        }

        public void LoadMenu()
        {
            ChangeScene(_menuSceneName);
        }

        private void ChangeScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName) || PlatformStore.IsBusy)
            {
                return;
            }

            const int secondLevelIndex = 1;

            if (LevelCatalogIndex.CurrentLevelIndex >= secondLevelIndex && PlayerProgress.GetStars(secondLevelIndex) > 0)
            {
                PlatformStore.ShowInterstitial(() => SceneLoader.Load(sceneName));

                return;
            }

            SceneLoader.Load(sceneName);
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