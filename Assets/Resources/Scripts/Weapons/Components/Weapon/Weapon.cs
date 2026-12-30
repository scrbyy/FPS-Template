using System;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

using scrbyy.FpsTemplate.Weapons.Hit;
using scrbyy.FpsTemplate.Characters.Player.Movement;

namespace scrbyy.FpsTemplate.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public event Action OpenStarted;
        public event Action Attacked;
        public event Action AttackStopped;
        public event Action<HitData> Contacted;

        [SerializeField] protected WeaponData _data;
        [SerializeField] protected Transform _origin;
        [SerializeField] protected CharacterSpeed _ownerSpeedHandler;

        protected CancellationTokenSource _openCts;
        protected WeaponSpeedModifier _speedModifier;
        protected WeaponAttackController _attackController;

        protected WeaponAttackExecuter _attackExecuter;

        protected bool _isOpened;

        public virtual void Initialize()
        {
            _isOpened = false;
            _openCts = new CancellationTokenSource();

            OpenStarted?.Invoke();

            OpenDelay(_data.OpenDelay).Forget();

            _speedModifier = new WeaponSpeedModifier(_data.SpeedMultiplier);

            _ownerSpeedHandler.AddModifier(_speedModifier);
        }

        public virtual void Deinitialize()
        {
            if (_openCts != null)
            {
                _openCts.Cancel();
                _openCts.Dispose();
                _openCts = null;
            }

            _isOpened = false;
            _ownerSpeedHandler.RemoveModifier(_speedModifier);
        }

        public virtual void Attack()
        {
            if (_isOpened == false) return;
            _attackController?.StartAttack().Forget();
        }

        public virtual void StopAttack()
        {
            _attackController?.StopAttack();
            NotifyAttackStopped();
        }

        protected virtual void HandleAttack()
        {
            _attackExecuter?.ExecuteAttack();
            NotifyAttack();
        }

        protected virtual bool CanAttack()
        {
            return true;
        }

        protected async UniTask OpenDelay(float openTime)
        {
            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(openTime), cancellationToken: _openCts.Token);
                _isOpened = true;
            }
            catch (OperationCanceledException) { }
        }

        protected virtual void SubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack += HandleAttack;
                _attackExecuter.Hitted += HandleAttackerHit;
            }
        }

        protected virtual void UnsubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack -= HandleAttack;
                _attackExecuter.Hitted -= HandleAttackerHit;
            }
        }

        protected void HandleAttackerHit(HitData hitData)
        {
            NotifyShotContact(hitData);
        }

        protected void NotifyAttack() => Attacked?.Invoke();

        protected void NotifyAttackStopped() => AttackStopped?.Invoke();

        protected void NotifyShotContact(HitData hitData) => Contacted?.Invoke(hitData);
    }
}