using System;
using System.Collections.Generic;
using TankVsMonsters.Enemies;
using TankVsMonsters.Enums;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Spawners
{
    public class EnemySpawner : Spawner<Enemy>
    {
        [SerializeField] private Enemy[] _sceneEnemies = Array.Empty<Enemy>();
        [SerializeField] private float _distanceBetweenEnemies = 0.05f;
        [SerializeField] private float _rewindSpeed = 2f;

        private readonly List<Enemy> _activeEnemies = new();
        private readonly Dictionary<Enemy, Tank> _targetReservations = new();
        private readonly List<Enemy> _reservationCleanupBuffer = new();

        public event Action<Enemy> BaseReached;
        public event Action EnemiesCleared;

        public void SpawnAll(List<GameColor> order, SplineContainer spline)
        {
            for (int i = order.Count; i < _sceneEnemies.Length; i++)
            {
                if (_sceneEnemies[i] != null)
                {
                    _sceneEnemies[i].gameObject.SetActive(false);
                }
            }

            for (int i = 0; i < order.Count; i++)
            {
                Spawn(order[i], spline, i, order.Count);
            }
        }

        public Enemy Spawn(GameColor color, SplineContainer spline, int index, int totalCount)
        {
            Enemy enemy = GetEnemy(index);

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
            {
                return false;
            }

            CleanupReservations();

            float greatestProgress = float.NegativeInfinity;

            foreach (Enemy enemy in _activeEnemies)
            {
                if (enemy == null || enemy.IsTargetable == false || enemy.Color != requiredColor || _targetReservations.ContainsKey(enemy))
                {
                    continue;
                }

                if (enemy.Progress <= greatestProgress)
                {
                    continue;
                }

                greatestProgress = enemy.Progress;
                target = enemy;
            }

            if (target == null)
            {
                return false;
            }

            _targetReservations[target] = attacker;

            return true;
        }

        public void ReleaseTarget(Enemy enemy, Tank attacker)
        {
            if (enemy == null || attacker == null)
            {
                return;
            }

            if (_targetReservations.TryGetValue(enemy, out Tank reservationOwner) && reservationOwner == attacker)
            {
                _targetReservations.Remove(enemy);
            }
        }

        public void RewindAll(float targetLeadProgress)
        {
            if (_activeEnemies.Count == 0)
            {
                return;
            }

            float maxProgress = float.NegativeInfinity;

            foreach (Enemy enemy in _activeEnemies)
            {
                if (enemy == null || enemy.IsTargetable == false)
                {
                    continue;
                }

                if (enemy.Progress > maxProgress)
                {
                    maxProgress = enemy.Progress;
                }
            }

            if (maxProgress <= targetLeadProgress)
            {
                return;
            }

            float offset = maxProgress - targetLeadProgress;

            foreach (Enemy enemy in _activeEnemies)
            {
                if (enemy == null || enemy.IsTargetable == false)
                {
                    continue;
                }

                float rewoundProgress = Mathf.Max(0f, enemy.Progress - offset);

                enemy.Rewind(rewoundProgress, _rewindSpeed);
            }
        }

        protected override void Subscribe(Enemy enemy)
        {
            enemy.DeathCompleted += OnEnemyDeathCompleted;
            enemy.EndReached += OnEnemyEndReached;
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

        private Enemy GetEnemy(int index)
        {
            if (index < 0 || index >= _sceneEnemies.Length || _sceneEnemies[index] == null)
            {
                return Get();
            }

            Enemy enemy = _sceneEnemies[index];

            if (_activeEnemies.Contains(enemy))
            {
                return Get();
            }

            enemy.gameObject.SetActive(true);
            Subscribe(enemy);
            OnSpawned(enemy);

            return enemy;
        }

        private void OnEnemyDeathCompleted(Enemy enemy)
        {
            ReleaseEnemy(enemy);
            NotifyIfEnemiesCleared();
        }

        private void OnEnemyEndReached(Enemy enemy)
        {
            BaseReached?.Invoke(enemy);

            ReleaseEnemy(enemy);
            NotifyIfEnemiesCleared();
        }

        private void ReleaseEnemy(Enemy enemy)
        {
            if (_activeEnemies.Contains(enemy) == false)
            {
                return;
            }

            if (Array.IndexOf(_sceneEnemies, enemy) < 0)
            {
                Release(enemy);

                return;
            }

            enemy.DeathCompleted -= OnEnemyDeathCompleted;
            enemy.EndReached -= OnEnemyEndReached;
            enemy.gameObject.SetActive(false);

            OnReleased(enemy);
        }

        private void NotifyIfEnemiesCleared()
        {
            if (_activeEnemies.Count == 0)
            {
                EnemiesCleared?.Invoke();
            }
        }

        private void CleanupReservations()
        {
            _reservationCleanupBuffer.Clear();

            foreach (KeyValuePair<Enemy, Tank> reservation in _targetReservations)
            {
                if (reservation.Key == null ||
                    reservation.Key.IsTargetable == false ||
                    reservation.Value == null ||
                    reservation.Value.gameObject.activeInHierarchy == false)
                {
                    _reservationCleanupBuffer.Add(reservation.Key);
                }
            }

            foreach (Enemy enemy in _reservationCleanupBuffer)
            {
                _targetReservations.Remove(enemy);
            }
        }
    }
}