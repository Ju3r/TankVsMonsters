using System;
using TankVsMonsters.Enums;
using TankVsMonsters.Localization;
using UnityEngine;
using UnityEngine.Audio;

namespace TankVsMonsters.Settings
{
    public sealed class GameSettings
    {
        public const string MasterVolumeParameter = "MasterVolume";
        public const string MusicVolumeParameter = "MusicVolume";
        public const string SfxVolumeParameter = "SfxVolume";

        private const float MinVolumeDb = -80f;
        private const float MaxVolumeDb = 0f;

        private static GameSettings s_instance;

        private readonly AudioVolumeSettings _audioVolumeSettings = new();

        private AudioMixer _mixer;
        private Language _language;
        private bool _isVibrationEnabled;

        private GameSettings()
        {
            _audioVolumeSettings.CopyFrom(SettingsStorage.LoadAudio());
            _isVibrationEnabled = SettingsStorage.LoadVibration();
            _language = SettingsStorage.LoadLanguage();
        }

        public static GameSettings Instance => s_instance ??= new GameSettings();

        public event Action Changed;
        public event Action<Language> LanguageChanged;

        public float MasterVolume => _audioVolumeSettings.MasterVolume;

        public float MusicVolume => _audioVolumeSettings.MusicVolume;

        public float SfxVolume => _audioVolumeSettings.SfxVolume;

        public bool IsVibrationEnabled => _isVibrationEnabled;

        public Language Language => _language;

        public SystemLanguage ResolvedLanguage => _language.ToSystemLanguage();

        public void ConfigureMixer(AudioMixer mixer)
        {
            if (mixer == null || _mixer == mixer)
            {
                return;
            }

            _mixer = mixer;

            ApplyVolumes();
        }

        public void SetMasterVolume(float volume)
        {
            SetVolume(MasterVolumeParameter, volume);
        }

        public void SetMusicVolume(float volume)
        {
            SetVolume(MusicVolumeParameter, volume);
        }

        public void SetSfxVolume(float volume)
        {
            SetVolume(SfxVolumeParameter, volume);
        }

        public void SetVibration(bool enabled)
        {
            if (_isVibrationEnabled == enabled)
            {
                return;
            }

            _isVibrationEnabled = enabled;

            SettingsStorage.SaveVibration(enabled);
            SettingsStorage.Save();

            Changed?.Invoke();
        }

        public void SetLanguage(Language language)
        {
            if (_language == language)
            {
                return;
            }

            _language = language;

            SettingsStorage.SaveLanguage(language);
            SettingsStorage.Save();

            Changed?.Invoke();
            LanguageChanged?.Invoke(language);
        }

        public void ApplyVolumes()
        {
            ApplyVolume(MasterVolumeParameter, _audioVolumeSettings.MasterVolume);
            ApplyVolume(MusicVolumeParameter, _audioVolumeSettings.MusicVolume);
            ApplyVolume(SfxVolumeParameter, _audioVolumeSettings.SfxVolume);
        }

        public void ResetToDefaults()
        {
            _audioVolumeSettings.ResetToDefaults();
            _isVibrationEnabled = DefaultGameSettings.DefaultVibrationEnabled;
            _language = DefaultGameSettings.DefaultLanguage;

            SaveAudio();

            SettingsStorage.SaveVibration(_isVibrationEnabled);
            SettingsStorage.SaveLanguage(_language);
            SettingsStorage.Save();

            ApplyVolumes();

            Changed?.Invoke();
            LanguageChanged?.Invoke(_language);
        }

        public void Vibrate()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (_isVibrationEnabled)
            {
                Handheld.Vibrate();
            }
#endif
        }

        private void SetVolume(string parameter, float value)
        {
            float clamped = Mathf.Clamp01(value);

            if (Mathf.Approximately(GetVolume(parameter), clamped))
            {
                return;
            }

            switch (parameter)
            {
                case MasterVolumeParameter:
                    _audioVolumeSettings.MasterVolume = clamped;
                    break;

                case MusicVolumeParameter:
                    _audioVolumeSettings.MusicVolume = clamped;
                    break;

                case SfxVolumeParameter:
                    _audioVolumeSettings.SfxVolume = clamped;
                    break;

                default:
                    return;
            }

            ApplyVolume(parameter, clamped);
            SaveAudio();

            Changed?.Invoke();
        }

        private float GetVolume(string parameter)
        {
            return parameter switch
            {
                MasterVolumeParameter => _audioVolumeSettings.MasterVolume,
                MusicVolumeParameter => _audioVolumeSettings.MusicVolume,
                SfxVolumeParameter => _audioVolumeSettings.SfxVolume,
                _ => 0f
            };
        }

        private void ApplyVolume(string parameter, float volume)
        {
            if (_mixer == null)
            {
                return;
            }

            _mixer.SetFloat(parameter, ToDecibels(volume));
        }

        private void SaveAudio()
        {
            SettingsStorage.SaveAudio(_audioVolumeSettings);
            SettingsStorage.Save();
        }

        private static float ToDecibels(float volume)
        {
            return volume <= DefaultGameSettings.VolumeEpsilon
                ? MinVolumeDb
                : Mathf.Clamp(Mathf.Log10(volume) * 20f, MinVolumeDb, MaxVolumeDb);
        }
    }
}