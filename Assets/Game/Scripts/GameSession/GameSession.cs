using System;
using UnityEngine;

[DisallowMultipleComponent]
public class GameSession : MonoBehaviour
{
    private const int NoLevelIndex = -1;

    [SerializeField] private Base _base;
    [SerializeField] private EnemySpawner _enemySpawner;

    private int _totalMonsters;
    private int _levelIndex = NoLevelIndex;
    private bool _isFinished;

    public event Action Won;
    public event Action Lost;
    public event Action<int, int> LevelCompleted;

    public int LevelIndex => _levelIndex;

    public int LostLives => _base != null ? _base.MaxLives - _base.Lives : 0;

    public int StarRating => Mathf.Max(0, (_base != null ? _base.MaxLives : 0) - LostLives);

    public void Initialize(Base baseRef, EnemySpawner enemySpawner, int totalMonsters, int levelIndex = NoLevelIndex)
    {
        Cleanup();

        _base = baseRef;
        _enemySpawner = enemySpawner;
        _totalMonsters = totalMonsters;
        _levelIndex = levelIndex;
        _isFinished = false;

        if (_enemySpawner != null)
            _enemySpawner.AllCleared += OnAllCleared;

        if (_base != null)
            _base.Destroyed += OnBaseDestroyed;
    }

    private void OnDisable()
    {
        Cleanup();
    }

    private void Cleanup()
    {
        if (_enemySpawner != null)
            _enemySpawner.AllCleared -= OnAllCleared;

        if (_base != null)
            _base.Destroyed -= OnBaseDestroyed;

        _enemySpawner = null;
        _base = null;
    }

    private void OnAllCleared()
    {
        if (_isFinished)
            return;

        if (_base == null || _base.IsDestroyed)
            return;

        _isFinished = true;

        int stars = StarRating;

        if (_levelIndex >= 0)
            PlayerProgress.RecordLevelResult(_levelIndex, stars);

        Won?.Invoke();
        LevelCompleted?.Invoke(_levelIndex, stars);
    }

    public void ResetForRevive()
    {
        _isFinished = false;
    }

    private void OnBaseDestroyed()
    {
        if (_isFinished)
            return;

        _isFinished = true;
        Lost?.Invoke();
    }
}