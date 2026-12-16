using System;
using System.Collections.Generic;
using TankVsMonsters.Routes;
using TankVsMonsters.Splines;
using UnityEngine;
using SplineContainer = UnityEngine.Splines.SplineContainer;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    public class TankTrack : SplinePath
    {
        public const int Capacity = 3;

        [SerializeField] private SplineContainer _spline;
        [SerializeField] private int _distanceSamples = 256;
        [SerializeField] private bool _moveForwardAlongSpline = true;
        [SerializeField] private float _minimumDistanceBetweenTanks = 2f;

        private readonly RouteOccupancy _occupancy = new();

        private readonly HashSet<TankMovement> _reservations = new();

        public event Action<int> CountChanged;

        public int Count => _reservations.Count;

        public float MinimumDistanceBetweenTanks => _minimumDistanceBetweenTanks;

        public override bool IsReady => base.IsReady && GetSpline().Spline.Closed;

        private float DirectionSign => _moveForwardAlongSpline ? 1f : -1f;

        protected override SplineContainer GetSpline()
        {
            return _spline;
        }

        protected override int GetDistanceSamples()
        {
            return _distanceSamples;
        }

        protected override bool GetLoop()
        {
            return true;
        }

        public override Vector3 EvaluateForward(float distance)
        {
            return base.EvaluateForward(distance) * DirectionSign;
        }

        public Vector3 EvaluatePositionAtProgress(float progress)
        {
            EnsureDistanceCache();

            return DistanceCache == null ? transform.position : DistanceCache.EvaluatePosition(progress, Loop);
        }

        public Vector3 EvaluateForwardAtProgress(float progress)
        {
            EnsureDistanceCache();

            if (DistanceCache == null)
            {
                return transform.forward;
            }

            return DistanceCache.EvaluateForward(progress, Loop) * DirectionSign;
        }

        public bool TryReserve(TankMovement tankMovement)
        {
            if (tankMovement == null || Count >= Capacity || _reservations.Add(tankMovement) == false)
            {
                return false;
            }

            CountChanged?.Invoke(Count);

            return true;
        }

        public bool TryEnter(TankMovement tankMovement, float progress, out float acceptedProgress)
        {
            acceptedProgress = 0f;

            if (tankMovement == null || IsReady == false)
            {
                return false;
            }

            bool reserved = _reservations.Contains(tankMovement);

            if (reserved == false && Count >= Capacity)
            {
                return false;
            }

            float normalizedProgress = Mathf.Repeat(progress, 1f);
            float entryDistance = ProgressToDistance(normalizedProgress);

            if (_occupancy.TryEnterLoop(tankMovement, entryDistance, MinimumDistanceBetweenTanks, Length, out float acceptedDistance) == false)
            {
                return false;
            }

            if (reserved == false)
            {
                TryReserve(tankMovement);
            }

            acceptedProgress = DistanceToProgress(acceptedDistance);

            return true;
        }

        public float Move(TankMovement tankMovement, float requestedDistance, out float progress)
        {
            progress = 0f;

            if (tankMovement == null || IsReady == false)
            {
                return 0f;
            }

            float movedDistance = _occupancy.MoveLoop(
                tankMovement,
                requestedDistance,
                MinimumDistanceBetweenTanks,
                Length,
                _moveForwardAlongSpline,
                out float currentDistance);

            progress = DistanceToProgress(currentDistance);

            return movedDistance;
        }

        public void Leave(TankMovement tankMovement)
        {
            _occupancy.Leave(tankMovement);

            if (_reservations.Remove(tankMovement))
            {
                CountChanged?.Invoke(Count);
            }
        }

        private void OnDisable()
        {
            _occupancy.Clear();
            _reservations.Clear();
            CountChanged?.Invoke(Count);
        }
    }
}