using System;
using TankVsMonsters.Core;
using TankVsMonsters.Economy;
using TankVsMonsters.Progress;
using TankVsMonsters.Spawners;
using UnityEngine;

namespace TankVsMonsters.Gameplay
{
    [DisallowMultipleComponent]
    public class GameSession : MonoBehaviour
    {
        private const int NoLevelIndex = -1;

        [SerializeField] private Base _base;
        [SerializeField] private EnemySpawner _enemySpawner;

        private int _levelIndex = NoLevelIndex;
        private bool _isFinished;

        public event Action WinCompleted;
        public event Action LossCompleted;
        public event Action<int, int> LevelCompleted;

        public int EarnedCoins { get; private set; }

        public bool IsDoubled { get; private set; }

        public int LevelIndex => _levelIndex;

        public int LostLives => _base != null ? _base.MaxLives - _base.Lives : 0;

        public int StarRating => Mathf.Max(0, (_base != null ? _base.MaxLives : 0) - LostLives);

        public void Initialize(Base baseRef, EnemySpawner enemySpawner, int levelIndex = NoLevelIndex)
        {
            Cleanup();

            _base = baseRef;
            _enemySpawner = enemySpawner;
            _levelIndex = levelIndex;
            EarnedCoins = 0;
            IsDoubled = false;
            _isFinished = false;

            if (_enemySpawner != null)
            {
                _enemySpawner.EnemiesCleared += OnEnemiesCleared;
            }

            if (_base != null)
            {
                _base.Destroyed += OnBaseDestroyed;
            }
        }

        public bool TryDoubleReward()
        {
            if (EarnedCoins <= 0 || IsDoubled)
            {
                return false;
            }

            IsDoubled = true;
            GameWallet.Instance.AddReward(EarnedCoins);
            EarnedCoins *= 2;

            return true;
        }

        public void ResetForRevive()
        {
            _isFinished = false;
        }

        private void OnDisable()
        {
            Cleanup();
        }

        private void Cleanup()
        {
            if (_enemySpawner != null)
            {
                _enemySpawner.EnemiesCleared -= OnEnemiesCleared;
            }

            if (_base != null)
            {
                _base.Destroyed -= OnBaseDestroyed;
            }

            _enemySpawner = null;
            _base = null;
        }

        private void OnEnemiesCleared()
        {
            if (_isFinished)
            {
                return;
            }

            if (_base == null || _base.IsDestroyed)
            {
                return;
            }

            _isFinished = true;

            int stars = StarRating;

            if (_levelIndex >= 0)
            {
                PlayerProgress.RecordLevelResult(_levelIndex, stars);
                EarnedCoins = GameWallet.Reward(_levelIndex, stars);
                GameWallet.Instance.AddReward(EarnedCoins);
            }

            WinCompleted?.Invoke();
            LevelCompleted?.Invoke(_levelIndex, stars);
        }

        private void OnBaseDestroyed()
        {
            if (_isFinished)
            {
                return;
            }

            _isFinished = true;
            LossCompleted?.Invoke();
        }
    }
}