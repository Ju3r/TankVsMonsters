using System.Collections.Generic;
using TankVsMonsters.Enums;
using UnityEngine;

namespace TankVsMonsters.Tanks.Lines
{
    public class TankLine
    {
        private readonly TankEntryRoute _entryRoute;
        private readonly float _distanceBetweenTanks;

        private readonly List<Tank> _tanks = new();

        public Tank FirstTank => _tanks.Count > 0 ? _tanks[0] : null;

        public float QueueClearanceDistance
        {
            get
            {
                if (_entryRoute == null || _entryRoute.Track == null)
                {
                    return _distanceBetweenTanks;
                }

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
            {
                return false;
            }

            if (tank.State == TankState.Inactive)
            {
                _tanks.Add(tank);
                tank.PutInQueue(this, _entryRoute);
                tank.transform.SetPositionAndRotation(GetPosition(_tanks.Count - 1), _entryRoute.transform.rotation);

                return true;
            }

            int index = 0;

            while (index < _tanks.Count && _tanks[index].State == TankState.EnteringTrack)
            {
                index++;
            }

            _tanks.Insert(index, tank);
            tank.PutInQueue(this, _entryRoute);

            float clearanceDistance = index + 1 < _tanks.Count ? _distanceBetweenTanks : 0f;

            tank.Controller.MoveToQueuePosition(GetPosition(index), clearanceDistance);

            UpdatePositions(index + 1);

            return true;
        }

        public void Remove(Tank tank)
        {
            int index = _tanks.IndexOf(tank);

            if (index < 0)
            {
                return;
            }

            _tanks.RemoveAt(index);

            UpdatePositions(index);
        }

        public bool Contains(Tank tank)
        {
            return _tanks.Contains(tank);
        }

        public bool IsFirst(Tank tank)
        {
            return tank != null && FirstTank == tank;
        }

        private void UpdatePositions(int startIndex)
        {
            for (int i = startIndex; i < _tanks.Count; i++)
            {
                Tank queuedTank = _tanks[i];

                if (queuedTank != null && queuedTank.State == TankState.Queued)
                {
                    queuedTank.Controller.MoveToQueuePosition(GetPosition(i));
                }
            }
        }

        private Vector3 GetPosition(int index)
        {
            Transform spawnPoint = _entryRoute.transform;

            return spawnPoint.position - spawnPoint.forward * (_distanceBetweenTanks * index);
        }
    }
}