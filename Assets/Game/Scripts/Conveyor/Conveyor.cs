using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class Conveyor : MonoBehaviour
{
    [SerializeField] private SplineContainer _spline;
    [SerializeField] private float _distanceBetweenBullets = 1f;
    [SerializeField] private int _distanceSamples = 64;

    private readonly List<Bullet> _bullets = new();

    private SplineDistanceCache _distanceCache;

    public void Add(Bullet bullet)
    {
        if (bullet == null || _bullets.Contains(bullet))
            return;

        if (_spline == null)
            return;

        _bullets.Add(bullet);

        bullet.SetSpline(_spline);
        bullet.SetConveyor(this);
        bullet.SetProgress(GetProgressAtDistance(_distanceBetweenBullets * (_bullets.Count - 1)));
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
            return false;

        _bullets.RemoveAt(0);
        bullet.StopMovement();
        bullet.ClearConveyor();

        UpdateBulletPositions(animate: true);

        return true;
    }

    public bool ReturnToFront(Bullet bullet)
    {
        if (bullet == null || _spline == null || _bullets.Contains(bullet))
            return false;

        _bullets.Insert(0, bullet);

        bullet.SetSpline(_spline);
        bullet.SetConveyor(this);
        bullet.SetProgress(0f);

        UpdateBulletPositions(animate: true);

        return true;
    }

    public void Remove(Bullet bullet)
    {
        if (_bullets.Remove(bullet) == false)
            return;

        bullet.ClearConveyor();
        UpdateBulletPositions(animate: true);
    }

    private void UpdateBulletPositions(bool animate)
    {
        if (_spline == null)
            return;

        for (int i = 0; i < _bullets.Count; i++)
        {
            Bullet current = _bullets[i];

            if (current == null)
                continue;

            float targetProgress = GetProgressAtDistance(_distanceBetweenBullets * i);

            if (animate)
                current.MoveToProgress(targetProgress);
            else
                current.SetProgress(targetProgress);
        }
    }

    private void RemoveMissingBullets()
    {
        bool removedAny = false;

        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            if (_bullets[i] != null)
                continue;

            _bullets.RemoveAt(i);
            removedAny = true;
        }

        if (removedAny)
            UpdateBulletPositions(animate: true);
    }

    private float GetProgressAtDistance(float distance)
    {
        EnsureDistanceCache();

        if (_distanceCache == null || _distanceCache.IsValid == false || distance <= 0f)
            return 0f;

        float totalLength = _distanceCache.Length;

        if (distance >= totalLength)
            return 1f;

        return _distanceCache.DistanceToProgress(distance, loop: false);
    }

    private void EnsureDistanceCache()
    {
        if (_distanceCache != null)
            return;

        if (_spline == null)
        {
            _distanceCache = null;
            return;
        }

        _distanceCache = new SplineDistanceCache(_spline, _distanceSamples);
    }
}
