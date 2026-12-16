using TankVsMonsters.Core;
using TankVsMonsters.Economy;
using TankVsMonsters.Levels;
using UnityEngine;
using UnityEngine.UI;

namespace TankVsMonsters.UI.Panels
{
    [DisallowMultipleComponent]
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _hud;
        [SerializeField] private Base _base;
        [SerializeField] private Image[] _hearts;
        [SerializeField] private LevelNavigator _levelNavigator;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _menuButton;

        private bool _isPaused;

        private void OnEnable()
        {
            _base.LivesChanged += OnLivesChanged;
            _settingsPanel.BackRequested += ShowPausePanel;

            _pauseButton.onClick.AddListener(Pause);
            _resumeButton.onClick.AddListener(Resume);
            _settingsButton.onClick.AddListener(ShowSettings);
            _restartButton.onClick.AddListener(_levelNavigator.Restart);
            _menuButton.onClick.AddListener(_levelNavigator.LoadMenu);
        }

        private void Start()
        {
            OnLivesChanged(_base.Lives, _base.MaxLives);
        }

        private void OnDisable()
        {
            _base.LivesChanged -= OnLivesChanged;
            _settingsPanel.BackRequested -= ShowPausePanel;

            _pauseButton.onClick.RemoveListener(Pause);
            _resumeButton.onClick.RemoveListener(Resume);
            _settingsButton.onClick.RemoveListener(ShowSettings);
            _restartButton.onClick.RemoveListener(_levelNavigator.Restart);
            _menuButton.onClick.RemoveListener(_levelNavigator.LoadMenu);
        }

        private void Update()
        {
            if (PlatformStore.IsBusy || UnityEngine.Input.GetKeyDown(KeyCode.Escape) == false)
            {
                return;
            }

            if (_isPaused == false)
            {
                Pause();
            }
            else if (_settingsPanel.IsVisible)
            {
                ShowPausePanel();
            }
            else
            {
                Resume();
            }
        }

        private void LateUpdate()
        {
            bool isPlaying = Time.timeScale > 0f;

            if (_hud.activeSelf != isPlaying)
            {
                _hud.SetActive(isPlaying);
            }
        }

        private void OnLivesChanged(int lives, int maxLives)
        {
            for (int i = 0; i < _hearts.Length; i++)
            {
                _hearts[i].enabled = i < lives;
            }
        }

        private void Pause()
        {
            if (Time.timeScale <= 0f)
            {
                return;
            }

            _isPaused = true;
            Time.timeScale = 0f;

            ShowPausePanel();
        }

        private void Resume()
        {
            _isPaused = false;
            Time.timeScale = 1f;

            _pausePanel.SetActive(false);
        }

        private void ShowPausePanel()
        {
            _settingsPanel.Hide();
            _pausePanel.SetActive(true);
        }

        private void ShowSettings()
        {
            _pausePanel.SetActive(false);
            _settingsPanel.Show();
        }
    }
}