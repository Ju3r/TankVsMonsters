using System;
using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(Colorable), typeof(SplineMover))]
public class Enemy : PoolObject
{
    private Colorable _colorable;
    private SplineMover _splineMover;
    private bool _isTargetable;

    public event Action<Enemy> Died;
    public event Action<Enemy> ReachedEnd;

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
        _splineMover.ReachedEnd += OnReachedEnd;
    }

    private void OnDisable()
    {
        _splineMover.ReachedEnd -= OnReachedEnd;
        _splineMover.TargetReached -= OnRewindComplete;
    }

    public void SetColor(GameColor color)
    {
        Color = color;
        _colorable.SetColor(color);
    }

    public void SetSpline(SplineContainer spline)
    {
        _splineMover.SetSpline(spline);
    }

    public void SetProgress(float progress)
    {
        _splineMover.SetProgress(progress);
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
        _splineMover.TargetReached -= OnRewindComplete;
        _splineMover.TargetReached += OnRewindComplete;
        _splineMover.MoveToProgress(progress, speed);
    }

    public void PrepareForSpawn()
    {
        _isTargetable = true;
    }

    public void PrepareForPool()
    {
        _isTargetable = false;
        _splineMover.TargetReached -= OnRewindComplete;
        StopMovement();
    }

    public void Die()
    {
        if (IsTargetable == false)
            return;

        _isTargetable = false;
        StopMovement();
        Died?.Invoke(this);
    }

    public override void Deactivate()
    {
        PrepareForPool();

        base.Deactivate();
    }

    private void OnReachedEnd()
    {
        if (IsTargetable == false)
            return;

        _isTargetable = false;
        ReachedEnd?.Invoke(this);
    }

    private void OnRewindComplete()
    {
        _splineMover.TargetReached -= OnRewindComplete;
        StartMovement();
    }
}
