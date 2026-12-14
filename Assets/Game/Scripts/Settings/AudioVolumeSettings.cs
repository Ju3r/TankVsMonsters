using System;
using UnityEngine;

namespace TankVsMonsters.Settings
{
    [Serializable]
    public class AudioVolumeSettings
    {
        [SerializeField] private float _masterVolume = DefaultGameSettings.DefaultMasterVolume;
        [SerializeField] private float _musicVolume = DefaultGameSettings.DefaultMusicVolume;
        [SerializeField] private float _sfxVolume = DefaultGameSettings.DefaultSfxVolume;

        public float MasterVolume
        {
            get => _masterVolume;
            set => _masterVolume = Mathf.Clamp01(value);
        }

        public float MusicVolume
        {
            get => _musicVolume;
            set => _musicVolume = Mathf.Clamp01(value);
        }

        public float SfxVolume
        {
            get => _sfxVolume;
            set => _sfxVolume = Mathf.Clamp01(value);
        }

        public void CopyFrom(AudioVolumeSettings other)
        {
            if (other == null)
            {
                return;
            }

            MasterVolume = other.MasterVolume;
            MusicVolume = other.MusicVolume;
            SfxVolume = other.SfxVolume;
        }

        public void ResetToDefaults()
        {
            MasterVolume = DefaultGameSettings.DefaultMasterVolume;
            MusicVolume = DefaultGameSettings.DefaultMusicVolume;
            SfxVolume = DefaultGameSettings.DefaultSfxVolume;
        }
    }
}