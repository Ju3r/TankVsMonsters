using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : UIPanel
{
    [SerializeField] private Slider _masterVolumeSlider;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Slider _sfxVolumeSlider;
    [SerializeField] private Toggle _vibrationToggle;
    [SerializeField] private Dropdown _languageDropdown;
    [SerializeField] private Button _resetButton;
    [SerializeField] private Button _backButton;

    private readonly List<Language> _availableLanguages = new();

    private bool _isApplyingSettings;

    public event Action BackRequested;

    private void OnEnable()
    {
        _masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        _sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        _vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
        _languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        _resetButton.onClick.AddListener(OnResetClicked);
        _backButton.onClick.AddListener(OnBackClicked);

        GameSettings.Instance.Changed += ApplySettings;
    }

    private void OnDisable()
    {
        _masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
        _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
        _sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
        _vibrationToggle.onValueChanged.RemoveListener(OnVibrationChanged);
        _languageDropdown.onValueChanged.RemoveListener(OnLanguageChanged);
        _resetButton.onClick.RemoveListener(OnResetClicked);
        _backButton.onClick.RemoveListener(OnBackClicked);

        GameSettings.Instance.Changed -= ApplySettings;
    }

    protected override void OnShown()
    {
        RebuildLanguageOptions();
        ApplySettings();
    }

    private void RebuildLanguageOptions()
    {
        _availableLanguages.Clear();

        List<string> options = new();

        foreach (Language language in Enum.GetValues(typeof(Language)))
        {
            _availableLanguages.Add(language);
            options.Add(language.GetDisplayName());
        }

        FillLanguageOptions(options);
    }

    private void FillLanguageOptions(List<string> options)
    {
        _isApplyingSettings = true;

        _languageDropdown.ClearOptions();
        _languageDropdown.AddOptions(options);

        _isApplyingSettings = false;
    }

    private void ApplySettings()
    {
        GameSettings settings = GameSettings.Instance;

        if (_isApplyingSettings)
            return;

        _isApplyingSettings = true;

        SetSliderValueWithoutNotify(_masterVolumeSlider, settings.MasterVolume);
        SetSliderValueWithoutNotify(_musicVolumeSlider, settings.MusicVolume);
        SetSliderValueWithoutNotify(_sfxVolumeSlider, settings.SfxVolume);
        SetToggleValueWithoutNotify(_vibrationToggle, settings.IsVibrationEnabled);

        int languageIndex = _availableLanguages.IndexOf(settings.Language);

        _languageDropdown.value = languageIndex < 0 ? 0 : languageIndex;

        _isApplyingSettings = false;
    }

    private void OnMasterVolumeChanged(float volume)
    {
        if (_isApplyingSettings)
            return;

        GameSettings.Instance.SetMasterVolume(volume);
    }

    private void OnMusicVolumeChanged(float volume)
    {
        if (_isApplyingSettings)
            return;

        GameSettings.Instance.SetMusicVolume(volume);
    }

    private void OnSfxVolumeChanged(float volume)
    {
        if (_isApplyingSettings)
            return;

        GameSettings.Instance.SetSfxVolume(volume);
    }

    private void OnVibrationChanged(bool enabled)
    {
        if (_isApplyingSettings)
            return;

        GameSettings.Instance.SetVibration(enabled);
    }

    private void OnLanguageChanged(int optionIndex)
    {
        if (_isApplyingSettings || optionIndex < 0 || optionIndex >= _availableLanguages.Count)
            return;

        GameSettings.Instance.SetLanguage(_availableLanguages[optionIndex]);
    }

    private void OnResetClicked()
    {
        GameSettings.Instance.ResetToDefaults();

        ApplySettings();
    }

    private void OnBackClicked()
    {
        BackRequested?.Invoke();
    }

    private static void SetSliderValueWithoutNotify(Slider slider, float value)
    {
        slider.SetValueWithoutNotify(value);
    }

    private static void SetToggleValueWithoutNotify(Toggle toggle, bool value)
    {
        toggle.SetIsOnWithoutNotify(value);
    }
}
