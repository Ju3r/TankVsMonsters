using System.Collections.Generic;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Core;
using TankVsMonsters.Enemies;
using TankVsMonsters.Enums;
using TankVsMonsters.Gameplay;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Levels
{
    public class Level : MonoBehaviour
    {
        [SerializeField] private LevelConfigurator _levelConfigurator;
        [SerializeField] private GameObject _layoutPreview;
        [SerializeField] private Base _base;
        [SerializeField] private EnemySpawner _enemySpawner;
        [SerializeField] private TankSpawner _tankSpawner;
        [SerializeField] private BulletSpawner _bulletSpawner;
        [SerializeField] private Conveyor[] _conveyors;
        [SerializeField] private SplineContainer _splineContainer;
        [SerializeField] private GameSession _gameSession;
        [SerializeField] private ReviveService _reviveService;

        private readonly List<Tank> _spawnedTanks = new();

        private void OnEnable()
        {
            if (_enemySpawner != null)
            {
                _enemySpawner.BaseReached += OnEnemyBaseReached;
            }
        }

        private void OnDisable()
        {
            if (_enemySpawner != null)
            {
                _enemySpawner.BaseReached -= OnEnemyBaseReached;
            }

            foreach (Tank tank in _spawnedTanks)
            {
                UnsubscribeTank(tank);
            }

            _spawnedTanks.Clear();
        }

        private void Start()
        {
            if (_layoutPreview != null)
            {
                _layoutPreview.SetActive(false);
            }

            SpawnLevel();
        }

        private void SpawnLevel()
        {
            if (_levelConfigurator == null)
            {
                return;
            }

            List<GameColor> monsterOrder = _levelConfigurator.BuildMonsterOrder();

            SpawnEnemies(monsterOrder);
            SpawnTanks(_levelConfigurator.BuildTankOrder());
            SpawnBullets(_levelConfigurator.BuildConveyorBulletOrders());

            InitializeServices();
        }

        private void SpawnEnemies(List<GameColor> order)
        {
            if (_enemySpawner == null)
            {
                return;
            }

            _enemySpawner.SpawnAll(order, _splineContainer);
        }

        private void SpawnTanks(List<GameColor> order)
        {
            if (_tankSpawner == null)
            {
                return;
            }

            foreach (GameColor color in order)
            {
                Tank tank = _tankSpawner.Spawn(color);

                if (tank != null)
                {
                    _spawnedTanks.Add(tank);
                    SubscribeTank(tank);
                }
            }
        }

        private void SpawnBullets(List<List<GameColor>> orders)
        {
            if (_bulletSpawner == null)
            {
                return;
            }

            if (_conveyors == null || _conveyors.Length != _levelConfigurator.ConveyorCount)
            {
                return;
            }

            int count = Mathf.Min(orders.Count, _conveyors.Length);

            for (int conveyorIndex = 0; conveyorIndex < count; conveyorIndex++)
            {
                List<GameColor> order = orders[conveyorIndex];

                foreach (GameColor color in order)
                {
                    _bulletSpawner.Spawn(color, _conveyors[conveyorIndex]);
                }
            }
        }

        private void InitializeServices()
        {
            if (_gameSession != null)
            {
                _gameSession.Initialize(_base, _enemySpawner, ResolveLevelIndex());
            }

            if (_reviveService != null)
            {
                _reviveService.Initialize(_base, _enemySpawner);
            }
        }

        private int ResolveLevelIndex()
        {
            return LevelCatalogIndex.CurrentLevelIndex;
        }

        private void SubscribeTank(Tank tank)
        {
            tank.AttackReadied += OnTankAttackReadied;
            tank.AttackCycleCompleted += OnTankAttackCycleCompleted;
        }

        private void UnsubscribeTank(Tank tank)
        {
            if (tank == null)
            {
                return;
            }

            tank.AttackReadied -= OnTankAttackReadied;
            tank.AttackCycleCompleted -= OnTankAttackCycleCompleted;
        }

        private void OnTankAttackReadied(Tank tank)
        {
            if (tank == null || _enemySpawner == null)
            {
                return;
            }

            if (tank.Controller != null && tank.Controller.TryBeginAttack(_enemySpawner))
            {
                return;
            }

            tank.LeaveAttackPosition();
        }

        private void OnTankAttackCycleCompleted(Tank tank)
        {
            if (tank == null)
            {
                return;
            }

            UnsubscribeTank(tank);
            _spawnedTanks.Remove(tank);
        }

        private void OnEnemyBaseReached(Enemy enemy)
        {
            if (_base == null)
            {
                return;
            }

            _base.TakeHit();
        }
    }
}