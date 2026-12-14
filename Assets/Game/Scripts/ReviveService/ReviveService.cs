using System;
using TankVsMonsters.Core;
using TankVsMonsters.Spawners;
using UnityEngine;

namespace TankVsMonsters.Gameplay
{
    [DisallowMultipleComponent]
    public class ReviveService : MonoBehaviour
    {
        [SerializeField] private float _rewindProgress = 0.5f;

        private Base _base;
        private EnemySpawner _enemySpawner;
        private bool _used;

        public event Action Offered;
        public event Action Accepted;
        public event Action Declined;

        public bool IsAvailable => _used == false && _base != null && _enemySpawner != null;

        public void Initialize(Base baseRef, EnemySpawner enemySpawner)
        {
            _base = baseRef;
            _enemySpawner = enemySpawner;
            _used = false;
        }

        public bool TryOffer()
        {
            if (IsAvailable == false)
            {
                return false;
            }

            Offered?.Invoke();

            return true;
        }

        public void Accept()
        {
            if (IsAvailable == false)
            {
                return;
            }

            _used = true;

            if (_base != null)
            {
                _base.ResetLives();
            }

            if (_enemySpawner != null)
            {
                _enemySpawner.RewindAll(_rewindProgress);
            }

            Accepted?.Invoke();
        }

        public void Decline()
        {
            if (_used)
            {
                return;
            }

            _used = true;
            Declined?.Invoke();
        }
    }
}