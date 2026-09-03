using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class Level : MonoBehaviour
{
    [SerializeField] private LevelConfigurator _levelConfigurator;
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
        _enemySpawner.ReachedBase += OnEnemyReachedBase;
    }

    private void OnDisable()
    {
        _enemySpawner.ReachedBase -= OnEnemyReachedBase;

        foreach (Tank tank in _spawnedTanks)
            UnsubscribeTank(tank);

        _spawnedTanks.Clear();
    }

    private void Start()
    {
        SpawnLevel();
    }

    private void SpawnLevel()
    {
        if (_levelConfigurator == null)
            return;

        List<GameColor> monsterOrder = _levelConfigurator.BuildMonsterOrder();

        SpawnEnemies(monsterOrder);
        SpawnTanks(_levelConfigurator.BuildTankOrder());
        SpawnBullets(_levelConfigurator.BuildConveyorBulletOrders());

        InitializeServices(monsterOrder.Count);
    }

    private void SpawnEnemies(List<GameColor> order)
    {
        if (_enemySpawner == null)
            return;

        for (int i = 0; i < order.Count; i++)
            _enemySpawner.Spawn(order[i], _splineContainer, i, order.Count);
    }

    private void SpawnTanks(List<GameColor> order)
    {
        if (_tankSpawner == null)
            return;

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
            return;

        if (_conveyors == null || _conveyors.Length != _levelConfigurator.ConveyorCount)
            return;

        int count = Mathf.Min(orders.Count, _conveyors.Length);

        for (int conveyorIndex = 0; conveyorIndex < count; conveyorIndex++)
        {
            List<GameColor> order = orders[conveyorIndex];

            foreach (GameColor color in order)
                _bulletSpawner.Spawn(color, _conveyors[conveyorIndex]);
        }
    }

    private void InitializeServices(int totalMonsters)
    {
        if (_gameSession != null)
            _gameSession.Initialize(_base, _enemySpawner, totalMonsters, ResolveLevelIndex());

        if (_reviveService != null)
            _reviveService.Initialize(_base, _enemySpawner);
    }

    private int ResolveLevelIndex()
    {
        return LevelCatalogIndex.CurrentLevelIndex;
    }

    private void SubscribeTank(Tank tank)
    {
        tank.ReadyToAttack += OnTankReadyToAttack;
        tank.CompletedAttackCycle += OnTankCompletedAttackCycle;
    }

    private void UnsubscribeTank(Tank tank)
    {
        tank.ReadyToAttack -= OnTankReadyToAttack;
        tank.CompletedAttackCycle -= OnTankCompletedAttackCycle;
    }

    private void OnTankReadyToAttack(Tank tank)
    {
        if (tank == null || _enemySpawner == null)
            return;

        if (tank.Controller != null && tank.Controller.TryBeginAttack(_enemySpawner))
            return;

        tank.LeaveAttackPosition();
    }

    private void OnTankCompletedAttackCycle(Tank tank)
    {
        if (tank == null)
            return;

        UnsubscribeTank(tank);
        _spawnedTanks.Remove(tank);
    }

    private void OnEnemyReachedBase(Enemy enemy)
    {
        if (_base == null)
            return;

        _base.TakeHit();
    }
}