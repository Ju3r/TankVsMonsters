using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Splines
{
    public sealed class SplineDistanceCache
    {
        private const float MinLength = 0.0001f;
        private const int NearestPointRefinementSteps = 10;

        private readonly SplineContainer _spline;
        private readonly int _sampleCount;

        private float[] _distances;
        private Vector3[] _positions;

        public SplineDistanceCache(SplineContainer spline, int sampleCount)
        {
            _spline = spline;
            _sampleCount = Mathf.Max(8, sampleCount);

            Rebuild();
        }

        public float Length { get; private set; }

        public bool IsValid => _spline != null && _distances != null && _positions != null && Length > MinLength;

        public void Rebuild()
        {
            Length = 0f;

            if (_spline == null)
            {
                _distances = null;
                _positions = null;

                return;
            }

            _distances = new float[_sampleCount + 1];
            _positions = new Vector3[_sampleCount + 1];

            Vector3 previousPosition = _spline.EvaluatePosition(0f);

            _positions[0] = previousPosition;
            _distances[0] = 0f;

            for (int i = 1; i <= _sampleCount; i++)
            {
                float progress = i / (float)_sampleCount;
                Vector3 currentPosition = _spline.EvaluatePosition(progress);

                Length += Vector3.Distance(previousPosition, currentPosition);

                _positions[i] = currentPosition;
                _distances[i] = Length;
                previousPosition = currentPosition;
            }
        }

        public Vector3 EvaluatePosition(float progress, bool loop)
        {
            if (_spline == null)
            {
                return Vector3.zero;
            }

            return _spline.EvaluatePosition(NormalizeProgress(progress, loop));
        }

        public Vector3 EvaluateForward(float progress, bool loop)
        {
            if (_spline == null)
            {
                return Vector3.forward;
            }

            float normalizedProgress = NormalizeProgress(progress, loop);
            Vector3 tangent = _spline.EvaluateTangent(normalizedProgress);

            if (tangent.sqrMagnitude > MinLength)
            {
                return tangent.normalized;
            }

            float progressOffset = 1f / _sampleCount;
            Vector3 previousPosition = EvaluatePosition(normalizedProgress - progressOffset, loop);
            Vector3 nextPosition = EvaluatePosition(normalizedProgress + progressOffset, loop);

            Vector3 fallbackForward = nextPosition - previousPosition;

            return fallbackForward.sqrMagnitude > MinLength ? fallbackForward.normalized : Vector3.forward;
        }

        public float ProgressToDistance(float progress, bool loop)
        {
            if (IsValid == false)
            {
                return 0f;
            }

            float normalizedProgress = NormalizeProgress(progress, loop);

            if (loop == false && normalizedProgress >= 1f)
            {
                return Length;
            }

            float samplePosition = normalizedProgress * _sampleCount;
            int lowerIndex = Mathf.Clamp(Mathf.FloorToInt(samplePosition), 0, _sampleCount - 1);
            int upperIndex = lowerIndex + 1;
            float segmentProgress = samplePosition - lowerIndex;

            return Mathf.Lerp(_distances[lowerIndex], _distances[upperIndex], segmentProgress);
        }

        public float DistanceToProgress(float distance, bool loop)
        {
            if (IsValid == false)
            {
                return 0f;
            }

            float normalizedDistance = loop ? Mathf.Repeat(distance, Length) : Mathf.Clamp(distance, 0f, Length);

            if (loop == false && normalizedDistance >= Length)
            {
                return 1f;
            }

            int lowerSearchIndex = 1;
            int upperSearchIndex = _sampleCount;

            while (lowerSearchIndex < upperSearchIndex)
            {
                int middleIndex = (lowerSearchIndex + upperSearchIndex) / 2;

                if (_distances[middleIndex] < normalizedDistance)
                {
                    lowerSearchIndex = middleIndex + 1;
                }
                else
                {
                    upperSearchIndex = middleIndex;
                }
            }

            int upperIndex = lowerSearchIndex;
            int lowerIndex = Mathf.Max(0, upperIndex - 1);

            float lowerDistance = _distances[lowerIndex];
            float segmentLength = _distances[upperIndex] - lowerDistance;
            float segmentProgress = segmentLength <= MinLength ? 0f : (normalizedDistance - lowerDistance) / segmentLength;

            float lowerProgress = lowerIndex / (float)_sampleCount;
            float upperProgress = upperIndex / (float)_sampleCount;

            return Mathf.Lerp(lowerProgress, upperProgress, Mathf.Clamp01(segmentProgress));
        }

        public float FindNearestProgress(Vector3 worldPosition, bool loop)
        {
            if (IsValid == false)
            {
                return 0f;
            }

            int inspectedPointCount = loop ? _sampleCount : _sampleCount + 1;

            int nearestIndex = 0;
            float nearestSqrDistance = float.PositiveInfinity;

            for (int i = 0; i < inspectedPointCount; i++)
            {
                float sqrDistance = (_positions[i] - worldPosition).sqrMagnitude;

                if (sqrDistance >= nearestSqrDistance)
                {
                    continue;
                }

                nearestSqrDistance = sqrDistance;
                nearestIndex = i;
            }

            float sampleStep = 1f / _sampleCount;
            float left = nearestIndex / (float)_sampleCount - sampleStep;
            float right = nearestIndex / (float)_sampleCount + sampleStep;

            if (loop == false)
            {
                left = Mathf.Clamp01(left);
                right = Mathf.Clamp01(right);
            }

            for (int i = 0; i < NearestPointRefinementSteps; i++)
            {
                float firstProgress = Mathf.Lerp(left, right, 1f / 3f);
                float secondProgress = Mathf.Lerp(left, right, 2f / 3f);

                float firstSqrDistance = (EvaluatePosition(firstProgress, loop) - worldPosition).sqrMagnitude;
                float secondSqrDistance = (EvaluatePosition(secondProgress, loop) - worldPosition).sqrMagnitude;

                if (firstSqrDistance <= secondSqrDistance)
                {
                    right = secondProgress;
                }
                else
                {
                    left = firstProgress;
                }
            }

            return NormalizeProgress((left + right) * 0.5f, loop);
        }

        public float FindNearestDistance(Vector3 worldPosition, bool loop)
        {
            return ProgressToDistance(FindNearestProgress(worldPosition, loop), loop);
        }

        private static float NormalizeProgress(float progress, bool loop)
        {
            return loop ? Mathf.Repeat(progress, 1f) : Mathf.Clamp01(progress);
        }
    }
}