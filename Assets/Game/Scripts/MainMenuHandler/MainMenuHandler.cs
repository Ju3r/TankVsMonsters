using TankVsMonsters.Levels;
using TankVsMonsters.Navigation;
using TankVsMonsters.Settings;
using TankVsMonsters.UI.Panels;
using UnityEngine;

namespace TankVsMonsters.UI
{
    [DisallowMultipleComponent]
    public class MainMenuHandler : MonoBehaviour
    {
        [SerializeField] private MainMenuPanel _mainPanel;
        [SerializeField] private LevelSelectPanel _levelSelectPanel;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private ShopPanel _shopPanel;
        [SerializeField] private LevelCatalog _catalog;

        private void OnEnable()
        {
            _shopPanel.BackRequested += OnBackRequested;

            if (_mainPanel != null)
            {
                _mainPanel.ShopRequested += ShowShop;
                _mainPanel.PlayRequested += OnPlayRequested;
                _mainPanel.SettingsRequested += OnSettingsRequested;
            }

            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.LevelSelected += OnLevelSelected;
                _levelSelectPanel.BackRequested += OnBackRequested;
            }

            if (_settingsPanel != null)
            {
                _settingsPanel.BackRequested += OnBackRequested;
            }
        }

        private void OnDisable()
        {
            _shopPanel.BackRequested -= OnBackRequested;

            if (_mainPanel != null)
            {
                _mainPanel.ShopRequested -= ShowShop;
                _mainPanel.PlayRequested -= OnPlayRequested;
                _mainPanel.SettingsRequested -= OnSettingsRequested;
            }

            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.LevelSelected -= OnLevelSelected;
                _levelSelectPanel.BackRequested -= OnBackRequested;
            }

            if (_settingsPanel != null)
            {
                _settingsPanel.BackRequested -= OnBackRequested;
            }
        }

        private void Start()
        {
            LevelCatalogIndex.Catalog = _catalog;

            Time.timeScale = 1f;

            ShowMainPanel();
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && IsMainPanelVisible() == false && Economy.PlatformStore.IsBusy == false)
            {
                ShowMainPanel();
            }
        }

        private bool IsMainPanelVisible()
        {
            return _mainPanel != null && _mainPanel.IsVisible;
        }

        private void ShowMainPanel()
        {
            HideAll();

            if (_mainPanel != null)
            {
                _mainPanel.Show();
            }
        }

        private void ShowLevelSelectPanel()
        {
            HideAll();

            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.Show();
            }
        }

        private void ShowSettingsPanel()
        {
            HideAll();

            if (_settingsPanel != null)
            {
                _settingsPanel.Show();
            }
        }

        private void ShowShop()
        {
            HideAll();
            _shopPanel.Show();
        }

        private void HideAll()
        {
            _shopPanel.Hide();

            if (_mainPanel != null)
            {
                _mainPanel.Hide();
            }

            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.Hide();
            }

            if (_settingsPanel != null)
            {
                _settingsPanel.Hide();
            }
        }

        private void OnPlayRequested()
        {
            GameSettings.Instance.Vibrate();

            if (_levelSelectPanel != null)
            {
                ShowLevelSelectPanel();
            }
            else
            {
                MenuNavigator.LoadLevelSelect();
            }
        }

        private void OnSettingsRequested()
        {
            GameSettings.Instance.Vibrate();

            if (_settingsPanel != null)
            {
                ShowSettingsPanel();
            }
            else
            {
                MenuNavigator.LoadSettingsMenu();
            }
        }

        private void OnLevelSelected(int levelIndex)
        {
            if (_catalog == null)
            {
                return;
            }

            MenuNavigator.LoadLevel(_catalog.GetLevel(levelIndex));
        }

        private void OnBackRequested()
        {
            ShowMainPanel();
        }
    }
}