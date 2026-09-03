using UnityEngine;

public class TankExitZone : MonoBehaviour
{
    [SerializeField] private AttackPositionHandler _attackPositionHandler;

    private void OnTriggerEnter(Collider other)
    {
        Tank tank = other.GetComponentInParent<Tank>();

        if (tank == null || tank.State != TankState.SeekingExit || _attackPositionHandler == null)
            return;

        if (_attackPositionHandler.TryReserveFirstFree(tank, out AttackPosition attackPosition) == false)
            return;

        if (tank.TryMoveToAttackPosition(attackPosition))
            return;

        attackPosition.Release(tank);
    }
}