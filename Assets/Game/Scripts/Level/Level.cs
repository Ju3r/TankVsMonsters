using System.Collections.Generic;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Core;
using TankVsMonsters.Economy;
using TankVsMonsters.Enemies;
using TankVsMonsters.Enums;
using TankVsMonsters.Gameplay;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks;
using TankVsMonsters.UI.Panels;
using UnityEngine;
using UnityEngine.SceneManagement;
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

        private void LateUpdate()
        {
            if (_enemySpawner == null || _enemySpawner.CollectionComplete || _spawnedTanks.Count == 0 ||
                _conveyors == null || _conveyors.Length == 0)
            {
                return;
            }

            foreach (Conveyor conveyor in _conveyors)
            {
                if (conveyor == null || conveyor.IsEmpty == false)
                {
                    return;
                }
            }

            _enemySpawner.CollectionComplete = true;

            TrackCounter counter = FindFirstObjectByType<TrackCounter>();

            if (counter != null)
            {
                counter.ShowSpeedUp();
            }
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

            if (ResolveLevelIndex() == 0)
            {
                LevelTutorial.TryShow(_spawnedTanks, _conveyors, _enemySpawner);
            }
        }

        [ContextMenu("Reset Tutorial")]
        private void ResetTutorial()
        {
            LevelTutorial.ResetProgress();
        }

        private void SpawnEnemies(List<GameColor> order)
        {
            if (_enemySpawner == null)
            {
                return;
            }

            _enemySpawner.AttackRange = GameWallet.Instance.BeginLevel();
            _enemySpawner.SpawnAll(order, _splineContainer);
        }

        private void SpawnTanks(List<GameColor> order)
        {
            if (_tankSpawner == null)
            {
                return;
            }

            ShuffleTankLines(order, _tankSpawner.LineCount);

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

        private void ShuffleTankLines(List<GameColor> order, int lineCount)
        {
            int index = ResolveLevelIndex();

            if (index < 0)
            {
                string scene = SceneManager.GetActiveScene().name;

                if (scene.StartsWith("Level_") && int.TryParse(scene.Substring(6), out int number))
                {
                    index = number - 1;
                }
            }

            if (index < 3 || lineCount < 2)
            {
                return;
            }

            int offset = 0;

            for (int start = order.Count - order.Count % lineCount - lineCount; start >= 0; start -= lineCount)
            {
                offset = (offset + UnityEngine.Random.Range(1, lineCount)) % lineCount;
                List<GameColor> row = order.GetRange(start, lineCount);

                for (int i = 0; i < lineCount; i++)
                {
                    order[start + i] = row[(i + offset) % lineCount];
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