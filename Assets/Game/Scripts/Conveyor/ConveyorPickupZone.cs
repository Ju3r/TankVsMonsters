using TankVsMonsters.Bullets;
using TankVsMonsters.Tanks;
using UnityEngine;

namespace TankVsMonsters.Conveyors
{
    public class ConveyorPickupZone : MonoBehaviour
    {
        [SerializeField] private Conveyor _conveyor;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Tank tank))
            {
                CollectBullets(tank);
            }
        }

        private void CollectBullets(Tank tank)
        {
            if (_conveyor == null || tank == null)
            {
                return;
            }

            while (_conveyor.TryPeekNextBullet(out Bullet nextBullet) && tank.CanCollectBullet(nextBullet.Color))
            {
                if (_conveyor.TryTakeNextBullet(out Bullet takenBullet) == false)
                {
                    break;
                }

                if (tank.TryLoadBullet(takenBullet))
                {
                    continue;
                }

                if (_conveyor.ReturnToFront(takenBullet))
                {
                    continue;
                }

                takenBullet.Recycle();

                break;
            }
        }
    }
}