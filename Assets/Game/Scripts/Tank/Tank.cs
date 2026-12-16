using System;
using TankVsMonsters.AttackPositions;
using TankVsMonsters.Bullets;
using TankVsMonsters.Core;
using TankVsMonsters.Enums;
using TankVsMonsters.Tanks.Lines;
using TankVsMonsters.Visuals;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [RequireComponent(typeof(Colorable), typeof(TankMovement), typeof(TankAmmo))]
    [RequireComponent(typeof(TankAttack), typeof(TankStateController))]
    public class Tank : PoolObject
    {
        private Colorable _colorable;

        public event Action<Tank> Launched;
        public event Action<Tank> QueueExited;
        public event Action<Tank> AttackCycleCompleted;
        public event Action<Tank> AttackReadied;

        public TankStateController Controller { get; private set; }

        public GameColor Color { get; private set; }

        public TankState State => Controller != null ? Controller.State : TankState.Inactive;

        public int AmmoCount => Controller != null ? Controller.AmmoCount : 0;

        public int AmmoCapacity => Controller != null ? Controller.AmmoCapacity : 0;

        public bool HasFullAmmo => Controller != null && Controller.HasFullAmmo;

        public bool IsFirstInQueue => Controller != null && Controller.IsFirstInQueue;

        private void Awake()
        {
            _colorable = GetComponent<Colorable>();
            Controller = GetComponent<TankStateController>();
        }

        private void OnEnable()
        {
            Controller.QueueExited += OnControllerQueueExited;
            Controller.AttackCycleCompleted += OnControllerAttackCycleCompleted;
            Controller.AttackReadied += OnControllerAttackReadied;
        }

        private void OnDisable()
        {
            Controller.QueueExited -= OnControllerQueueExited;
            Controller.AttackCycleCompleted -= OnControllerAttackCycleCompleted;
            Controller.AttackReadied -= OnControllerAttackReadied;
        }

        public void SetColor(GameColor color)
        {
            Color = color;
            _colorable.SetColor(color);
        }

        public void PutInQueue(TankLine line, TankEntryRoute entryRoute)
        {
            if (Controller != null)
            {
                Controller.PutInQueue(line, entryRoute);
            }
        }

        public bool TryToStartMovement()
        {
            if (Controller == null || Controller.TryToStartMovement() == false)
            {
                return false;
            }

            Launched?.Invoke(this);

            return true;
        }

        public bool CanCollectBullet(GameColor bulletColor)
        {
            return Controller != null && Controller.CanCollectBullet(bulletColor);
        }

        public bool TryLoadBullet(Bullet bullet)
        {
            return Controller != null && Controller.TryLoadBullet(bullet);
        }

        public bool TryMoveToAttackPosition(AttackPosition attackPosition)
        {
            return Controller != null && Controller.TryMoveToAttackPosition(attackPosition);
        }

        public void LeaveAttackPosition()
        {
            if (Controller != null)
            {
                Controller.LeaveAttackPosition();
            }
        }

        public void ResetForSpawn()
        {
            if (Controller != null)
            {
                Controller.ResetForSpawn();
            }
        }

        public override void Deactivate()
        {
            ResetForSpawn();

            base.Deactivate();
        }

        private void OnControllerQueueExited()
        {
            QueueExited?.Invoke(this);
        }

        private void OnControllerAttackReadied()
        {
            AttackReadied?.Invoke(this);
        }

        private void OnControllerAttackCycleCompleted()
        {
            AttackCycleCompleted?.Invoke(this);
        }
    }
}