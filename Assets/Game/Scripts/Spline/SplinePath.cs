using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Splines
{
    public abstract class SplinePath : MonoBehaviour
    {
        private SplineDistanceCache _distanceCache;
        private bool _loop;

        protected SplineDistanceCache DistanceCache => _distanceCache;

        protected bool Loop => _loop;

        public float Length
        {
            get
            {
                EnsureDistanceCache();

                return _distanceCache?.Length ?? 0f;
            }
        }

        public virtual bool IsReady
        {
            get
            {
                EnsureDistanceCache();

                return GetSpline() != null && _distanceCache != null && _distanceCache.IsValid;
            }
        }

        protected virtual void Awake()
        {
            RebuildDistanceCache();
        }

        public void RebuildDistanceCache()
        {
            SplineContainer spline = GetSpline();

            _loop = GetLoop();
            _distanceCache = spline == null ? null : new SplineDistanceCache(spline, GetDistanceSamples());

            OnDistanceCacheRebuilt();
        }

        public Vector3 EvaluatePosition(float distance)
        {
            EnsureDistanceCache();

            if (_distanceCache == null)
            {
                return transform.position;
            }

            float progress = _distanceCache.DistanceToProgress(distance, _loop);

            return _distanceCache.EvaluatePosition(progress, _loop);
        }

        public virtual Vector3 EvaluateForward(float distance)
        {
            EnsureDistanceCache();

            if (_distanceCache == null)
            {
                return transform.forward;
            }

            float progress = _distanceCache.DistanceToProgress(distance, _loop);

            return _distanceCache.EvaluateForward(progress, _loop);
        }

        public float FindNearestDistance(Vector3 worldPosition)
        {
            EnsureDistanceCache();

            return _distanceCache == null ? 0f : _distanceCache.FindNearestDistance(worldPosition, _loop);
        }

        public float FindNearestProgress(Vector3 worldPosition)
        {
            EnsureDistanceCache();

            return _distanceCache == null ? 0f : _distanceCache.FindNearestProgress(worldPosition, _loop);
        }

        public float DistanceToProgress(float distance)
        {
            EnsureDistanceCache();

            return _distanceCache == null ? 0f : _distanceCache.DistanceToProgress(distance, _loop);
        }

        public float ProgressToDistance(float progress)
        {
            EnsureDistanceCache();

            return _distanceCache == null ? 0f : _distanceCache.ProgressToDistance(progress, _loop);
        }

        protected abstract SplineContainer GetSpline();

        protected abstract int GetDistanceSamples();

        protected virtual bool GetLoop()
        {
            return false;
        }

        protected virtual void OnDistanceCacheRebuilt()
        {
        }

        protected void EnsureDistanceCache()
        {
            if (_distanceCache == null)
            {
                RebuildDistanceCache();
            }
        }
    }
}