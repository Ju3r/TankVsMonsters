using TankVsMonsters.Bullets;
using TankVsMonsters.Enemies;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks;

namespace TankVsMonsters.Core
{
    public readonly struct PendingShot
    {
        public PendingShot(Bullet bullet, Enemy target, Tank owner, EnemySpawner enemySpawner)
        {
            Bullet = bullet;
            Target = target;
            Owner = owner;
            EnemySpawner = enemySpawner;
        }

        public Bullet Bullet { get; }

        public Enemy Target { get; }

        public Tank Owner { get; }

        public EnemySpawner EnemySpawner { get; }

        public BulletProjectile Projectile => Bullet != null ? Bullet.Projectile : null;
    }
}