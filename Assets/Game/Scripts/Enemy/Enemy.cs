using System;
using TankVsMonsters.Audio;
using TankVsMonsters.Core;
using TankVsMonsters.Enums;
using TankVsMonsters.Splines;
using TankVsMonsters.Visuals;
using UnityEngine;
using UnityEngine.Splines;

namespace TankVsMonsters.Enemies
{
    [RequireComponent(typeof(Colorable), typeof(SplineMover))]
    public class Enemy : PoolObject
    {
        private Colorable _colorable;
        private SplineMover _splineMover;
        private bool _isTargetable;

        public event Action<Enemy> DeathCompleted;
        public event Action<Enemy> EndReached;
        public event Action<GameColor> ColorChanged;

        public GameColor Color { get; private set; }

        public float Progress => _splineMover.Progress;

        public bool IsTargetable => _isTargetable && gameObject.activeInHierarchy;

        private void Awake()
        {
            _colorable = GetComponent<Colorable>();
            _splineMover = GetComponent<SplineMover>();
        }

        private void OnEnable()
        {
            _splineMover.EndReached += OnSplineEndReached;
        }

        private void OnDisable()
        {
            _splineMover.EndReached -= OnSplineEndReached;
            _splineMover.TargetReached -= OnRewindCompleted;
        }

        public void SetColor(GameColor color)
        {
            Color = color;
            _colorable.SetColor(color);

            ColorChanged?.Invoke(color);
        }

        public void SetSpline(SplineContainer spline)
        {
            _splineMover.SetSpline(spline);
        }

        public void SetProgress(float progress)
        {
            _splineMover.SetProgress(progress);
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            _splineMover.SpeedMultiplier = multiplier;
        }

        public void StartMovement()
        {
            _splineMover.StartMovement();
        }

        public void StopMovement()
        {
            _splineMover.StopMovement();
        }

        public void Rewind(float progress, float speed)
        {
            _splineMover.TargetReached -= OnRewindCompleted;
            _splineMover.TargetReached += OnRewindCompleted;
            _splineMover.MoveToProgress(progress, speed);
        }

        public void PrepareForSpawn()
        {
            _isTargetable = true;
        }

        public void PrepareForPool()
        {
            _isTargetable = false;
            _splineMover.TargetReached -= OnRewindCompleted;
            StopMovement();
        }

        public void Die()
        {
            if (IsTargetable == false)
            {
                return;
            }

            _isTargetable = false;
            StopMovement();
            GameAudio.Play(SoundEffect.Monster);
            DeathCompleted?.Invoke(this);
        }

        public override void Deactivate()
        {
            PrepareForPool();

            base.Deactivate();
        }

        private void OnSplineEndReached()
        {
            if (IsTargetable == false)
            {
                return;
            }

            _isTargetable = false;
            EndReached?.Invoke(this);
        }

        private void OnRewindCompleted()
        {
            _splineMover.TargetReached -= OnRewindCompleted;
            StartMovement();
        }
    }
}