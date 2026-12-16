using System;
using System.Collections.Generic;
using TankVsMonsters.Audio;
using TankVsMonsters.Bullets;
using TankVsMonsters.Core;
using TankVsMonsters.Enemies;
using TankVsMonsters.Spawners;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TankAmmo))]
    public class TankAttack : MonoBehaviour
    {
        private const float DirectionEpsilon = 0.0001f;

        [SerializeField] private Transform _rotatingPart;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _rotationSpeed = 180f;
        [SerializeField] private float _aimTolerance = 3f;
        [SerializeField] private Vector3 _rotationOffset;

        [SerializeField] private float _projectileSpeed = 15f;
        [SerializeField] private float _hitDistance = 0.25f;

        [SerializeField] private float _fireInterval = 0.25f;
        [SerializeField] private float _targetSearchInterval = 0.2f;

        private readonly List<PendingShot> _pendingShots = new();

        private Tank _tank;
        private TankAmmo _ammo;
        private EnemySpawner _enemySpawner;
        private Enemy _reservedTarget;
        private Bullet _activeBullet;

        private float _fireCooldown;
        private float _targetSearchCooldown;
        private bool _isAttacking;

        public event Action AttackFinished;
        public event Action PendingShotsCompleted;

        public bool HasPendingShots => _pendingShots.Count > 0;

        private Transform RotatingPart => _rotatingPart != null ? _rotatingPart : transform;

        private void Awake()
        {
            _tank = GetComponent<Tank>();
            _ammo = GetComponent<TankAmmo>();
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || _isAttacking == false)
            {
                return;
            }

            _fireCooldown = Mathf.Max(0f, _fireCooldown - Time.deltaTime);
            _targetSearchCooldown = Mathf.Max(0f, _targetSearchCooldown - Time.deltaTime);

            if (_activeBullet != null)
            {
                return;
            }

            if (_ammo.Count == 0)
            {
                FinishAttack();

                return;
            }

            if (_reservedTarget == null)
            {
                TryFindTarget();

                if (_reservedTarget == null)
                {
                    return;
                }
            }

            if (_reservedTarget.IsTargetable == false || _enemySpawner.IsInRange(_tank, _reservedTarget) == false)
            {
                ReleaseReservedTarget();
                _targetSearchCooldown = _targetSearchInterval;

                return;
            }

            if (TryAimAtTarget() && _fireCooldown <= 0f)
            {
                Fire();
            }
        }

        private void OnDisable()
        {
            CancelAttack();
        }

        private void OnDestroy()
        {
            CompletePendingShots();
        }

        public bool Begin(EnemySpawner enemySpawner)
        {
            if (_isAttacking || enemySpawner == null || _firePoint == null || _ammo.Count == 0)
            {
                return false;
            }

            _enemySpawner = enemySpawner;
            _reservedTarget = null;
            _activeBullet = null;
            _fireCooldown = 0f;
            _targetSearchCooldown = 0f;
            _isAttacking = true;

            return true;
        }

        public void CancelAttack()
        {
            if (_activeBullet != null)
            {
                BulletProjectile projectile = _activeBullet.Projectile;

                if (projectile != null)
                {
                    projectile.Completed -= OnProjectileCompleted;
                }

                ReleaseActiveBullet();
            }

            ReleaseReservedTarget();

            _enemySpawner = null;
            _fireCooldown = 0f;
            _targetSearchCooldown = 0f;
            _isAttacking = false;
        }

        private void TryFindTarget()
        {
            if (_targetSearchCooldown > 0f || _enemySpawner == null)
            {
                return;
            }

            if (_enemySpawner.TryReserveTarget(_tank.Color, _tank, out Enemy target))
            {
                _reservedTarget = target;

                return;
            }

            if (_enemySpawner.HasEnemies(_tank.Color) == false)
            {
                FinishAttack();

                return;
            }

            _targetSearchCooldown = _targetSearchInterval;
        }

        private bool TryAimAtTarget()
        {
            Vector3 direction = _reservedTarget.transform.position - RotatingPart.position;

            if (direction.sqrMagnitude <= DirectionEpsilon)
            {
                return true;
            }

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up) * Quaternion.Euler(_rotationOffset);

            if (_rotationSpeed <= 0f)
            {
                RotatingPart.rotation = targetRotation;
            }
            else
            {
                RotatingPart.rotation = Quaternion.RotateTowards(
                    RotatingPart.rotation,
                    targetRotation,
                    _rotationSpeed * Time.deltaTime);
            }

            float angle = Quaternion.Angle(RotatingPart.rotation, targetRotation);

            return angle <= _aimTolerance;
        }

        private void Fire()
        {
            if (_reservedTarget == null || _reservedTarget.IsTargetable == false || _ammo.TryTakeNext(out Bullet bullet) == false)
            {
                ReleaseReservedTarget();

                return;
            }

            _activeBullet = bullet;

            BulletProjectile projectile = bullet.Projectile;

            if (projectile == null)
            {
                HandleLaunchFailure();

                return;
            }

            projectile.Completed += OnProjectileCompleted;

            if (bullet.LaunchProjectile(_firePoint, _reservedTarget, _projectileSpeed, _hitDistance))
            {
                GameAudio.Play(SoundEffect.Pop);

                if (_ammo.Count == 0)
                {
                    DetachActiveShotAndFinish();
                }

                return;
            }

            projectile.Completed -= OnProjectileCompleted;
            HandleLaunchFailure();
        }

        private void DetachActiveShotAndFinish()
        {
            if (_activeBullet == null)
            {
                FinishAttack();

                return;
            }

            PendingShot pendingShot = new(_activeBullet, _reservedTarget, _tank, _enemySpawner);

            BulletProjectile projectile = pendingShot.Projectile;

            if (projectile == null)
            {
                FinishPendingShot(pendingShot);
            }
            else
            {
                _pendingShots.Add(pendingShot);

                projectile.Completed -= OnProjectileCompleted;
                projectile.Completed += OnPendingShotCompleted;
            }

            _activeBullet = null;
            _reservedTarget = null;

            FinishAttack();
        }

        private void HandleLaunchFailure()
        {
            ReleaseReservedTarget();
            ReleaseActiveBullet();

            _fireCooldown = _fireInterval;
            _targetSearchCooldown = _targetSearchInterval;

            if (_ammo.Count == 0)
            {
                FinishAttack();
            }
        }

        private void OnProjectileCompleted(BulletProjectile projectile, Enemy completedTarget, bool hit)
        {
            if (_activeBullet == null || projectile != _activeBullet.Projectile)
            {
                return;
            }

            projectile.Completed -= OnProjectileCompleted;

            ReleaseReservedTarget();
            ReleaseActiveBullet();

            _fireCooldown = _fireInterval;
            _targetSearchCooldown = 0f;

            if (_ammo.Count == 0)
            {
                FinishAttack();
            }
        }

        private void OnPendingShotCompleted(BulletProjectile projectile, Enemy completedTarget, bool hit)
        {
            if (projectile == null)
            {
                return;
            }

            projectile.Completed -= OnPendingShotCompleted;

            for (int i = 0; i < _pendingShots.Count; i++)
            {
                PendingShot pendingShot = _pendingShots[i];

                if (pendingShot.Projectile != projectile)
                {
                    continue;
                }

                _pendingShots.RemoveAt(i);
                FinishPendingShot(pendingShot);

                if (_pendingShots.Count == 0)
                {
                    PendingShotsCompleted?.Invoke();
                }

                return;
            }
        }

        private static void FinishPendingShot(PendingShot pendingShot)
        {
            if (pendingShot.Target != null && pendingShot.EnemySpawner != null && pendingShot.Owner != null)
            {
                pendingShot.EnemySpawner.ReleaseTarget(pendingShot.Target, pendingShot.Owner);
            }

            if (pendingShot.Bullet != null)
            {
                pendingShot.Bullet.Recycle();
            }
        }

        private void CompletePendingShots()
        {
            for (int i = _pendingShots.Count - 1; i >= 0; i--)
            {
                PendingShot pendingShot = _pendingShots[i];
                _pendingShots.RemoveAt(i);

                BulletProjectile projectile = pendingShot.Projectile;

                if (projectile != null)
                {
                    projectile.Completed -= OnPendingShotCompleted;
                }

                FinishPendingShot(pendingShot);
            }
        }

        private void ReleaseReservedTarget()
        {
            if (_reservedTarget != null && _enemySpawner != null)
            {
                _enemySpawner.ReleaseTarget(_reservedTarget, _tank);
            }

            _reservedTarget = null;
        }

        private void ReleaseActiveBullet()
        {
            Bullet bullet = _activeBullet;
            _activeBullet = null;

            if (bullet == null)
            {
                return;
            }

            bullet.Recycle();
        }

        private void FinishAttack()
        {
            if (_isAttacking == false || _activeBullet != null)
            {
                return;
            }

            ReleaseReservedTarget();

            _enemySpawner = null;
            _isAttacking = false;
            AttackFinished?.Invoke();
        }
    }
}