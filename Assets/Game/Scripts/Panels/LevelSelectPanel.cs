using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectPanel : UIPanel
{
    [SerializeField] private LevelCatalog _catalog;
    [SerializeField] private LevelSelectButton _levelButtonPrefab;
    [SerializeField] private Transform _levelsContainer;
    [SerializeField] private Button _backButton;

    private readonly List<LevelSelectButton> _levelButtons = new();

    public event Action<int> LevelSelected;
    public event Action BackRequested;

    private void OnEnable()
    {
        _backButton.onClick.AddListener(OnBackClicked);
    }

    private void OnDisable()
    {
        _backButton.onClick.RemoveListener(OnBackClicked);
    }

    private void OnDestroy()
    {
        _levelButtons.Clear();
    }

    protected override void OnShown()
    {
        BuildLevels();
        Refresh();
    }

    private void BuildLevels()
    {
        if (_catalog == null || _levelButtonPrefab == null || _levelsContainer == null || _levelButtons.Count > 0)
            return;

        List<LevelDescriptor> levels = _catalog.BuildLevels();

        for (int i = 0; i < levels.Count; i++)
        {
            LevelSelectButton levelButton = Instantiate(_levelButtonPrefab, _levelsContainer);

            levelButton.gameObject.SetActive(true);
            levelButton.Setup(OnLevelButtonClicked);

            _levelButtons.Add(levelButton);
        }
    }

    public void Refresh()
    {
        if (_catalog == null)
            return;

        for (int i = 0; i < _levelButtons.Count; i++)
        {
            LevelSelectButton levelButton = _levelButtons[i];

            if (levelButton == null)
                continue;

            levelButton.Set(i, _catalog.GetLevel(i), PlayerProgress.GetStars(i), PlayerProgress.IsUnlocked(i));
        }
    }

    private void OnLevelButtonClicked(LevelSelectButton levelButton)
    {
        if (levelButton == null || PlayerProgress.IsUnlocked(levelButton.LevelIndex) == false)
            return;

        GameSettings.Instance.Vibrate();

        LevelSelected?.Invoke(levelButton.LevelIndex);
    }

    private void OnBackClicked()
    {
        BackRequested?.Invoke();
    }
}