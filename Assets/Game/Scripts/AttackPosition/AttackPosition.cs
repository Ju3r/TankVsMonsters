using TankVsMonsters.Splines;
using TankVsMonsters.Tanks;
using UnityEngine;
using SplineContainer = UnityEngine.Splines.SplineContainer;

namespace TankVsMonsters.AttackPositions
{
    [DisallowMultipleComponent]
    public class AttackPosition : SplinePath
    {
        private const float DistanceEpsilon = 0.0001f;

        [SerializeField] private Transform _tankPoint;
        [SerializeField] private SplineContainer _leaveSpline;
        [SerializeField] private int _distanceSamples = 128;

        private Tank _reservedBy;

        public bool IsFree => _reservedBy == null;

        public override bool IsReady
        {
            get
            {
                return isActiveAndEnabled &&
                       base.IsReady &&
                       GetSpline().Spline.Closed == false;
            }
        }

        protected override SplineContainer GetSpline()
        {
            return _leaveSpline;
        }

        protected override int GetDistanceSamples()
        {
            return _distanceSamples;
        }

        private void OnDisable()
        {
            _reservedBy = null;
        }

        public bool TryReserve(Tank tank)
        {
            if (tank == null || IsReady == false)
            {
                return false;
            }

            if (_reservedBy == tank)
            {
                return true;
            }

            if (IsFree == false)
            {
                return false;
            }

            _reservedBy = tank;

            return true;
        }

        public bool IsReservedBy(Tank tank)
        {
            return tank != null && _reservedBy == tank;
        }

        public void Release(Tank tank)
        {
            if (tank != null && _reservedBy == tank)
            {
                _reservedBy = null;
            }
        }

        public bool IsAtLeaveRouteEnd(float distance)
        {
            return Length <= DistanceEpsilon || distance >= Length - DistanceEpsilon;
        }
    }
}