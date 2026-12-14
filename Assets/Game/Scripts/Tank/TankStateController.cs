using System;
using TankVsMonsters.AttackPositions;
using TankVsMonsters.Audio;
using TankVsMonsters.Bullets;
using TankVsMonsters.Enums;
using TankVsMonsters.Spawners;
using TankVsMonsters.Tanks.Lines;
using UnityEngine;

namespace TankVsMonsters.Tanks
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TankMovement), typeof(TankAmmo), typeof(TankAttack))]
    public class TankStateController : MonoBehaviour
    {
        private Tank _tank;
        private TankMovement _movement;
        private TankAmmo _ammo;
        private TankAttack _attack;

        private TankLine _line;
        private TankEntryRoute _entryRoute;
        private AttackPosition _attackPosition;

        public event Action QueueExited;
        public event Action AttackReadied;
        public event Action AttackCycleCompleted;

        public TankState State { get; private set; } = TankState.Inactive;

        public int AmmoCount => _ammo != null ? _ammo.Count : 0;

        public int AmmoCapacity => _ammo != null ? _ammo.Capacity : 0;

        public bool HasFullAmmo => _ammo != null && _ammo.IsFull;

        public bool IsFirstInQueue => State == TankState.Queued && _line != null && _line.IsFirst(_tank);

        private void Awake()
        {
            _tank = GetComponent<Tank>();
            _movement = GetComponent<TankMovement>();
            _ammo = GetComponent<TankAmmo>();
            _attack = GetComponent<TankAttack>();
        }

        private void OnEnable()
        {
            _movement.EntryClearanceReached += OnEntryClearanceReached;
            _movement.MainTrackEntered += OnMainTrackEntered;
            _movement.LapCompleted += OnLapCompleted;
            _movement.AttackPositionReached += OnAttackPositionReached;
            _movement.LeaveRouteCompleted += OnLeaveRouteCompleted;
            _ammo.Filled += OnAmmoFilled;
            _attack.AttackFinished += OnAttackFinished;
            _attack.PendingShotsCompleted += OnPendingShotsCompleted;
        }

        private void OnDisable()
        {
            _movement.EntryClearanceReached -= OnEntryClearanceReached;
            _movement.MainTrackEntered -= OnMainTrackEntered;
            _movement.LapCompleted -= OnLapCompleted;
            _movement.AttackPositionReached -= OnAttackPositionReached;
            _movement.LeaveRouteCompleted -= OnLeaveRouteCompleted;
            _ammo.Filled -= OnAmmoFilled;
            _attack.AttackFinished -= OnAttackFinished;
            _attack.PendingShotsCompleted -= OnPendingShotsCompleted;
        }

        public void PutInQueue(TankLine line, TankEntryRoute entryRoute)
        {
            if (line == null || entryRoute == null)
            {
                return;
            }

            _movement.StopMovement();
            _line = line;
            _entryRoute = entryRoute;
            State = TankState.Queued;
        }

        public void MoveToQueuePosition(Vector3 position, float clearanceDistance = 0f)
        {
            if (State == TankState.Queued && _entryRoute != null)
            {
                _movement.MoveToQueuePosition(position, _entryRoute.transform.rotation, clearanceDistance);
            }
        }

        public bool TryToStartMovement()
        {
            if (IsFirstInQueue == false || _entryRoute == null)
            {
                return false;
            }

            if (_movement.TryStartEntering(_entryRoute, _line.QueueClearanceDistance) == false)
            {
                return false;
            }

            State = TankState.EnteringTrack;
            GameAudio.Play(SoundEffect.Departure);

            return true;
        }

        public bool CanCollectBullet(GameColor bulletColor)
        {
            return State == TankState.DrivingOnLoop && bulletColor == _tank.Color && _ammo.CanLoad;
        }

        public bool TryLoadBullet(Bullet bullet)
        {
            if (bullet == null || CanCollectBullet(bullet.Color) == false)
            {
                return false;
            }

            if (_ammo.TryLoad(bullet) == false)
            {
                return false;
            }

            GameAudio.Play(HasFullAmmo ? SoundEffect.Ready : SoundEffect.Pickup);

            return true;
        }

        public bool TryMoveToAttackPosition(AttackPosition attackPosition)
        {
            if (State != TankState.SeekingExit || attackPosition == null || attackPosition.IsReservedBy(_tank) == false)
            {
                return false;
            }

            if (_movement.TryStartDirectMovement(attackPosition) == false)
            {
                return false;
            }

            _attackPosition = attackPosition;
            State = TankState.MovingToAttackPosition;

            return true;
        }

        public bool TryBeginAttack(EnemySpawner enemySpawner)
        {
            if (State != TankState.Attacking || enemySpawner == null)
            {
                return false;
            }

            return _attack.Begin(enemySpawner);
        }

        public void LeaveAttackPosition()
        {
            if (State == TankState.Attacking)
            {
                StartLeavingAttackPosition();
            }
        }

        public void ResetForSpawn()
        {
            if (_attack != null)
            {
                _attack.CancelAttack();
            }

            if (_movement != null)
            {
                _movement.StopMovement();
            }

            if (_ammo != null)
            {
                _ammo.Clear();
            }

            if (_attackPosition != null)
            {
                _attackPosition.Release(_tank);
            }

            _line = null;
            _entryRoute = null;
            _attackPosition = null;
            State = TankState.Inactive;
        }

        private void OnEntryClearanceReached()
        {
            if (_line == null)
            {
                return;
            }

            QueueExited?.Invoke();

            _entryRoute = null;
        }

        private void OnMainTrackEntered()
        {
            if (State == TankState.EnteringTrack)
            {
                State = HasFullAmmo ? TankState.SeekingExit : TankState.DrivingOnLoop;
            }
        }

        private void OnAmmoFilled()
        {
            if (State == TankState.DrivingOnLoop)
            {
                State = TankState.SeekingExit;
            }
        }

        private void OnLapCompleted()
        {
            if (State == TankState.DrivingOnLoop && _line != null)
            {
                _line.Add(_tank);
            }
        }

        private void OnAttackPositionReached()
        {
            if (State != TankState.MovingToAttackPosition || _attackPosition == null)
            {
                return;
            }

            State = TankState.Attacking;
            AttackReadied?.Invoke();
        }

        private void OnAttackFinished()
        {
            if (State == TankState.Attacking)
            {
                StartLeavingAttackPosition();
            }
        }

        private void StartLeavingAttackPosition()
        {
            if (_attackPosition == null)
            {
                CompleteAttackCycle();

                return;
            }

            State = TankState.LeavingAttackPosition;

            if (_movement.TryStartLeaveRoute(_attackPosition))
            {
                return;
            }

            CompleteAttackCycle();
        }

        private void OnLeaveRouteCompleted()
        {
            if (State == TankState.LeavingAttackPosition)
            {
                CompleteAttackCycle();
            }
        }

        private void CompleteAttackCycle()
        {
            if (_attackPosition != null)
            {
                _attackPosition.Release(_tank);
            }

            _attackPosition = null;
            State = TankState.Inactive;

            if (_attack != null && _attack.HasPendingShots)
            {
                return;
            }

            AttackCycleCompleted?.Invoke();
        }

        private void OnPendingShotsCompleted()
        {
            if (State != TankState.Inactive)
            {
                return;
            }

            AttackCycleCompleted?.Invoke();
        }
    }
}