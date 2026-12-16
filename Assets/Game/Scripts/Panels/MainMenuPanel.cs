using System;
using TankVsMonsters.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class MainMenuPanel : UIPanel
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private Text _balance;

        public event Action ShopRequested;
        public event Action PlayRequested;
        public event Action SettingsRequested;

        private void OnEnable()
        {
            GameWallet.Changed += Refresh;
            PlatformStore.Changed += Refresh;
            _shopButton.onClick.AddListener(OnShopClicked);
            Refresh();

            _playButton.onClick.AddListener(OnPlayClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        private void OnDisable()
        {
            GameWallet.Changed -= Refresh;
            PlatformStore.Changed -= Refresh;
            _shopButton.onClick.RemoveListener(OnShopClicked);
            _playButton.onClick.RemoveListener(OnPlayClicked);
            _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        }

        private void Refresh()
        {
            _playButton.interactable = PlatformStore.IsReady;
            _shopButton.interactable = PlatformStore.IsReady;
            _balance.text = PlatformStore.IsReady ? GameWallet.Instance.Coins.ToString() : "...";
        }

        private void OnShopClicked()
        {
            ShopRequested?.Invoke();
        }

        private void OnPlayClicked()
        {
            PlayRequested?.Invoke();
        }

        private void OnSettingsClicked()
        {
            SettingsRequested?.Invoke();
        }
    }
}