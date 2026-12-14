using System;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class WinPanel : UIPanel
    {
        [SerializeField] private StarRatingView _starRating;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _menuButton;
        [SerializeField] private GameObject _completionLabel;

        public event Action RestartRequested;
        public event Action NextRequested;
        public event Action MenuRequested;

        private void OnEnable()
        {
            _restartButton.onClick.AddListener(OnRestartClicked);
            _nextButton.onClick.AddListener(OnNextClicked);
            _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnDisable()
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _nextButton.onClick.RemoveListener(OnNextClicked);
            _menuButton.onClick.RemoveListener(OnMenuClicked);
        }

        public void Show(int stars, bool hasNextLevel)
        {
            Show();

            if (_starRating != null)
            {
                _starRating.Set(stars);
                _starRating.Activate();
            }

            _nextButton.gameObject.SetActive(hasNextLevel);
            _completionLabel.SetActive(hasNextLevel == false);
        }

        private void OnRestartClicked()
        {
            RestartRequested?.Invoke();
        }

        private void OnNextClicked()
        {
            NextRequested?.Invoke();
        }

        private void OnMenuClicked()
        {
            MenuRequested?.Invoke();
        }
    }
}