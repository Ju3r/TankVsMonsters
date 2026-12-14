using TankVsMonsters.Navigation;
using TankVsMonsters.UI.Panels;
using UnityEngine;

namespace TankVsMonsters.Settings
{
    [DisallowMultipleComponent]
    public class SettingsMenuHandler : MonoBehaviour
    {
        [SerializeField] private SettingsPanel _settingsPanel;

        private void OnEnable()
        {
            if (_settingsPanel != null)
            {
                _settingsPanel.BackRequested += OnBackRequested;
            }
        }

        private void OnDisable()
        {
            if (_settingsPanel != null)
            {
                _settingsPanel.BackRequested -= OnBackRequested;
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;

            if (_settingsPanel != null)
            {
                _settingsPanel.Show();
            }
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackRequested();
            }
        }

        private void OnBackRequested()
        {
            MenuNavigator.LoadMainMenu();
        }
    }
}