using System;
using UnityEngine;

[DisallowMultipleComponent]
public class GameUIHandler : MonoBehaviour
{
    [SerializeField] private GameSession _gameSession;
    [SerializeField] private ReviveService _reviveService;
    [SerializeField] private LevelNavigator _levelNavigator;

    [SerializeField] private WinPanel _winPanel;
    [SerializeField] private LosePanel _losePanel;
    [SerializeField] private ReviveOfferPanel _reviveOfferPanel;

    private void OnEnable()
    {
        if (_gameSession != null)
        {
            _gameSession.Won += OnGameWon;
            _gameSession.Lost += OnGameLost;
        }

        if (_reviveService != null)
        {
            _reviveService.Offered += OnReviveOffered;
            _reviveService.Accepted += OnReviveAccepted;
            _reviveService.Declined += OnReviveDeclined;
        }

        if (_winPanel != null)
        {
            _winPanel.RestartRequested += OnRestartRequested;
            _winPanel.NextRequested += OnNextRequested;
            _winPanel.MenuRequested += OnMenuRequested;
        }

        if (_losePanel != null)
        {
            _losePanel.RestartRequested += OnRestartRequested;
            _losePanel.MenuRequested += OnMenuRequested;
        }

        if (_reviveOfferPanel != null)
        {
            _reviveOfferPanel.Accepted += OnRevivePanelAccepted;
            _reviveOfferPanel.Declined += OnRevivePanelDeclined;
        }
    }

    private void OnDisable()
    {
        if (_gameSession != null)
        {
            _gameSession.Won -= OnGameWon;
            _gameSession.Lost -= OnGameLost;
        }

        if (_reviveService != null)
        {
            _reviveService.Offered -= OnReviveOffered;
            _reviveService.Accepted -= OnReviveAccepted;
            _reviveService.Declined -= OnReviveDeclined;
        }

        if (_winPanel != null)
        {
            _winPanel.RestartRequested -= OnRestartRequested;
            _winPanel.NextRequested -= OnNextRequested;
            _winPanel.MenuRequested -= OnMenuRequested;
        }

        if (_losePanel != null)
        {
            _losePanel.RestartRequested -= OnRestartRequested;
            _losePanel.MenuRequested -= OnMenuRequested;
        }

        if (_reviveOfferPanel != null)
        {
            _reviveOfferPanel.Accepted -= OnRevivePanelAccepted;
            _reviveOfferPanel.Declined -= OnRevivePanelDeclined;
        }
    }

    private void Start()
    {
        HideAll();
    }

    private void HideAll()
    {
        if (_winPanel != null)
            _winPanel.Hide();

        if (_losePanel != null)
            _losePanel.Hide();

        if (_reviveOfferPanel != null)
            _reviveOfferPanel.Hide();
    }

    private void OnGameWon()
    {
        Time.timeScale = 0f;

        if (_winPanel != null)
        {
            int stars = _gameSession != null ? _gameSession.StarRating : 0;
            bool hasNext = _levelNavigator != null && _levelNavigator.HasNext;

            _winPanel.Show(stars, hasNext);
        }
    }

    private void OnGameLost()
    {
        Time.timeScale = 0f;

        if (_reviveService != null && _reviveService.TryOffer())
            return;

        ShowLose();
    }

    private void OnReviveOffered()
    {
        if (_reviveOfferPanel != null)
            _reviveOfferPanel.Show();
    }

    private void OnReviveAccepted()
    {
        Time.timeScale = 1f;

        if (_reviveOfferPanel != null)
            _reviveOfferPanel.Hide();

        if (_gameSession != null)
            _gameSession.ResetForRevive();
    }

    private void OnReviveDeclined()
    {
        ShowLose();
    }

    private void OnRevivePanelAccepted()
    {
        GameSettings.Instance.Vibrate();

        if (_reviveOfferPanel != null)
            _reviveOfferPanel.Hide();

        if (_reviveService != null)
            _reviveService.Accept();
    }

    private void OnRevivePanelDeclined()
    {
        if (_reviveOfferPanel != null)
            _reviveOfferPanel.Hide();

        if (_reviveService != null)
            _reviveService.Decline();
    }

    private void ShowLose()
    {
        if (_losePanel != null)
            _losePanel.Show();
    }

    private void OnRestartRequested()
    {
        GameSettings.Instance.Vibrate();

        if (_levelNavigator != null)
            _levelNavigator.Restart();
    }

    private void OnNextRequested()
    {
        GameSettings.Instance.Vibrate();

        if (_levelNavigator != null)
            _levelNavigator.LoadNext();
    }

    private void OnMenuRequested()
    {
        GameSettings.Instance.Vibrate();

        if (_levelNavigator != null)
            _levelNavigator.LoadMenu();
    }
}