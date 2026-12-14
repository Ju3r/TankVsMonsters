using System.Collections.Generic;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Core;
using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Levels
{
    [CreateAssetMenu(fileName = FileName, menuName = MenuName)]
    public class LevelConfigurator : ScriptableObject
    {
        public const string MonsterOrderFieldName = nameof(_monsterOrder);
        public const string TankOrderFieldName = nameof(_tankOrder);
        public const string BulletOrderFieldName = nameof(_bulletOrder);
        public const string ConveyorCountFieldName = nameof(_conveyorCount);
        public const string ConveyorBulletOrdersFieldName = nameof(_conveyorBulletOrders);

        public const int MonstersPerTank = GameplayRules.TankAmmoCapacity;

        private const string FileName = "LevelConfig";
        private const string MenuName = "Game/Level Config";

        [SerializeField] private List<GameColor> _monsterOrder = new();
        [SerializeField] private List<GameColor> _tankOrder = new();
        [SerializeField] private List<GameColor> _bulletOrder = new();
        [SerializeField] private int _conveyorCount = 1;
        [SerializeField] private List<ConveyorBulletOrder> _conveyorBulletOrders = new();

        [SerializeField, HideInInspector] private bool _derivedOrdersInitialized;
        [SerializeField, HideInInspector] private int _derivedOrdersMonsterHash;

        public int ConveyorCount => Mathf.Max(1, _conveyorCount);

        public bool HasGeneratedDerivedOrders => _derivedOrdersInitialized;

        public int GeneratedOrdersMonsterHash => _derivedOrdersMonsterHash;

        public bool AreDerivedOrdersOutOfDate()
        {
            return _derivedOrdersInitialized == false ||
                   _derivedOrdersMonsterHash != GetMonsterOrderHash();
        }

        public List<GameColor> BuildMonsterOrder()
        {
            return new List<GameColor>(_monsterOrder ?? new List<GameColor>());
        }

        public List<GameColor> BuildTankOrder()
        {
            return new List<GameColor>(_tankOrder ?? new List<GameColor>());
        }

        public List<GameColor> BuildBulletOrder()
        {
            return new List<GameColor>(_bulletOrder ?? new List<GameColor>());
        }

        public List<List<GameColor>> BuildConveyorBulletOrders()
        {
            List<List<GameColor>> result = new(ConveyorCount);

            for (int i = 0; i < ConveyorCount; i++)
            {
                if (_conveyorBulletOrders != null &&
                    i < _conveyorBulletOrders.Count &&
                    _conveyorBulletOrders[i] != null)
                {
                    result.Add(_conveyorBulletOrders[i].BuildOrder());
                }
                else
                {
                    result.Add(new List<GameColor>());
                }
            }

            return result;
        }

        public int GetMonsterCount(GameColor color)
        {
            int count = 0;

            if (_monsterOrder == null)
            {
                return count;
            }

            foreach (GameColor entry in _monsterOrder)
            {
                if (entry == color)
                {
                    count++;
                }
            }

            return count;
        }

        public int GetTankCount(GameColor color)
        {
            return GetMonsterCount(color) / MonstersPerTank;
        }

        public int GetBulletCount(GameColor color)
        {
            return GetMonsterCount(color);
        }

        public List<GameColor> GetColorsWithInvalidTankCount()
        {
            List<GameColor> invalid = new();

            foreach (GameColor color in GetAllColors())
            {
                if (GetMonsterCount(color) % MonstersPerTank != 0)
                {
                    invalid.Add(color);
                }
            }

            return invalid;
        }

        public int GetMonsterOrderHash()
        {
            return CalculateMonsterOrderHash(_monsterOrder);
        }

        public void RegenerateDerivedOrders()
        {
            _monsterOrder ??= new List<GameColor>();
            _tankOrder ??= new List<GameColor>();
            _bulletOrder ??= new List<GameColor>();

            Dictionary<GameColor, int> tankTargets = new();
            Dictionary<GameColor, int> bulletTargets = new();

            foreach (GameColor color in GetAllColors())
            {
                tankTargets[color] = GetMonsterCount(color) / MonstersPerTank;
                bulletTargets[color] = GetMonsterCount(color);
            }

            _tankOrder = ReconcileOrder(_tankOrder, tankTargets);
            _bulletOrder = ReconcileOrder(_bulletOrder, bulletTargets);
            _conveyorBulletOrders = SplitSequentially(_bulletOrder, ConveyorCount);

            _derivedOrdersMonsterHash = GetMonsterOrderHash();
            _derivedOrdersInitialized = true;
        }

        public static int CalculateMonsterOrderHash(IList<GameColor> order)
        {
            unchecked
            {
                int hash = 17;
                int count = order?.Count ?? 0;

                hash = hash * 31 + count;

                if (order == null)
                {
                    return hash;
                }

                foreach (GameColor color in order)
                {
                    hash = hash * 31 + ((int)color + 1);
                }

                return hash;
            }
        }

        private static List<GameColor> ReconcileOrder(List<GameColor> currentOrder, Dictionary<GameColor, int> targets)
        {
            Dictionary<GameColor, int> remaining = new(targets);
            List<GameColor> result = new();

            if (currentOrder != null)
            {
                foreach (GameColor color in currentOrder)
                {
                    if (remaining.TryGetValue(color, out int left) == false || left <= 0)
                    {
                        continue;
                    }

                    result.Add(color);
                    remaining[color] = left - 1;
                }
            }

            foreach (GameColor color in GetAllColors())
            {
                for (int i = 0; i < remaining[color]; i++)
                {
                    result.Add(color);
                }
            }

            return result;
        }

        private static List<ConveyorBulletOrder> SplitSequentially(List<GameColor> order, int conveyorCount)
        {
            int count = Mathf.Max(1, conveyorCount);
            int total = order?.Count ?? 0;
            int commonCount = total / count;
            int remainder = total % count;
            int sourceIndex = 0;

            List<ConveyorBulletOrder> result = new(count);

            for (int conveyorIndex = 0; conveyorIndex < count; conveyorIndex++)
            {
                int countForConveyor = commonCount + (conveyorIndex < remainder ? 1 : 0);

                List<GameColor> conveyorOrder = new(countForConveyor);

                for (int i = 0; i < countForConveyor; i++)
                {
                    conveyorOrder.Add(order[sourceIndex++]);
                }

                ConveyorBulletOrder line = new();
                line.SetOrder(conveyorOrder);
                result.Add(line);
            }

            return result;
        }

        private static IEnumerable<GameColor> GetAllColors()
        {
            yield return GameColor.Red;
            yield return GameColor.Blue;
            yield return GameColor.Yellow;
            yield return GameColor.Green;
        }
    }
}