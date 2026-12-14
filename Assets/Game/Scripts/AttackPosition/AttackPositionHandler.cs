using TankVsMonsters.Tanks;
using UnityEngine;

namespace TankVsMonsters.AttackPositions
{
    [DisallowMultipleComponent]
    public class AttackPositionHandler : MonoBehaviour
    {
        [SerializeField] private AttackPosition[] _positions;

        public bool TryReserveFirstFree(Tank tank, out AttackPosition attackPosition)
        {
            attackPosition = null;

            if (tank == null || _positions == null)
            {
                return false;
            }

            foreach (AttackPosition position in _positions)
            {
                if (position == null || position.IsReady == false || position.TryReserve(tank) == false)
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