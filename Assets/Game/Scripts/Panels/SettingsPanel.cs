using System;
using TankVsMonsters.Enums;
using TankVsMonsters.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class SettingsPanel : UIPanel
    {
        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;
        [SerializeField] private Toggle _vibrationToggle;
        [SerializeField] private Button _englishButton;
        [SerializeField] private Button _russianButton;
        [SerializeField] private Button _turkishButton;
        [SerializeField] private Button _resetButton;
        [SerializeField] private Button _backButton;

        public event Action BackRequested;

        private void OnEnable()
        {
            _masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            _sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            _vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
            _englishButton.onClick.AddListener(OnEnglishClicked);
            _russianButton.onClick.AddListener(OnRussianClicked);
            _turkishButton.onClick.AddListener(OnTurkishClicked);
            _resetButton.onClick.AddListener(OnResetClicked);
            _backButton.onClick.AddListener(OnBackClicked);

            GameSettings.Instance.Changed += OnSettingsChanged;
        }

        private void OnDisable()
        {
            _masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            _sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
            _vibrationToggle.onValueChanged.RemoveListener(OnVibrationChanged);
            _englishButton.onClick.RemoveListener(OnEnglishClicked);
            _russianButton.onClick.RemoveListener(OnRussianClicked);
            _turkishButton.onClick.RemoveListener(OnTurkishClicked);
            _resetButton.onClick.RemoveListener(OnResetClicked);
            _backButton.onClick.RemoveListener(OnBackClicked);

            GameSettings.Instance.Changed -= OnSettingsChanged;
        }

        protected override void OnShown()
        {
            ApplySettings();
        }

        private void ApplySettings()
        {
            GameSettings settings = GameSettings.Instance;

            _masterVolumeSlider.SetValueWithoutNotify(settings.MasterVolume);
            _musicVolumeSlider.SetValueWithoutNotify(settings.MusicVolume);
            _sfxVolumeSlider.SetValueWithoutNotify(settings.SfxVolume);
            _vibrationToggle.SetIsOnWithoutNotify(settings.IsVibrationEnabled);

            _englishButton.interactable = settings.Language != Language.English;
            _russianButton.interactable = settings.Language != Language.Russian;
            _turkishButton.interactable = settings.Language != Language.Turkish;
        }

        private void OnSettingsChanged()
        {
            ApplySettings();
        }

        private void OnMasterVolumeChanged(float volume)
        {
            GameSettings.Instance.SetMasterVolume(volume);
        }

        private void OnMusicVolumeChanged(float volume)
        {
            GameSettings.Instance.SetMusicVolume(volume);
        }

        private void OnSfxVolumeChanged(float volume)
        {
            GameSettings.Instance.SetSfxVolume(volume);
        }

        private void OnVibrationChanged(bool enabled)
        {
            GameSettings.Instance.SetVibration(enabled);
        }

        private void OnEnglishClicked()
        {
            GameSettings.Instance.SetLanguage(Language.English);
        }

        private void OnRussianClicked()
        {
            GameSettings.Instance.SetLanguage(Language.Russian);
        }

        private void OnTurkishClicked()
        {
            GameSettings.Instance.SetLanguage(Language.Turkish);
        }

        private void OnResetClicked()
        {
            GameSettings.Instance.ResetToDefaults();
        }

        private void OnBackClicked()
        {
            BackRequested?.Invoke();
        }
    }
}