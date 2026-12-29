using System;
using Zenject;

using scrbyy.FpsTemplate.Weapons.AttackMethods;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public class Gun : Weapon, IAmmoHolder
    {
        public event Action OnReloadStart;
        public event Action<int, int> OnAmmoChanged;
        public event Action OnNoAmmoLeft;

        public int CurrentAmmo => _reloader.CurrentAmmo;
        public int ReserveAmmo => _reloader.ReserveAmmo;

        private GunReloader _reloader;

        [Inject] private AttackMethodFactory _attackMethodFactory;

        public override void Initialize()
        {
            base.Initialize();

            if (_data is not GunData gunData) return;

            if (_attackController == null && _reloader == null && _attackExecuter == null)
            {
                _reloader = new GunReloader(gunData);
                _attackController = new WeaponAttackController(gunData, CanAttack);
                _attackExecuter = new GunAttackExecuter(gunData, _attackMethodFactory, gunData.GetAttackConfig(), _origin, gunData);
            }

            _reloader.Initialize();
            _attackController.Initialize();

            SubscribeReloadEvents();
            SubscribeAttackEvents();

            NotifyUpdateAmmo();
        }

        public override void Deinitialize()
        {
            base.Deinitialize();

            if (_reloader != null)
            {
                _reloader.Deinitialize();
                UnsubscribeReloadEvents();
            }

            if (_attackController != null)
            {
                _attackController.Deinitialize();
                UnsubscribeAttackEvents();
            }
        }

        public void Reload()
        {
            if (_isOpened == false) return;
            if (_attackController.IsAutoAttacking == false)
            {
                _reloader.Reload();
            }
        }

        protected override void HandleAttack()
        {
            if (_reloader.HasAmmo())
            {
                _attackExecuter.ExecuteAttack();
                _reloader.UseBullet();
                NotifyAttack();
                NotifyUpdateAmmo();
            }
            else
            {
                OnNoAmmoLeft?.Invoke();
                _attackController.StopAttack();
            }
        }

        private void NotifyUpdateAmmo()
        {
            OnAmmoChanged?.Invoke(_reloader.CurrentAmmo, _reloader.ReserveAmmo);
        }

        private void NotifyReloadStart()
        {
            OnReloadStart?.Invoke();
        }

        protected override void SubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack += HandleAttack;
                _attackExecuter.OnHit += HandleAttackerHit;
            }
        }

        protected override void UnsubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack -= HandleAttack;
                _attackExecuter.OnHit -= HandleAttackerHit;
            }
        }

        protected void SubscribeReloadEvents()
        {
            if (_reloader != null)
            {
                _reloader.OnReloadEnd += NotifyUpdateAmmo;
                _reloader.OnReloadStart += NotifyReloadStart;
            }
        }

        protected void UnsubscribeReloadEvents()
        {
            if (_reloader != null)
            {
                _reloader.OnReloadEnd -= NotifyUpdateAmmo;
                _reloader.OnReloadStart -= NotifyReloadStart;
            }
        }

        protected override bool CanAttack()
        {
            return _reloader.IsReloading == false;
        }
    }
}