using TankVsMonsters.Levels;
using TankVsMonsters.Settings;

namespace TankVsMonsters.Navigation
{
    public static class MenuNavigator
    {
        public static void LoadMainMenu()
        {
            SceneLoader.Load(DefaultGameSettings.MainMenuSceneName);
        }

        public static void LoadSettingsMenu()
        {
            SceneLoader.Load(DefaultGameSettings.SettingsSceneName);
        }

        public static void LoadLevelSelect()
        {
            SceneLoader.Load(DefaultGameSettings.LevelSelectSceneName);
        }

        public static void LoadLevel(LevelDescriptor level)
        {
            if (level == null || level.IsPlayable == false)
            {
                return;
            }

            SceneLoader.Load(level.SceneName);
        }
    }
}