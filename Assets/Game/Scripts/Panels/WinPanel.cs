using System;
using TankVsMonsters.Economy;
using TankVsMonsters.Gameplay;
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

        [SerializeField] private GameSession _session;
        [SerializeField] private Button _doubleButton;
        [SerializeField] private Text _amount;
        [SerializeField] private Text _doubleLabel;

        public event Action RestartRequested;
        public event Action NextRequested;
        public event Action MenuRequested;

        private void OnEnable()
        {
            if (_doubleButton != null)
            {
                _doubleButton.onClick.AddListener(OnDoubleClicked);
            }

            _restartButton.onClick.AddListener(OnRestartClicked);
            _nextButton.onClick.AddListener(OnNextClicked);
            _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnDisable()
        {
            if (_doubleButton != null)
            {
                _doubleButton.onClick.RemoveListener(OnDoubleClicked);
            }

            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _nextButton.onClick.RemoveListener(OnNextClicked);
            _menuButton.onClick.RemoveListener(OnMenuClicked);
        }

        public void Show(int stars, bool hasNextLevel)
        {
            Show();

            if (_session != null)
            {
                RefreshReward();
            }

            if (_starRating != null)
            {
                _starRating.Set(stars);
                _starRating.Activate();
            }

            _nextButton.gameObject.SetActive(hasNextLevel);
            _completionLabel.SetActive(hasNextLevel == false);
        }

        private void RefreshReward()
        {
            _amount.text = $"+{_session.EarnedCoins}";
            _doubleButton.interactable = _session.IsDoubled == false && _session.EarnedCoins > 0;
            _doubleLabel.text = _session.IsDoubled
                ? ShopText.Localize("Doubled!", "Удвоено!", "İki kat!")
                : ShopText.Localize("Ad x2", "Реклама x2", "Reklam x2");
        }

        private void OnDoubleClicked()
        {
            if (_session.IsDoubled || PlatformStore.IsBusy)
            {
                return;
            }

            SetButtons(false);
            _doubleLabel.text = "...";
            PlatformStore.Watch("win", OnAdCompleted);
        }

        private void OnAdCompleted(bool earned)
        {
            if (this == null || _session == null)
            {
                return;
            }

            if (earned)
            {
                _session.TryDoubleReward();
            }

            SetButtons(true);
            RefreshReward();

            if (earned == false)
            {
                _doubleLabel.text = ShopText.NoReward;
            }
        }

        private void SetButtons(bool enabled)
        {
            _restartButton.interactable = enabled;
            _menuButton.interactable = enabled;
            _nextButton.interactable = enabled;
            _doubleButton.interactable = enabled;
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