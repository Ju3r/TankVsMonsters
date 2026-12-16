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
        [SerializeField, Min(0.01f)] private float _pickupDuration = 0.23f;
        [SerializeField, Min(0f)] private float _pickupHeight = 1.65f;

        private Vector3 _pickupStart;
        private float _pickupTime;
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

            _pickupStart = transform.position;
            _pickupTime = _pickupDuration;
            transform.SetParent(slot, true);
            transform.localRotation = Quaternion.identity;
            transform.localScale = _initialLocalScale;
        }

        private void LateUpdate()
        {
            if (_pickupTime <= 0f || transform.parent == null)
            {
                return;
            }

            _pickupTime = Mathf.Max(0f, _pickupTime - Time.deltaTime);
            float progress = 1f - _pickupTime / _pickupDuration;
            float height = 4f * _pickupHeight * progress * (1f - progress);

            transform.position = Vector3.Lerp(_pickupStart, transform.parent.position, progress) + Vector3.up * height;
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
            _pickupTime = 0f;
            transform.SetParent(null, false);
            transform.localScale = _initialLocalScale;
        }
    }
}