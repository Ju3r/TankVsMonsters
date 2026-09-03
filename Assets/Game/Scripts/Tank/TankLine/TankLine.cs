using System.Collections.Generic;
using UnityEngine;

public class TankLine
{
    private readonly TankEntryRoute _entryRoute;
    private readonly float _distanceBetweenTanks;

    private readonly List<Tank> _tanks = new();

    public float QueueClearanceDistance
    {
        get
        {
            if (_entryRoute == null || _entryRoute.Track == null)
                return _distanceBetweenTanks;

            return Mathf.Max(_distanceBetweenTanks, _entryRoute.Track.MinimumDistanceBetweenTanks);
        }
    }

    public TankLine(TankEntryRoute entryRoute, float distanceBetweenTanks)
    {
        _entryRoute = entryRoute;
        _distanceBetweenTanks = Mathf.Max(0f, distanceBetweenTanks);
    }

    public bool Add(Tank tank)
    {
        if (tank == null || _entryRoute == null || _tanks.Contains(tank))
            return false;

        _tanks.Add(tank);
        tank.PutInQueue(this, _entryRoute);

        UpdatePositions();

        return true;
    }

    public void Remove(Tank tank)
    {
        if (_tanks.Remove(tank) == false)
            return;

        UpdatePositions();
    }

    public bool Contains(Tank tank)
    {
        return _tanks.Contains(tank);
    }

    public bool IsFirst(Tank tank)
    {
        return tank != null && _tanks.Count > 0 && _tanks[0] == tank;
    }

    private void UpdatePositions()
    {
        Transform spawnPoint = _entryRoute.transform;

        for (int i = 0; i < _tanks.Count; i++)
        {
            Tank tank = _tanks[i];

            if (tank == null || tank.State != TankState.Queued)
                continue;

            Vector3 position = spawnPoint.position - spawnPoint.forward * (_distanceBetweenTanks * i);

            tank.transform.SetPositionAndRotation(position, spawnPoint.rotation);
        }
    }
}