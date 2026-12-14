using System;
using TankVsMonsters.Conveyors;
using TankVsMonsters.Core;
using TankVsMonsters.Enemies;
using TankVsMonsters.Enums;
using TankVsMonsters.Splines;
using TankVsMonsters.Visuals;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Bullets
{
    [RequireComponent(typeof(Colorable), typeof(SplineMover), typeof(BulletProjectile))]
    public class Bullet : PoolObject
    {
        private Colorable _colorable;
        private SplineMover _splineMover;
        private Vector3 _initialLocalScale;

        private Action<Bullet> _recycle;

        public BulletProjectile Projectile { get; private set; }

        public GameColor Color { get; private set; }

        public Conveyor Conveyor { get; private set; }

        private void Awake()
        {
            _colorable = GetComponent<Colorable>();
            _splineMover = GetComponent<SplineMover>();
            Projectile = GetComponent<BulletProjectile>();
            _initialLocalScale = transform.localScale;
        }

        public void SetColor(GameColor color)
        {
            Color = color;
            _colorable.SetColor(color);
        }

        public void SetSpline(SplineContainer spline)
        {
            _splineMover.SetSpline(spline);
        }

        public void SetProgress(float progress)
        {
            _splineMover.SetProgress(progress);
        }

        public void MoveToProgress(float progress)
        {
            _splineMover.MoveToProgress(progress);
        }

        public void StopMovement()
        {
            _splineMover.StopMovement();
        }

        public void SetRecycleHandler(Action<Bullet> recycle)
        {
            _recycle = recycle;
        }

        public void SetConveyor(Conveyor conveyor)
        {
            Conveyor = conveyor;
        }

        public void ClearConveyor()
        {
            Conveyor = null;
        }

        public void StoreAt(Transform slot)
        {
            if (slot == null)
            {
                return;
            }

            StopMovement();

            if (Projectile != null)
            {
                Projectile.ResetProjectile();
            }

            transform.SetParent(slot, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = _initialLocalScale;
        }

        public bool LaunchProjectile(Transform firePoint, Enemy target, float speed, float hitDistance)
        {
            if (firePoint == null || target == null || Projectile == null)
            {
                return false;
            }

            StopMovement();
            DetachFromParent();

            transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);

            return Projectile.Launch(target, speed, hitDistance);
        }

        public void Recycle()
        {
            if (_recycle == null)
            {
                PrepareForPool();
                Destroy(gameObject);

                return;
            }

            PrepareForPool();
            _recycle.Invoke(this);
        }

        public void PrepareForSpawn()
        {
            StopMovement();

            if (Projectile != null)
            {
                Projectile.ResetProjectile();
            }

            DetachFromParent();
        }

        public void PrepareForPool()
        {
            StopMovement();

            if (Projectile != null)
            {
                Projectile.ResetProjectile();
            }

            DetachFromParent();
        }

        public override void Deactivate()
        {
            PrepareForPool();

            base.Deactivate();
        }

        private void DetachFromParent()
        {
            transform.SetParent(null, false);
            transform.localScale = _initialLocalScale;
        }
    }
}