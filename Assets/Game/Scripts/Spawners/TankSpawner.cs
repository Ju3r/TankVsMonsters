using System.Collections.Generic;
using TankVsMonsters.Enums;
using TankVsMonsters.Tanks;
using TankVsMonsters.Tanks.Lines;
using UnityEngine;

namespace TankVsMonsters.Spawners
{
    public class TankSpawner : Spawner<Tank>
    {
        [SerializeField] private TankEntryRoute[] _lineRoutes;
        [SerializeField] private float _distanceBetweenTanks = 1f;

        private readonly List<TankLine> _lines = new();

        private int _spawnPointIndex;

        public int LineCount => _lines.Count;

        public Tank GetFirstTank(int lineIndex)
        {
            return lineIndex >= 0 && lineIndex < _lines.Count ? _lines[lineIndex].FirstTank : null;
        }

        protected override void Awake()
        {
            base.Awake();

            BuildLines();
        }

        public Tank Spawn(GameColor color)
        {
            TankLine line = GetNextLine();

            if (line == null)
            {
                return null;
            }

            Tank tank = Get();

            tank.SetColor(color);

            if (line.Add(tank) == false)
            {
                Release(tank);

                return null;
            }

            return tank;
        }

        protected override void Subscribe(Tank tank)
        {
            tank.QueueExited += OnTankQueueExited;
            tank.AttackCycleCompleted += OnTankAttackCycleCompleted;
        }

        protected override void OnSpawned(Tank tank)
        {
            tank.ResetForSpawn();
        }

        protected override void OnReleased(Tank tank)
        {
            foreach (TankLine line in _lines)
            {
                line.Remove(tank);
            }

            tank.ResetForSpawn();
        }

        private void BuildLines()
        {
            _lines.Clear();

            if (_lineRoutes == null)
            {
                return;
            }

            foreach (TankEntryRoute route in _lineRoutes)
            {
                if (route == null)
                {
                    continue;
                }

                _lines.Add(new TankLine(route, _distanceBetweenTanks));
            }
        }

        private TankLine GetNextLine()
        {
            if (_lines.Count == 0)
            {
                return null;
            }

            if (_spawnPointIndex >= _lines.Count)
            {
                _spawnPointIndex = 0;
            }

            TankLine line = _lines[_spawnPointIndex];

            _spawnPointIndex++;

            if (_spawnPointIndex >= _lines.Count)
            {
                _spawnPointIndex = 0;
            }

            return line;
        }

        private void OnTankQueueExited(Tank tank)
        {
            TankLine line = FindLine(tank);

            if (line != null)
            {
                line.Remove(tank);
            }
        }

        private void OnTankAttackCycleCompleted(Tank tank)
        {
            if (tank != null && tank.gameObject.activeInHierarchy)
            {
                Release(tank);
            }
        }

        private TankLine FindLine(Tank tank)
        {
            foreach (TankLine line in _lines)
            {
                if (line.Contains(tank))
                {
                    return line;
                }
            }

            return null;
        }
    }
}