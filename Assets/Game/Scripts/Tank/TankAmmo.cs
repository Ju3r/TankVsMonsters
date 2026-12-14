using System;
using System.Collections.Generic;
using TankVsMonsters.Bullets;
using TankVsMonsters.Core;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    public class TankAmmo : MonoBehaviour
    {
        [SerializeField] private Transform[] _slots = new Transform[GameplayRules.TankAmmoCapacity];

        private readonly List<Bullet> _ammo = new(GameplayRules.TankAmmoCapacity);

        public event Action<int, int> CountChanged;
        public event Action Filled;

        public int Count => _ammo.Count;

        public int Capacity => GameplayRules.TankAmmoCapacity;

        public bool IsFull => Count >= Capacity;

        public bool CanLoad => IsFull == false && HasValidSlot(Count);

        public bool TryLoad(Bullet bullet)
        {
            if (bullet == null || CanLoad == false)
            {
                return false;
            }

            Transform slot = _slots[Count];

            _ammo.Add(bullet);
            bullet.StoreAt(slot);

            CountChanged?.Invoke(Count, Capacity);

            if (IsFull)
            {
                Filled?.Invoke();
            }

            return true;
        }

        public bool TryTakeNext(out Bullet bullet)
        {
            bullet = null;

            if (_ammo.Count == 0)
            {
                return false;
            }

            bullet = _ammo[0];
            _ammo.RemoveAt(0);

            CountChanged?.Invoke(Count, Capacity);

            return bullet != null;
        }

        public void Clear()
        {
            if (_ammo.Count == 0)
            {
                return;
            }

            Bullet[] ammoToRelease = _ammo.ToArray();
            _ammo.Clear();

            foreach (Bullet bullet in ammoToRelease)
            {
                if (bullet != null)
                {
                    bullet.Recycle();
                }
            }

            CountChanged?.Invoke(Count, Capacity);
        }

        private bool HasValidSlot(int index)
        {
            return _slots != null &&
                   index >= 0 &&
                   index < Capacity &&
                   index < _slots.Length &&
                   _slots[index] != null;
        }
    }
}