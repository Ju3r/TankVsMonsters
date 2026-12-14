using TankVsMonsters.Routes;
using TankVsMonsters.Splines;
using UnityEngine;
using SplineContainer = UnityEngine.Splines.SplineContainer;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    public class TankTrack : SplinePath
    {
        [SerializeField] private SplineContainer _spline;
        [SerializeField] private int _distanceSamples = 256;
        [SerializeField] private bool _moveForwardAlongSpline = true;
        [SerializeField] private float _minimumDistanceBetweenTanks = 2f;

        private readonly RouteOccupancy _occupancy = new();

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

        public bool TryEnter(TankMovement tankMovement, float progress, out float acceptedProgress)
        {
            acceptedProgress = 0f;

            if (tankMovement == null || IsReady == false)
            {
                return false;
            }

            float normalizedProgress = Mathf.Repeat(progress, 1f);
            float entryDistance = ProgressToDistance(normalizedProgress);

            if (_occupancy.TryEnterLoop(tankMovement, entryDistance, MinimumDistanceBetweenTanks, Length, out float acceptedDistance) == false)
            {
                return false;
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
        }

        private void OnDisable()
        {
            _occupancy.Clear();
        }
    }
}