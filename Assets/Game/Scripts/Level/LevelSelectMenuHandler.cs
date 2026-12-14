using TankVsMonsters.Levels;
using TankVsMonsters.Navigation;
using TankVsMonsters.UI.Panels;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI
{
    [DisallowMultipleComponent]
    public class LevelSelectMenuHandler : MonoBehaviour
    {
        [SerializeField] private LevelSelectPanel _levelSelectPanel;
        [SerializeField] private LevelCatalog _catalog;
        [SerializeField] private Button _backButton;

        private void OnEnable()
        {
            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.LevelSelected += OnLevelSelected;
            }

            if (_backButton != null)
            {
                _backButton.onClick.AddListener(OnBackClicked);
            }
        }

        private void OnDisable()
        {
            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.LevelSelected -= OnLevelSelected;
            }

            if (_backButton != null)
            {
                _backButton.onClick.RemoveListener(OnBackClicked);
            }
        }

        private void Start()
        {
            LevelCatalogIndex.Catalog = _catalog;

            Time.timeScale = 1f;

            if (_levelSelectPanel != null)
            {
                _levelSelectPanel.Refresh();
                _levelSelectPanel.Show();
            }
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackClicked();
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

        private void OnBackClicked()
        {
            MenuNavigator.LoadMainMenu();
        }
    }
}