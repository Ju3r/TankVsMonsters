using System;
using TankVsMonsters.AttackPositions;
using TankVsMonsters.Core;
using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    public class TankMovement : MonoBehaviour
    {
        private const float DistanceEpsilon = 0.0001f;
        private const float RotationCompletionAngle = 0.5f;

        [SerializeField] private float _speed = 3f;
        [SerializeField, Min(0.1f)] private float _queueSpeed = 11f;
        [SerializeField] private float _rotationSpeed = 360f;
        [SerializeField] private float _positionBlendDistance = 1f;
        [SerializeField] private float _directArrivalDistance = 0.05f;
        [SerializeField] private Vector3 _rotationOffset;

        private TankEntryRoute _entryRoute;
        private TankTrack _track;
        private AttackPosition _attackPosition;

        private MovementMode _movementMode;

        private Vector3 _queueStartPosition;
        private Vector3 _queuePosition;
        private Quaternion _queueStartRotation;
        private Quaternion _queueRotation;
        private float _queueDistance;
        private float _queueProgress;

        private float _entryDistance;
        private float _entryStartDistance;
        private float _entryClearanceDistance;
        private bool _entryClearanceReported;
        private PoseBlend _entryBlend;

        private float _remainingLapDistance;
        private PoseBlend _mainTrackBlend;

        private float _leaveDistance;
        private float _leaveStartDistance;
        private PoseBlend _leaveBlend;

        public event Action EntryClearanceReached;
        public event Action MainTrackEntered;
        public event Action LapCompleted;
        public event Action AttackPositionReached;
        public event Action LeaveRouteCompleted;

        public bool IsMoving => _movementMode != MovementMode.None;

        public bool IsOnMainTrack => _movementMode == MovementMode.MainTrack;

        private void Update()
        {
            if (Time.timeScale <= 0f)
            {
                return;
            }

            switch (_movementMode)
            {
                case MovementMode.Queue:
                    UpdateQueueMovement();
                    break;

                case MovementMode.EntryRoute:
                    UpdateEntryRoute();
                    break;

                case MovementMode.MainTrack:
                    UpdateMainTrack();
                    break;

                case MovementMode.DirectToAttackPosition:
                    UpdateDirectMovement();
                    break;

                case MovementMode.LeaveRoute:
                    UpdateLeaveRoute();
                    break;
            }
        }

        private void OnDisable()
        {
            StopMovement();
        }

        public void MoveToQueuePosition(Vector3 position, Quaternion rotation, float clearanceDistance)
        {
            _queueStartPosition = transform.position;
            _queuePosition = position;
            _queueStartRotation = transform.rotation;
            _queueRotation = rotation;
            _queueDistance = Vector3.Distance(_queueStartPosition, position) + clearanceDistance;
            _queueProgress = 0f;
            _movementMode = MovementMode.Queue;
        }

        public bool TryStartEntering(TankEntryRoute entryRoute, float queueClearanceDistance)
        {
            if ((_movementMode != MovementMode.None && _movementMode != MovementMode.Queue) ||
                entryRoute == null ||
                entryRoute.TryEnter(this, transform.position, out float startDistance) == false)
            {
                return false;
            }

            if (entryRoute.Track.TryReserve(this) == false)
            {
                entryRoute.Leave(this);

                return false;
            }

            _entryRoute = entryRoute;
            _track = null;
            _attackPosition = null;
            _entryDistance = startDistance;
            _entryStartDistance = startDistance;

            Vector3 splinePosition = _entryRoute.EvaluatePosition(_entryDistance);

            float remainingEntryDistance = Mathf.Max(0f, _entryRoute.Length - _entryStartDistance);

            _entryBlend = new PoseBlend(transform.position - splinePosition, _positionBlendDistance);
            _entryClearanceDistance = Mathf.Min(Mathf.Max(0f, queueClearanceDistance), remainingEntryDistance);
            _entryClearanceReported = false;

            _mainTrackBlend = PoseBlend.None;
            _movementMode = MovementMode.EntryRoute;

            return true;
        }

        public bool TryStartDirectMovement(AttackPosition attackPosition)
        {
            if (_movementMode != MovementMode.MainTrack || _track == null || attackPosition == null)
            {
                return false;
            }

            _track.Leave(this);
            _track = null;
            _attackPosition = attackPosition;
            _mainTrackBlend = PoseBlend.None;
            _movementMode = MovementMode.DirectToAttackPosition;

            return true;
        }

        public bool TryStartLeaveRoute(AttackPosition attackPosition)
        {
            if (_movementMode != MovementMode.None || attackPosition == null || attackPosition.IsReady == false)
            {
                return false;
            }

            _attackPosition = attackPosition;
            _leaveDistance = attackPosition.FindNearestDistance(transform.position);
            _leaveStartDistance = _leaveDistance;

            Vector3 splinePosition = attackPosition.EvaluatePosition(_leaveDistance);
            float remainingLeaveDistance = Mathf.Max(0f, attackPosition.Length - _leaveStartDistance);

            _leaveBlend = new PoseBlend(transform.position - splinePosition, Mathf.Min(_positionBlendDistance, remainingLeaveDistance));
            _movementMode = MovementMode.LeaveRoute;

            return true;
        }

        public void StopMovement()
        {
            if (_entryRoute != null)
            {
                _entryRoute.Leave(this);

                if (_track == null && _entryRoute.Track != null)
                {
                    _entryRoute.Track.Leave(this);
                }
            }

            if (_track != null)
            {
                _track.Leave(this);
            }

            _entryRoute = null;
            _track = null;
            _attackPosition = null;
            _movementMode = MovementMode.None;

            _entryDistance = 0f;
            _entryStartDistance = 0f;
            _entryClearanceDistance = 0f;
            _entryClearanceReported = false;
            _entryBlend = PoseBlend.None;

            _remainingLapDistance = 0f;
            _mainTrackBlend = PoseBlend.None;

            _leaveDistance = 0f;
            _leaveStartDistance = 0f;
            _leaveBlend = PoseBlend.None;
        }

        private void UpdateQueueMovement()
        {
            float step = _queueSpeed * Time.deltaTime / Mathf.Max(_queueDistance, DistanceEpsilon);

            _queueProgress = Mathf.Clamp01(_queueProgress + step);

            float progress = Mathf.SmoothStep(0f, 1f, _queueProgress);
            Vector3 position = Vector3.Lerp(_queueStartPosition, _queuePosition, progress);
            Quaternion rotation = Quaternion.Slerp(_queueStartRotation, _queueRotation, progress);

            transform.SetPositionAndRotation(position, rotation);

            if (_queueProgress >= 1f)
            {
                _movementMode = MovementMode.None;
            }
        }

        private void UpdateEntryRoute()
        {
            if (_entryRoute == null)
            {
                StopMovement();

                return;
            }

            float requestedDistance = _speed * Time.deltaTime;
            float movementLimit = _track == null ? _entryRoute.WaitingDistance : _entryRoute.Length;

            _entryRoute.Move(this, requestedDistance, movementLimit, out _entryDistance);

            ApplyEntryPose();
            ReportEntryClearanceIfNeeded();

            if (_track == null && _entryRoute.IsAtWaitingPoint(_entryDistance))
            {
                TryReserveMainTrackEntry();
            }

            if (_track != null && _entryRoute.IsAtEnd(_entryDistance))
            {
                SwitchToMainTrack();
            }
        }

        private void UpdateMainTrack()
        {
            if (_track == null)
            {
                StopMovement();

                return;
            }

            float requestedDistance = Mathf.Min(_speed * Time.deltaTime, _remainingLapDistance);
            float movedDistance = _track.Move(this, requestedDistance, out float progress);

            _remainingLapDistance -= movedDistance;
            _mainTrackBlend.AddTravel(movedDistance);

            ApplyMainTrackPose(progress);

            if (_remainingLapDistance <= DistanceEpsilon)
            {
                _remainingLapDistance = _track.Length;
                LapCompleted?.Invoke();
            }
        }

        private void UpdateDirectMovement()
        {
            if (_attackPosition == null)
            {
                StopMovement();

                return;
            }

            Transform targetPoint = _attackPosition.transform;
            Vector3 direction = targetPoint.position - transform.position;

            if (direction.sqrMagnitude > _directArrivalDistance * _directArrivalDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, _speed * Time.deltaTime);

                RotateTowards(direction);

                return;
            }

            transform.position = targetPoint.position;

            Quaternion finalRotation = targetPoint.rotation * Quaternion.Euler(_rotationOffset);

            RotateTowards(finalRotation);

            if (Quaternion.Angle(transform.rotation, finalRotation) > RotationCompletionAngle)
            {
                return;
            }

            transform.SetPositionAndRotation(targetPoint.position, finalRotation);

            _attackPosition = null;
            _movementMode = MovementMode.None;
            AttackPositionReached?.Invoke();
        }

        private void UpdateLeaveRoute()
        {
            if (_attackPosition == null || _attackPosition.IsReady == false)
            {
                StopMovement();

                return;
            }

            _leaveDistance = Mathf.Min(_leaveDistance + _speed * Time.deltaTime, _attackPosition.Length);

            ApplyLeavePose();

            if (_attackPosition.IsAtLeaveRouteEnd(_leaveDistance) == false)
            {
                return;
            }

            _attackPosition = null;
            _movementMode = MovementMode.None;
            LeaveRouteCompleted?.Invoke();
        }

        private void ReportEntryClearanceIfNeeded()
        {
            if (_entryClearanceReported)
            {
                return;
            }

            float travelledDistance = Mathf.Max(0f, _entryDistance - _entryStartDistance);

            if (travelledDistance + DistanceEpsilon < _entryClearanceDistance)
            {
                return;
            }

            _entryClearanceReported = true;
            EntryClearanceReached?.Invoke();
        }

        private void TryReserveMainTrackEntry()
        {
            TankTrack targetTrack = _entryRoute.Track;

            if (targetTrack == null || targetTrack.TryEnter(this, _entryRoute.TrackEntryProgress, out _) == false)
            {
                return;
            }

            _track = targetTrack;
        }

        private void SwitchToMainTrack()
        {
            ReportEntryClearanceIfNeeded();

            if (_track == null || _track.TryEnter(this, _entryRoute.TrackEntryProgress, out float progress) == false)
            {
                return;
            }

            Vector3 trackPosition = _track.EvaluatePositionAtProgress(progress);

            _remainingLapDistance = _track.Length;
            _mainTrackBlend = new PoseBlend(transform.position - trackPosition, _positionBlendDistance);

            _entryRoute.Leave(this);
            _entryRoute = null;
            _movementMode = MovementMode.MainTrack;

            ApplyMainTrackPose(progress);
            MainTrackEntered?.Invoke();
        }

        private void ApplyEntryPose()
        {
            float travelledDistance = Mathf.Max(0f, _entryDistance - _entryStartDistance);

            _entryBlend.SetTravel(travelledDistance);

            Vector3 splinePosition = _entryRoute.EvaluatePosition(_entryDistance);

            transform.position = splinePosition + _entryBlend.Evaluate();

            RotateTowards(_entryRoute.EvaluateForward(_entryDistance));
        }

        private void ApplyMainTrackPose(float progress)
        {
            Vector3 splinePosition = _track.EvaluatePositionAtProgress(progress);

            transform.position = splinePosition + _mainTrackBlend.Evaluate();

            RotateTowards(_track.EvaluateForwardAtProgress(progress));
        }

        private void ApplyLeavePose()
        {
            float travelledDistance = Mathf.Max(0f, _leaveDistance - _leaveStartDistance);

            _leaveBlend.SetTravel(travelledDistance);

            Vector3 splinePosition = _attackPosition.EvaluatePosition(_leaveDistance);

            transform.position = splinePosition + _leaveBlend.Evaluate();

            RotateTowards(_attackPosition.EvaluateForward(_leaveDistance));
        }

        private void RotateTowards(Vector3 forward)
        {
            if (forward.sqrMagnitude <= DistanceEpsilon)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(forward.normalized, Vector3.up) * Quaternion.Euler(_rotationOffset);

            RotateTowards(targetRotation);
        }

        private void RotateTowards(Quaternion targetRotation)
        {
            if (_rotationSpeed <= 0f)
            {
                transform.rotation = targetRotation;

                return;
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }
}