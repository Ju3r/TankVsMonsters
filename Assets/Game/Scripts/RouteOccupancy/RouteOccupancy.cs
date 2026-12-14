using System.Collections.Generic;
using TankVsMonsters.Tanks;
using UnityEngine;

namespace TankVsMonsters.Routes
{
    public class RouteOccupancy
    {
        private const float DistanceEpsilon = 0.0001f;

        private readonly Dictionary<TankMovement, float> _distances = new();
        private readonly List<TankMovement> _cleanupBuffer = new();

        public bool TryEnter(TankMovement movement, float distance, float minimumDistance, out float acceptedDistance)
        {
            acceptedDistance = 0f;

            if (movement == null)
            {
                return false;
            }

            CleanupMissing();

            if (_distances.TryGetValue(movement, out float existingDistance))
            {
                acceptedDistance = existingDistance;

                return true;
            }

            if (HasSpaceAt(distance, minimumDistance) == false)
            {
                return false;
            }

            _distances.Add(movement, distance);
            acceptedDistance = distance;

            return true;
        }

        public bool TryEnterLoop(TankMovement movement, float distance, float minimumDistance, float trackLength, out float acceptedDistance)
        {
            acceptedDistance = 0f;

            if (movement == null)
            {
                return false;
            }

            CleanupMissing();

            if (_distances.TryGetValue(movement, out float existingDistance))
            {
                acceptedDistance = existingDistance;

                return true;
            }

            if (HasSpaceAtLoop(distance, minimumDistance, trackLength) == false)
            {
                return false;
            }

            _distances.Add(movement, distance);
            acceptedDistance = distance;

            return true;
        }

        public float MoveLinear(TankMovement movement, float requestedDistance, float minimumDistance, float maxDistance, out float currentDistance)
        {
            currentDistance = 0f;

            if (movement == null || _distances.TryGetValue(movement, out float previousDistance) == false)
            {
                return 0f;
            }

            CleanupMissing();

            float allowedDistance = Mathf.Min(Mathf.Max(0f, requestedDistance), Mathf.Max(0f, maxDistance - previousDistance));

            foreach (KeyValuePair<TankMovement, float> entry in _distances)
            {
                if (entry.Key == movement)
                {
                    continue;
                }

                float gap = entry.Value - previousDistance;

                if (Mathf.Abs(gap) <= DistanceEpsilon)
                {
                    allowedDistance = 0f;

                    break;
                }

                if (gap < 0f)
                {
                    continue;
                }

                allowedDistance = Mathf.Min(allowedDistance, Mathf.Max(0f, gap - minimumDistance));
            }

            currentDistance = previousDistance + allowedDistance;
            _distances[movement] = currentDistance;

            return allowedDistance;
        }

        public float MoveLoop(TankMovement movement, float requestedDistance, float minimumDistance, float trackLength, bool forward, out float currentDistance)
        {
            currentDistance = 0f;

            if (movement == null || _distances.TryGetValue(movement, out float previousDistance) == false)
            {
                return 0f;
            }

            CleanupMissing();

            float allowedDistance = Mathf.Max(0f, requestedDistance);

            foreach (KeyValuePair<TankMovement, float> entry in _distances)
            {
                if (entry.Key == movement)
                {
                    continue;
                }

                float gap = GetForwardGap(previousDistance, entry.Value, trackLength, forward);

                allowedDistance = Mathf.Min(allowedDistance, Mathf.Max(0f, gap - minimumDistance));
            }

            float nextDistance = Mathf.Repeat(previousDistance + (forward ? allowedDistance : -allowedDistance), trackLength);

            _distances[movement] = nextDistance;
            currentDistance = nextDistance;

            return allowedDistance;
        }

        public void Leave(TankMovement movement)
        {
            if (movement != null)
            {
                _distances.Remove(movement);
            }
        }

        public void Clear()
        {
            _distances.Clear();
        }

        public bool HasSpaceAt(float candidateDistance, float minimumDistance)
        {
            foreach (float distance in _distances.Values)
            {
                if (Mathf.Abs(distance - candidateDistance) + DistanceEpsilon < minimumDistance)
                {
                    return false;
                }
            }

            return true;
        }

        public bool HasSpaceAtLoop(float candidateDistance, float minimumDistance, float trackLength)
        {
            foreach (float distance in _distances.Values)
            {
                float directDistance = Mathf.Abs(distance - candidateDistance);
                float circularDistance = Mathf.Min(directDistance, trackLength - directDistance);

                if (circularDistance + DistanceEpsilon < minimumDistance)
                {
                    return false;
                }
            }

            return true;
        }

        private float GetForwardGap(float currentDistance, float otherDistance, float trackLength, bool forward)
        {
            float rawGap = forward ? otherDistance - currentDistance : currentDistance - otherDistance;

            if (Mathf.Abs(rawGap) <= DistanceEpsilon)
            {
                return 0f;
            }

            if (rawGap < 0f)
            {
                rawGap += trackLength;
            }

            return rawGap;
        }

        private void CleanupMissing()
        {
            _cleanupBuffer.Clear();

            foreach (TankMovement key in _distances.Keys)
            {
                if (key == null || key.isActiveAndEnabled == false)
                {
                    _cleanupBuffer.Add(key);
                }
            }

            foreach (TankMovement key in _cleanupBuffer)
            {
                _distances.Remove(key);
            }
        }
    }
}