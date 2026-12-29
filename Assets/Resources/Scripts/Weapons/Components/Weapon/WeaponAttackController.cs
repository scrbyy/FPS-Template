using System;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

using scrbyy.FpsTemplate.Weapons.Data;
using scrbyy.FpsTemplate.Weapons.Data.Interfaces;

namespace scrbyy.FpsTemplate.Weapons
{
    public class WeaponAttackController
    {
        public event Action ReadyToAttack;

        public bool IsAutoAttacking => _isAutoAttacking;

        protected readonly IAttackData _attackData;

        protected float _lastAttackTime = float.NegativeInfinity;
        protected bool _isAutoAttacking;

        protected CancellationTokenSource _attackCts;

        public WeaponAttackController(IAttackData attackData)
        {
            _attackData = attackData;
        }

        public virtual async UniTask StartAttack()
        {
            if (_isAutoAttacking || !CanAttack()) return;

            if (!CanAutoAttack())
            {
                await ExecuteSingleAttackWithCooldown();
                return;
            }

            ResetCts();
            _isAutoAttacking = true;
            try
            {
                float interval = Mathf.Max(0f, _attackData.AfterAttackDelay);
                float nextAttackTime = Mathf.Max(Time.time, _lastAttackTime + interval);

                while (_isAutoAttacking && CanAttack())
                {
                    float delay = nextAttackTime - Time.time;

                    if (delay > 0f)
                    {
                        await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: _attackCts.Token);
                    }

                    if (!_isAutoAttacking || !CanAttack()) break;

                    SingleAttack();

                    interval = Mathf.Max(0f, _attackData.AfterAttackDelay);
                    nextAttackTime = Mathf.Max(Time.time, _lastAttackTime + interval);
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                _isAutoAttacking = false;
            }
        }

        public void StopAttack()
        {
            if (_isAutoAttacking)
            {
                _isAutoAttacking = false;
                _attackCts?.Cancel();
            }
        }

        public virtual void Initialize()
        {
            _attackCts = new CancellationTokenSource();
        }

        public virtual void Deinitialize()
        {
            StopAttack();
            _attackCts?.Dispose();
        }

        protected virtual bool CanAttack() => true;

        protected virtual bool CanAutoAttack()
        {
            return _attackData.FireMode == FireMode.Automatic;
        }

        protected virtual void SingleAttack()
        {
            _lastAttackTime = Time.time;

            ReadyToAttack?.Invoke();
        }

        private async UniTask ExecuteSingleAttackWithCooldown()
        {
            ResetCts();
            try
            {
                float interval = Mathf.Max(0f, _attackData.AfterAttackDelay);
                float nextAttackTime = Mathf.Max(Time.time, _lastAttackTime + interval);
                float delay = nextAttackTime - Time.time;

                if (delay > 0f)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: _attackCts.Token);
                }

                if (!CanAttack()) return;

                SingleAttack();
            }
            catch (OperationCanceledException) { }
        }

        protected void ResetCts()
        {
            _attackCts?.Cancel();
            _attackCts?.Dispose();
            _attackCts = new CancellationTokenSource();
        }
    }
}