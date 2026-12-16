using System.Collections.Generic;
using TankVsMonsters.Bullets;
using TankVsMonsters.Enums;
using TankVsMonsters.Splines;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Conveyors
{
    public class Conveyor : MonoBehaviour
    {
        [SerializeField] private SplineContainer _spline;
        [SerializeField] private float _distanceBetweenBullets = 1f;
        [SerializeField, Min(0.1f)] private float _advanceSpeed = 5f;
        [SerializeField] private int _distanceSamples = 64;

        private readonly List<Bullet> _bullets = new();

        private SplineDistanceCache _distanceCache;
        private float _remainingDistance;

        public bool IsEmpty => _bullets.Count == 0;

        private void Update()
        {
            if (_remainingDistance <= 0f || Time.timeScale <= 0f)
            {
                return;
            }

            _remainingDistance = Mathf.Max(0f, _remainingDistance - _advanceSpeed * Time.deltaTime);

            UpdateBulletPositions();
        }

        public void Add(Bullet bullet)
        {
            if (bullet == null || _bullets.Contains(bullet))
            {
                return;
            }

            if (_spline == null)
            {
                return;
            }

            _bullets.Add(bullet);

            bullet.SetSpline(_spline);
            bullet.SetConveyor(this);
            EnsureDistanceCache();
            UpdateBulletPosition(bullet, _bullets.Count - 1);
        }

        public bool TryPeekNextBullet(out Bullet bullet)
        {
            RemoveMissingBullets();

            if (_bullets.Count == 0)
            {
                bullet = null;

                return false;
            }

            bullet = _bullets[0];

            return bullet != null;
        }

        public bool TryPeekNextColor(out GameColor color)
        {
            if (TryPeekNextBullet(out Bullet nextBullet))
            {
                color = nextBullet.Color;

                return true;
            }

            color = default;

            return false;
        }

        public bool TryTakeNextBullet(GameColor requiredColor, out Bullet bullet)
        {
            if (TryPeekNextBullet(out Bullet nextBullet) == false || nextBullet.Color != requiredColor)
            {
                bullet = null;

                return false;
            }

            return TryTakeNextBullet(out bullet);
        }

        public bool TryTakeNextBullet(out Bullet bullet)
        {
            if (TryPeekNextBullet(out bullet) == false)
            {
                return false;
            }

            _bullets.RemoveAt(0);
            _remainingDistance = _bullets.Count > 0 ? _remainingDistance + _distanceBetweenBullets : 0f;

            bullet.gameObject.SetActive(true);
            bullet.StopMovement();
            bullet.ClearConveyor();

            return true;
        }

        public bool ReturnToFront(Bullet bullet)
        {
            if (bullet == null || _spline == null || _bullets.Contains(bullet))
            {
                return false;
            }

            _bullets.Insert(0, bullet);

            bullet.SetSpline(_spline);
            bullet.SetConveyor(this);
            _remainingDistance = Mathf.Max(0f, _remainingDistance - _distanceBetweenBullets);

            UpdateBulletPositions();

            return true;
        }

        public void Remove(Bullet bullet)
        {
            if (_bullets.Remove(bullet) == false)
            {
                return;
            }

            bullet.ClearConveyor();
            UpdateBulletPositions();
        }

        private void UpdateBulletPositions()
        {
            EnsureDistanceCache();

            for (int i = 0; i < _bullets.Count; i++)
            {
                if (_bullets[i] != null)
                {
                    UpdateBulletPosition(_bullets[i], i);
                }
            }
        }

        private void UpdateBulletPosition(Bullet bullet, int index)
        {
            if (_distanceCache == null || _distanceCache.IsValid == false)
            {
                return;
            }

            float distance = _distanceBetweenBullets * index + _remainingDistance;
            bool isVisible = distance <= _distanceCache.Length;

            if (bullet.gameObject.activeSelf != isVisible)
            {
                bullet.gameObject.SetActive(isVisible);
            }

            if (isVisible)
            {
                bullet.SetProgress(_distanceCache.DistanceToProgress(distance, false));
            }
        }

        private void RemoveMissingBullets()
        {
            bool removedAny = false;

            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                if (_bullets[i] != null)
                {
                    continue;
                }

                _bullets.RemoveAt(i);
                removedAny = true;
            }

            if (removedAny)
            {
                UpdateBulletPositions();
            }
        }

        private void EnsureDistanceCache()
        {
            if (_distanceCache != null)
            {
                return;
            }

            if (_spline == null)
            {
                _distanceCache = null;

                return;
            }

            _distanceCache = new SplineDistanceCache(_spline, _distanceSamples);
        }
    }
}