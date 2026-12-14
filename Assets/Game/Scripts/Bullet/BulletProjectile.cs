using System;
using TankVsMonsters.Enemies;
using UnityEngine;

namespace TankVsMonsters.Bullets
{
    [DisallowMultipleComponent]
    public class BulletProjectile : MonoBehaviour
    {
        private const float DirectionEpsilon = 0.0001f;

        [SerializeField] private Vector3 _rotationOffset;

        private Enemy _target;
        private float _speed;
        private float _hitDistance;

        public event Action<BulletProjectile, Enemy, bool> Completed;

        public bool IsFlying { get; private set; }

        private void Update()
        {
            if (IsFlying == false)
            {
                return;
            }

            if (_target == null || _target.IsTargetable == false)
            {
                Complete(false);

                return;
            }

            Vector3 targetPosition = _target.transform.position;
            Vector3 direction = targetPosition - transform.position;
            float distance = direction.magnitude;

            if (distance <= _hitDistance)
            {
                transform.position = targetPosition;
                Complete(true);

                return;
            }

            float movementStep = _speed * Time.deltaTime;

            if (movementStep >= distance)
            {
                transform.position = targetPosition;
                Complete(true);

                return;
            }

            if (direction.sqrMagnitude <= DirectionEpsilon)
            {
                return;
            }

            Vector3 normalizedDirection = direction / distance;

            transform.position += normalizedDirection * movementStep;
            transform.rotation = Quaternion.LookRotation(normalizedDirection, Vector3.up) * Quaternion.Euler(_rotationOffset);
        }

        public bool Launch(Enemy target, float speed, float hitDistance)
        {
            if (IsFlying || target == null || target.IsTargetable == false || speed <= 0f)
            {
                return false;
            }

            _target = target;
            _speed = speed;
            _hitDistance = Mathf.Max(0.01f, hitDistance);
            IsFlying = true;

            return true;
        }

        public void ResetProjectile()
        {
            _target = null;
            _speed = 0f;
            _hitDistance = 0f;
            IsFlying = false;
            Completed = null;
        }

        private void Complete(bool hit)
        {
            Enemy completedTarget = _target;
            bool successfulHit = hit && completedTarget != null && completedTarget.IsTargetable;

            _target = null;
            IsFlying = false;

            if (successfulHit)
            {
                completedTarget.Die();
            }

            Completed?.Invoke(this, completedTarget, successfulHit);
        }
    }
}