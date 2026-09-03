using System.Collections.Generic;
using UnityEngine;

public class RouteOccupancy
{
    private const float DistanceEpsilon = 0.0001f;

    private readonly Dictionary<TankMovement, float> _distances = new();
    private readonly List<TankMovement> _cleanupBuffer = new();

    public bool TryEnter(TankMovement movement, float distance, float minimumDistance, out float acceptedDistance)
    {
        acceptedDistance = 0f;

        if (movement == null)
            return false;

        CleanupMissing();

        if (_distances.TryGetValue(movement, out float existing))
        {
            acceptedDistance = existing;

            return true;
        }

        if (HasSpaceAt(distance, minimumDistance) == false)
            return false;

        _distances.Add(movement, distance);
        acceptedDistance = distance;

        return true;
    }

    public bool TryEnterLoop(TankMovement movement, float distance, float minimumDistance, float trackLength, out float acceptedDistance)
    {
        acceptedDistance = 0f;

        if (movement == null)
            return false;

        CleanupMissing();

        if (_distances.TryGetValue(movement, out float existing))
        {
            acceptedDistance = existing;

            return true;
        }

        if (HasSpaceAtLoop(distance, minimumDistance, trackLength) == false)
            return false;

        _distances.Add(movement, distance);
        acceptedDistance = distance;

        return true;
    }

    public float MoveLinear(TankMovement movement, float requestedDistance, float minimumDistance, float maxDistance, out float currentDistance)
    {
        currentDistance = 0f;

        if (movement == null || _distances.TryGetValue(movement, out float previous) == false)
            return 0f;

        CleanupMissing();

        float allowed = Mathf.Min(Mathf.Max(0f, requestedDistance), Mathf.Max(0f, maxDistance - previous));

        foreach (KeyValuePair<TankMovement, float> entry in _distances)
        {
            if (entry.Key == movement)
                continue;

            float gap = entry.Value - previous;

            if (Mathf.Abs(gap) <= DistanceEpsilon)
            {
                allowed = 0f;
                break;
            }

            if (gap < 0f)
                continue;

            allowed = Mathf.Min(allowed, Mathf.Max(0f, gap - minimumDistance));
        }

        currentDistance = previous + allowed;
        _distances[movement] = currentDistance;

        return allowed;
    }

    public float MoveLoop(TankMovement movement, float requestedDistance, float minimumDistance, float trackLength, bool forward, out float currentDistance)
    {
        currentDistance = 0f;

        if (movement == null || _distances.TryGetValue(movement, out float previous) == false)
            return 0f;

        CleanupMissing();

        float allowed = Mathf.Max(0f, requestedDistance);

        foreach (KeyValuePair<TankMovement, float> entry in _distances)
        {
            if (entry.Key == movement)
                continue;

            float gap = GetForwardGap(previous, entry.Value, trackLength, forward);

            allowed = Mathf.Min(allowed, Mathf.Max(0f, gap - minimumDistance));
        }

        float next = Mathf.Repeat(previous + (forward ? allowed : -allowed), trackLength);

        _distances[movement] = next;
        currentDistance = next;

        return allowed;
    }

    public void Leave(TankMovement movement)
    {
        if (movement != null)
            _distances.Remove(movement);
    }

    public void Clear()
    {
        _distances.Clear();
    }

    public bool HasSpaceAt(float candidate, float minimumDistance)
    {
        foreach (float d in _distances.Values)
        {
            if (Mathf.Abs(d - candidate) + DistanceEpsilon < minimumDistance)
                return false;
        }

        return true;
    }

    public bool HasSpaceAtLoop(float candidate, float minimumDistance, float trackLength)
    {
        foreach (float d in _distances.Values)
        {
            float direct = Mathf.Abs(d - candidate);
            float circular = Mathf.Min(direct, trackLength - direct);

            if (circular + DistanceEpsilon < minimumDistance)
                return false;
        }

        return true;
    }

    private float GetForwardGap(float current, float other, float trackLength, bool forward)
    {
        float raw = forward ? other - current : current - other;

        if (Mathf.Abs(raw) <= DistanceEpsilon)
            return 0f;

        if (raw < 0f)
            raw += trackLength;

        return raw;
    }

    private void CleanupMissing()
    {
        _cleanupBuffer.Clear();

        foreach (TankMovement key in _distances.Keys)
        {
            if (key == null || key.isActiveAndEnabled == false)
                _cleanupBuffer.Add(key);
        }

        foreach (TankMovement key in _cleanupBuffer)
            _distances.Remove(key);
    }
}
