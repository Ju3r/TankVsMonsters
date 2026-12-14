using TankVsMonsters.Routes;
using TankVsMonsters.Splines;
using UnityEngine;
using SplineContainer = UnityEngine.Splines.SplineContainer;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    public class TankEntryRoute : SplinePath
    {
        private const float DistanceEpsilon = 0.0001f;

        [SerializeField] private SplineContainer _entrySpline;
        [SerializeField] private int _distanceSamples = 128;
        [SerializeField] private float _stopDistanceBeforeTrack = 1f;

        private readonly RouteOccupancy _occupancy = new();

        private float _trackEntryProgress;

        [field: SerializeField] public TankTrack Track { get; private set; }

        public float TrackEntryProgress
        {
            get
            {
                EnsureDistanceCache();

                return _trackEntryProgress;
            }
        }

        public float WaitingDistance => Mathf.Max(0f, Length - _stopDistanceBeforeTrack);

        public override bool IsReady => base.IsReady && Track != null && Track.IsReady;

        protected override SplineContainer GetSpline()
        {
            return _entrySpline;
        }

        protected override int GetDistanceSamples()
        {
            return _distanceSamples;
        }

        protected override void OnDistanceCacheRebuilt()
        {
            UpdateTrackEntryProgress();
        }

        private void OnDisable()
        {
            _occupancy.Clear();
        }

        public bool TryEnter(TankMovement tankMovement, Vector3 worldPosition, out float startDistance)
        {
            startDistance = 0f;

            if (tankMovement == null || IsReady == false)
            {
                return false;
            }

            float nearestDistance = FindNearestDistance(worldPosition);

            return _occupancy.TryEnter(tankMovement, nearestDistance, Track.MinimumDistanceBetweenTanks, out startDistance);
        }

        public float Move(TankMovement tankMovement, float requestedDistance, float maximumDistance, out float currentDistance)
        {
            currentDistance = 0f;

            if (tankMovement == null || IsReady == false)
            {
                return 0f;
            }

            float maxDistance = Mathf.Clamp(maximumDistance, 0f, Length);

            return _occupancy.MoveLinear(tankMovement, requestedDistance, Track.MinimumDistanceBetweenTanks, maxDistance, out currentDistance);
        }

        public bool IsAtWaitingPoint(float distance)
        {
            return distance >= WaitingDistance - DistanceEpsilon;
        }

        public bool IsAtEnd(float distance)
        {
            return Length <= DistanceEpsilon || distance >= Length - DistanceEpsilon;
        }

        public void Leave(TankMovement tankMovement)
        {
            _occupancy.Leave(tankMovement);
        }

        private void UpdateTrackEntryProgress()
        {
            if (DistanceCache == null || DistanceCache.IsValid == false || Track == null || Track.IsReady == false)
            {
                _trackEntryProgress = 0f;

                return;
            }

            Vector3 connectionPosition = DistanceCache.EvaluatePosition(1f, false);

            _trackEntryProgress = Track.FindNearestProgress(connectionPosition);
        }
    }
}