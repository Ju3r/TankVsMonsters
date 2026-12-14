using TankVsMonsters.AttackPositions;
using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    public class TankExitZone : MonoBehaviour
    {
        [SerializeField] private AttackPositionHandler _attackPositionHandler;

        private void OnTriggerEnter(Collider other)
        {
            TryTakeExit(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryTakeExit(other);
        }

        private void TryTakeExit(Collider other)
        {
            Tank tank = other.GetComponentInParent<Tank>();

            if (tank == null || tank.State != TankState.SeekingExit || _attackPositionHandler == null)
            {
                return;
            }

            if (_attackPositionHandler.TryReserveFirstFree(tank, out AttackPosition attackPosition) == false)
            {
                return;
            }

            if (tank.TryMoveToAttackPosition(attackPosition))
            {
                return;
            }

            attackPosition.Release(tank);
        }
    }
}