using System;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Splines
{
    public class SplineMover : MonoBehaviour
    {
        private const float MinTangentSqrMagnitude = 0.001f;

        [SerializeField] private float _speed = 0.1f;
        [SerializeField] private Vector3 _rotationOffset;

        private SplineContainer _spline;

        private float _progressStep;
        private float _targetProgress = 1f;
        private float _activeSpeed;
        private bool _isMoving;
        private bool _hasTarget;

        public event Action EndReached;
        public event Action TargetReached;

        public float SpeedMultiplier { get; set; } = 1f;

        public float Progress => _progressStep;

        public bool IsMoving => _isMoving;

        private void Update()
        {
            if (_isMoving == false || _spline == null)
            {
                return;
            }

            Move();
        }

        public void SetSpline(SplineContainer spline)
        {
            _spline = spline;
            _progressStep = 0f;
            _targetProgress = 1f;
            _isMoving = false;
            _hasTarget = false;
        }

        public void SetProgress(float progress)
        {
            _progressStep = Mathf.Clamp01(progress);
            _targetProgress = _progressStep;
            _isMoving = false;
            _hasTarget = false;

            UpdatePosition();
        }

        public void StartMovement()
        {
            if (_spline == null)
            {
                return;
            }

            _targetProgress = 1f;
            _activeSpeed = _speed;
            _hasTarget = false;
            _isMoving = true;
        }

        public void MoveToProgress(float targetProgress)
        {
            MoveToProgress(targetProgress, _speed);
        }

        public void MoveToProgress(float targetProgress, float speed)
        {
            if (_spline == null)
            {
                return;
            }

            _targetProgress = Mathf.Clamp01(targetProgress);
            _activeSpeed = speed;
            _hasTarget = true;

            if (Mathf.Approximately(_progressStep, _targetProgress))
            {
                _progressStep = _targetProgress;
                _isMoving = false;
                _hasTarget = false;

                UpdatePosition();
                TargetReached?.Invoke();

                return;
            }

            _isMoving = true;
        }

        public void StopMovement()
        {
            _isMoving = false;
            _hasTarget = false;
        }

        private void Move()
        {
            float targetProgress = _hasTarget ? _targetProgress : 1f;
            float direction = Mathf.Sign(targetProgress - _progressStep);
            float speed = _hasTarget ? _activeSpeed : _activeSpeed * SpeedMultiplier;
            float nextProgress = _progressStep + direction * speed * Time.deltaTime;

            bool isTargetReached = direction > 0f ? nextProgress >= targetProgress : nextProgress <= targetProgress;

            if (isTargetReached)
            {
                _progressStep = targetProgress;
                _isMoving = false;

                UpdatePosition();

                if (_hasTarget)
                {
                    _hasTarget = false;
                    TargetReached?.Invoke();
                }
                else if (Mathf.Approximately(targetProgress, 1f))
                {
                    EndReached?.Invoke();
                }

                return;
            }

            _progressStep = Mathf.Clamp01(nextProgress);
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            if (_spline == null)
            {
                return;
            }

            Vector3 position = _spline.EvaluatePosition(_progressStep);
            Vector3 tangent = _spline.EvaluateTangent(_progressStep);

            transform.position = position;

            if (tangent.sqrMagnitude > MinTangentSqrMagnitude)
            {
                Quaternion splineRotation = Quaternion.LookRotation(tangent, Vector3.up);
                transform.rotation = splineRotation * Quaternion.Euler(_rotationOffset);
            }
        }
    }
}