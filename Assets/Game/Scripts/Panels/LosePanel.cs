using System;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    public class LosePanel : UIPanel
    {
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _menuButton;

        public event Action RestartRequested;
        public event Action MenuRequested;

        private void OnEnable()
        {
            _restartButton.onClick.AddListener(OnRestartClicked);
            _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void OnDisable()
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _menuButton.onClick.RemoveListener(OnMenuClicked);
        }

        private void OnRestartClicked()
        {
            RestartRequested?.Invoke();
        }

        private void OnMenuClicked()
        {
            MenuRequested?.Invoke();
        }
    }
}