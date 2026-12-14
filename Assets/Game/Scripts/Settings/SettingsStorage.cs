using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Settings
{
    public static class SettingsStorage
    {
        private const string MasterVolumeKey = "Settings_MasterVolume";
        private const string MusicVolumeKey = "Settings_MusicVolume";
        private const string SfxVolumeKey = "Settings_SfxVolume";
        private const string VibrationKey = "Settings_Vibration";
        private const string LanguageKey = "Settings_Language";

        public static AudioVolumeSettings LoadAudio()
        {
            AudioVolumeSettings audio = new();

            audio.MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, DefaultGameSettings.DefaultMasterVolume);
            audio.MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, DefaultGameSettings.DefaultMusicVolume);
            audio.SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, DefaultGameSettings.DefaultSfxVolume);

            return audio;
        }

        public static void SaveAudio(AudioVolumeSettings audio)
        {
            if (audio == null)
            {
                return;
            }

            PlayerPrefs.SetFloat(MasterVolumeKey, audio.MasterVolume);
            PlayerPrefs.SetFloat(MusicVolumeKey, audio.MusicVolume);
            PlayerPrefs.SetFloat(SfxVolumeKey, audio.SfxVolume);
        }

        public static bool LoadVibration()
        {
            return PlayerPrefs.GetInt(VibrationKey, DefaultGameSettings.DefaultVibrationEnabled ? 1 : 0) != 0;
        }

        public static void SaveVibration(bool enabled)
        {
            PlayerPrefs.SetInt(VibrationKey, enabled ? 1 : 0);
        }

        public static Language LoadLanguage()
        {
            int storedLanguage = PlayerPrefs.GetInt(LanguageKey, (int)Language.English);

            return System.Enum.IsDefined(typeof(Language), storedLanguage) ? (Language)storedLanguage : Language.English;
        }

        public static void SaveLanguage(Language language)
        {
            PlayerPrefs.SetInt(LanguageKey, (int)language);
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }
    }
}