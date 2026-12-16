using System;
using TankVsMonsters.Economy;
using UnityEngine;
using UnityEngine.UI;
using YG;

namespace TankVsMonsters.UI.Panels
{
    public class ReviveOfferPanel : UIPanel
    {
        [SerializeField] private Button _watchAdButton;
        [SerializeField] private Button _declineButton;

        private Text _caption;
        private bool _waitingForAd;
        private bool _rewardPending;

        public event Action Accepted;
        public event Action Declined;

        private void OnEnable()
        {
            _watchAdButton.onClick.AddListener(OnWatchAdClicked);
            _declineButton.onClick.AddListener(OnDeclineClicked);
        }

        private void OnDisable()
        {
            _watchAdButton.onClick.RemoveListener(OnWatchAdClicked);
            _declineButton.onClick.RemoveListener(OnDeclineClicked);
        }

        protected override void OnShown()
        {
            _caption = _watchAdButton.GetComponentInChildren<Text>();
            _caption.text = ShopText.Localize("Watch ad to revive", "Ожить за рекламу", "Reklam izle ve canlan");
            _rewardPending = false;
            SetWaiting(false);
        }

        private void Update()
        {
            if (_rewardPending == false || YG2.isPauseGame || YG2.nowAdsShow)
            {
                return;
            }

            _rewardPending = false;
            Accepted?.Invoke();
        }

        private void OnWatchAdClicked()
        {
            if (_waitingForAd || PlatformStore.IsBusy)
            {
                return;
            }

            SetWaiting(true);
            _caption.text = "...";
            PlatformStore.Watch("revive", OnAdCompleted);
        }

        private void OnAdCompleted(bool earned)
        {
            if (this == null || IsVisible == false || _waitingForAd == false)
            {
                return;
            }

            if (earned)
            {
                _rewardPending = true;

                return;
            }

            _caption.text = ShopText.Localize("Retry ad", "Повторить рекламу", "Reklamı tekrar izle");
            SetWaiting(false);
        }

        private void SetWaiting(bool waiting)
        {
            _waitingForAd = waiting;
            _watchAdButton.interactable = waiting == false;
            _declineButton.interactable = waiting == false;
        }

        private void OnDeclineClicked()
        {
            if (_waitingForAd == false)
            {
                Declined?.Invoke();
            }
        }
    }
}