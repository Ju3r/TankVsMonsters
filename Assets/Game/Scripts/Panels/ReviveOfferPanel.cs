using System;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class ReviveOfferPanel : UIPanel
    {
        [SerializeField] private Button _watchAdButton;
        [SerializeField] private Button _declineButton;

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

        private void OnWatchAdClicked()
        {
            Accepted?.Invoke();
        }

        private void OnDeclineClicked()
        {
            Declined?.Invoke();
        }
    }
}