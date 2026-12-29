using Cysharp.Threading.Tasks;
using scrbyy.FpsTemplate.Weapons.AttackMethods;
using scrbyy.FpsTemplate.Weapons.Data;
using scrbyy.FpsTemplate.Weapons.Data.Interfaces;
using scrbyy.FpsTemplate.Weapons.Hit;
using System;
using System.Threading;
using UnityEngine;

namespace scrbyy.FpsTemplate.Weapons
{
    public abstract class WeaponAttacker
    {
        public event Action OnAttack;
        public event Action<HitData> OnHit;

        public bool IsAutoAttacking => _isAutoAttacking;
        protected bool _isAutoAttacking;

        protected readonly IAttackData _attackData;
        protected IAttackMethod _attackMethod;
        protected HitHandler _hitHandler;

        protected CancellationTokenSource _attackCts;
        protected float _lastAttackTime = float.NegativeInfinity;

        public WeaponAttacker(
            AttackMethodData attackConfig,
            Transform origin,
            IAttackData attackData,
            AttackMethodFactory attackFactory)
        {
            _attackData = attackData;
            _attackMethod = attackFactory.Create(attackConfig, origin);
            _hitHandler = new HitHandler();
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

        protected virtual float CalculateDamage(HitData hitData) => _attackData.Damage;

        protected virtual void SingleAttack()
        {
            _lastAttackTime = Time.time;

            OnAttack?.Invoke();
            HitData hitData = _attackMethod.Execute();

            if (hitData.IsHit)
            {
                OnHit?.Invoke(hitData);
                _hitHandler.HandleHit(hitData, CalculateDamage(hitData));
            }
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