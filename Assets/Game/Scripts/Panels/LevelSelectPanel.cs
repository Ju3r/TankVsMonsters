using System;
using System.Collections.Generic;
using TankVsMonsters.Levels;
using TankVsMonsters.Progress;
using TankVsMonsters.Settings;
using TankVsMonsters.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class LevelSelectPanel : UIPanel
    {
        private const int LevelsPerPage = 6;

        [SerializeField] private LevelCatalog _catalog;
        [SerializeField] private LevelSelectButton _levelButtonPrefab;
        [SerializeField] private Transform _levelsContainer;
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _previousButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Text _pageLabel;

        private readonly List<LevelSelectButton> _levelButtons = new();

        private int _pageIndex;

        public event Action<int> LevelSelected;
        public event Action BackRequested;

        private void OnEnable()
        {
            _backButton.onClick.AddListener(OnBackClicked);
            _previousButton.onClick.AddListener(OnPreviousClicked);
            _nextButton.onClick.AddListener(OnNextClicked);
        }

        private void OnDisable()
        {
            _backButton.onClick.RemoveListener(OnBackClicked);
            _previousButton.onClick.RemoveListener(OnPreviousClicked);
            _nextButton.onClick.RemoveListener(OnNextClicked);
        }

        private void OnDestroy()
        {
            _levelButtons.Clear();
        }

        public void Refresh()
        {
            if (_catalog == null)
            {
                return;
            }

            int pageCount = Mathf.Max(1, (_catalog.Count + LevelsPerPage - 1) / LevelsPerPage);

            _pageIndex = Mathf.Clamp(_pageIndex, 0, pageCount - 1);
            _pageLabel.text = $"{_pageIndex + 1} / {pageCount}";
            _previousButton.interactable = _pageIndex > 0;
            _nextButton.interactable = _pageIndex < pageCount - 1;

            for (int i = 0; i < _levelButtons.Count; i++)
            {
                LevelSelectButton levelButton = _levelButtons[i];
                int levelIndex = _pageIndex * LevelsPerPage + i;
                bool isVisible = levelIndex < _catalog.Count;

                levelButton.gameObject.SetActive(isVisible);

                if (isVisible)
                {
                    levelButton.Set(levelIndex, _catalog.GetLevel(levelIndex), PlayerProgress.GetStars(levelIndex), PlayerProgress.IsUnlocked(levelIndex));
                }
            }
        }

        protected override void OnShown()
        {
            _pageIndex = PlayerProgress.HighestUnlockedLevel / LevelsPerPage;

            BuildLevels();
            Refresh();
        }

        private void OnPreviousClicked()
        {
            _pageIndex--;
            Refresh();
        }

        private void OnNextClicked()
        {
            _pageIndex++;
            Refresh();
        }

        private void BuildLevels()
        {
            if (_catalog == null ||
                _levelButtonPrefab == null ||
                _levelsContainer == null ||
                _levelButtons.Count > 0)
            {
                return;
            }

            int count = Mathf.Min(LevelsPerPage, _catalog.Count);

            for (int i = 0; i < count; i++)
            {
                LevelSelectButton levelButton = Instantiate(_levelButtonPrefab, _levelsContainer);

                levelButton.gameObject.SetActive(true);
                levelButton.Setup(OnLevelButtonClicked);

                _levelButtons.Add(levelButton);
            }
        }

        private void OnLevelButtonClicked(LevelSelectButton levelButton)
        {
            if (levelButton == null || PlayerProgress.IsUnlocked(levelButton.LevelIndex) == false)
            {
                return;
            }

            GameSettings.Instance.Vibrate();

            LevelSelected?.Invoke(levelButton.LevelIndex);
        }

        private void OnBackClicked()
        {
            BackRequested?.Invoke();
        }
    }
}