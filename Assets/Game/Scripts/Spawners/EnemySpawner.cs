using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class EnemySpawner : Spawner<Enemy>
{
    [SerializeField] private float _distanceBetweenEnemies = 0.05f;
    [SerializeField] private float _rewindSpeed = 2f;

    private readonly List<Enemy> _activeEnemies = new();
    private readonly Dictionary<Enemy, Tank> _targetReservations = new();
    private readonly List<Enemy> _reservationCleanupBuffer = new();

    public event Action<Enemy> ReachedBase;
    public event Action AllCleared;

    public Enemy Spawn(GameColor color, SplineContainer spline, int index, int totalCount)
    {
        Enemy enemy = Get();

        enemy.SetColor(color);
        enemy.SetSpline(spline);

        float progress = (totalCount - 1 - index) * _distanceBetweenEnemies;

        enemy.SetProgress(progress);
        _activeEnemies.Add(enemy);
        enemy.StartMovement();

        return enemy;
    }

    public bool TryReserveTarget(GameColor requiredColor, Tank attacker, out Enemy target)
    {
        target = null;

        if (attacker == null)
            return false;

        CleanupReservations();

        float greatestProgress = float.NegativeInfinity;

        foreach (Enemy enemy in _activeEnemies)
        {
            if (enemy == null || enemy.IsTargetable == false || enemy.Color != requiredColor || _targetReservations.ContainsKey(enemy))
                continue;

            if (enemy.Progress <= greatestProgress)
                continue;

            greatestProgress = enemy.Progress;
            target = enemy;
        }

        if (target == null)
            return false;

        _targetReservations[target] = attacker;

        return true;
    }

    public void ReleaseTarget(Enemy enemy, Tank attacker)
    {
        if (enemy == null || attacker == null)
            return;

        if (_targetReservations.TryGetValue(enemy, out Tank reservationOwner) && reservationOwner == attacker)
            _targetReservations.Remove(enemy);
    }

    public void RewindAll(float targetLeadProgress)
    {
        if (_activeEnemies.Count == 0)
            return;

        float maxProgress = float.NegativeInfinity;

        foreach (Enemy enemy in _activeEnemies)
        {
            if (enemy == null || enemy.IsTargetable == false)
                continue;

            if (enemy.Progress > maxProgress)
                maxProgress = enemy.Progress;
        }

        if (maxProgress <= targetLeadProgress)
            return;

        float offset = maxProgress - targetLeadProgress;

        foreach (Enemy enemy in _activeEnemies)
        {
            if (enemy == null || enemy.IsTargetable == false)
                continue;

            float rewoundProgress = Mathf.Max(0f, enemy.Progress - offset);

            enemy.Rewind(rewoundProgress, _rewindSpeed);
        }
    }

    protected override void Subscribe(Enemy enemy)
    {
        enemy.Died += OnEnemyDied;
        enemy.ReachedEnd += OnEnemyReachedBase;
    }

    protected override void OnSpawned(Enemy enemy)
    {
        enemy.PrepareForSpawn();
    }

    protected override void OnReleased(Enemy enemy)
    {
        _activeEnemies.Remove(enemy);
        _targetReservations.Remove(enemy);
        enemy.PrepareForPool();
    }

    private void OnEnemyDied(Enemy enemy)
    {
        ReleaseEnemy(enemy);
        NotifyIfAllCleared();
    }

    private void OnEnemyReachedBase(Enemy enemy)
    {
        ReachedBase?.Invoke(enemy);

        ReleaseEnemy(enemy);
        NotifyIfAllCleared();
    }

    private void ReleaseEnemy(Enemy enemy)
    {
        if (_activeEnemies.Contains(enemy) == false)
            return;

        Release(enemy);
    }

    private void NotifyIfAllCleared()
    {
        if (_activeEnemies.Count == 0)
            AllCleared?.Invoke();
    }

    private void CleanupReservations()
    {
        _reservationCleanupBuffer.Clear();

        foreach (KeyValuePair<Enemy, Tank> reservation in _targetReservations)
        {
            if (reservation.Key == null || reservation.Key.IsTargetable == false || reservation.Value == null || reservation.Value.gameObject.activeInHierarchy == false)
                _reservationCleanupBuffer.Add(reservation.Key);
        }

        foreach (Enemy enemy in _reservationCleanupBuffer)
            _targetReservations.Remove(enemy);
    }
}
