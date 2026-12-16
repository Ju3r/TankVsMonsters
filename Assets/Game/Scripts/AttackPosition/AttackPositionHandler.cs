using System.Collections.Generic;
using TankVsMonsters.Tanks;
using UnityEngine;

namespace TankVsMonsters.AttackPositions
{
    [DisallowMultipleComponent]
    public class AttackPositionHandler : MonoBehaviour
    {
        [SerializeField] private AttackPosition[] _positions;
        [SerializeField] private AttackPosition[] _bonusPositions = new AttackPosition[0];

        private readonly HashSet<AttackPosition> _unlocked = new();

        public bool IsLocked(AttackPosition position)
        {
            return System.Array.IndexOf(_bonusPositions, position) >= 0 && _unlocked.Contains(position) == false;
        }

        public void Unlock(AttackPosition position)
        {
            if (IsLocked(position))
            {
                _unlocked.Add(position);
            }
        }

        public bool TryReserveFirstFree(Tank tank, out AttackPosition attackPosition)
        {
            attackPosition = null;

            if (tank == null || _positions == null)
            {
                return false;
            }

            foreach (AttackPosition position in _positions)
            {
                if (position == null || IsLocked(position) || position.IsReady == false || position.TryReserve(tank) == false)
                {
                    continue;
                }

                attackPosition = position;

                return true;
            }

            return false;
        }
    }
}