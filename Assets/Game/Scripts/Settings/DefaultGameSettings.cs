using TankVsMonsters.Enums;

namespace TankVsMonsters.Settings
{
    public static class DefaultGameSettings
    {
        public const float VolumeEpsilon = 0.0001f;
        public const float DefaultMasterVolume = 1f;
        public const float DefaultMusicVolume = 0.8f;
        public const float DefaultSfxVolume = 1f;
        public const bool DefaultVibrationEnabled = true;
        public const Language DefaultLanguage = Language.English;

        public const string MainMenuSceneName = "MainMenu";
        public const string SettingsSceneName = "SettingsMenu";
        public const string LevelSelectSceneName = "LevelSelect";
    }
}