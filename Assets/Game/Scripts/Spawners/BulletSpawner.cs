using TankVsMonsters.Bullets;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Enums;

namespace TankVsMonsters.Spawners
{
    public class BulletSpawner : Spawner<Bullet>
    {
        public Bullet Spawn(GameColor color, Conveyor conveyor)
        {
            if (conveyor == null)
            {
                return null;
            }

            Bullet bullet = Get();

            bullet.SetRecycleHandler(ReturnToPool);
            bullet.SetColor(color);
            conveyor.Add(bullet);

            return bullet;
        }

        protected override void OnSpawned(Bullet bullet)
        {
            bullet.PrepareForSpawn();
        }

        protected override void OnReleased(Bullet bullet)
        {
            Conveyor conveyor = bullet.Conveyor;

            if (conveyor != null)
            {
                conveyor.Remove(bullet);
            }

            bullet.PrepareForPool();
        }

        private void ReturnToPool(Bullet bullet)
        {
            if (bullet != null)
            {
                Release(bullet);
            }
        }
    }
}