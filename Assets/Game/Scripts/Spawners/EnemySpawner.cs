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
        private const float CatchUpMultiplier = 3f;

        [SerializeField] private Enemy[] _sceneEnemies = Array.Empty<Enemy>();
        [SerializeField, Min(1)] private int _maxActiveEnemies = 24;
        [SerializeField] private float _distanceBetweenEnemies = 0.05f;
        [SerializeField] private float _rewindSpeed = 2f;

        private readonly List<Enemy> _activeEnemies = new();
        private readonly Dictionary<Enemy, Tank> _targetReservations = new();
        private readonly List<Enemy> _reservationCleanupBuffer = new();
        private readonly Queue<GameColor> _pendingColors = new();

        private SplineContainer _spline;
        private int _nextEnemyIndex;
        private float _rewindTime;
        private float _speedMultiplier = 1f;

        public event Action<Enemy> BaseReached;
        public event Action EnemiesCleared;

        public float AttackRange { get; set; } = 15f;

        public bool CollectionComplete { get; set; }

        private void LateUpdate()
        {
            if (CollectionComplete && _activeEnemies.Count > 0 && Time.timeScale > 0f)
            {
                SetSpeedMultiplier(CatchUpMultiplier);
            }
        }

        public void SetWaitingForLaunch(bool waiting)
        {
            SetSpeedMultiplier(waiting ? 0f : 1f);
        }

        private void SetSpeedMultiplier(float multiplier)
        {
            if (_speedMultiplier == multiplier)
            {
                return;
            }

            _speedMultiplier = multiplier;

            foreach (Enemy enemy in _activeEnemies)
            {
                enemy.SetSpeedMultiplier(multiplier);
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || _speedMultiplier == 0f || _pendingColors.Count == 0)
            {
                return;
            }

            if (_rewindTime > 0f)
            {
                _rewindTime -= Time.deltaTime;

                return;
            }

            int count = _activeEnemies.Count;

            if (count >= Mathf.Max(1, _maxActiveEnemies))
            {
                return;
            }

            if (count > 0 && _activeEnemies[count - 1].Progress < _distanceBetweenEnemies)
            {
                return;
            }

            SpawnAtProgress(_pendingColors.Dequeue(), _spline, _nextEnemyIndex, 0f);

            _nextEnemyIndex++;
        }

        public void SpawnAll(List<GameColor> order, SplineContainer spline)
        {
            int count = Mathf.Min(order.Count, Mathf.Max(1, _maxActiveEnemies));

            CollectionComplete = false;
            _speedMultiplier = 1f;
            _spline = spline;
            _nextEnemyIndex = count;
            _rewindTime = 0f;

            _pendingColors.Clear();

            for (int i = count; i < _sceneEnemies.Length; i++)
            {
                if (_sceneEnemies[i] != null)
                {
                    _sceneEnemies[i].gameObject.SetActive(false);
                }
            }

            for (int i = 0; i < count; i++)
            {
                Spawn(order[i], spline, i, count);
            }

            for (int i = count; i < order.Count; i++)
            {
                _pendingColors.Enqueue(order[i]);
            }
        }

        public Enemy Spawn(GameColor color, SplineContainer spline, int index, int totalCount)
        {
            float progress = (totalCount - 1 - index) * _distanceBetweenEnemies;

            return SpawnAtProgress(color, spline, index, progress);
        }

        public bool IsInRange(Tank attacker, Enemy enemy)
        {
            Vector3 offset = enemy.transform.position - attacker.transform.position;

            offset.y = 0f;

            return offset.sqrMagnitude <= AttackRange * AttackRange;
        }

        public bool HasEnemies(GameColor color)
        {
            if (_pendingColors.Contains(color))
            {
                return true;
            }

            foreach (Enemy enemy in _activeEnemies)
            {
                if (enemy != null && enemy.IsTargetable && enemy.Color == color)
                {
                    return true;
                }
            }

            return false;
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

                if (enemy.Progress <= greatestProgress || IsInRange(attacker, enemy) == false)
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

            _rewindTime = offset / Mathf.Max(0.01f, _rewindSpeed);

            float minimumProgress = 0f;

            for (int i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = _activeEnemies[i];

                if (enemy == null || enemy.IsTargetable == false)
                {
                    continue;
                }

                float rewoundProgress = Mathf.Max(minimumProgress, enemy.Progress - offset);

                minimumProgress = rewoundProgress + _distanceBetweenEnemies;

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

        private Enemy SpawnAtProgress(GameColor color, SplineContainer spline, int index, float progress)
        {
            Enemy enemy = GetEnemy(index);

            enemy.SetColor(color);
            enemy.SetSpline(spline);
            enemy.SetProgress(progress);
            enemy.SetSpeedMultiplier(_speedMultiplier);

            _activeEnemies.Add(enemy);
            enemy.StartMovement();

            return enemy;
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
            if (_activeEnemies.Count == 0 && _pendingColors.Count == 0)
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