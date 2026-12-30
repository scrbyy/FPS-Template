using System;
using Zenject;

using scrbyy.FpsTemplate.Weapons.AttackMethods;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public class Gun : Weapon, IAmmoHolder, IReloadable
    {
        public event Action ReloadStarted;
        public event Action ReloadEnded;
        public event Action ReloadCancelled;

        public event Action NoAmmoLeft;
        public event Action AmmoChanged;

        public int CurrentAmmo => _reloader.CurrentAmmo;
        public int ReserveAmmo => _reloader.ReserveAmmo;
        
        public float ReloadDuration => _reloader.ReloadDuration;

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
                NoAmmoLeft?.Invoke();
                _attackController.StopAttack();
            }
        }

        private void NotifyUpdateAmmo()
        {
            AmmoChanged?.Invoke();
        }

        private void NotifyReloadStart()
        {
            ReloadStarted?.Invoke();
        }

        private void NotifyReloadEnd()
        {
            ReloadEnded?.Invoke();
        }

        private void NotifyReloadStop()
        {
            ReloadCancelled?.Invoke();
        }

        protected override bool CanAttack()
        {
            return _reloader.IsReloading == false;
        }

        protected override void SubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack += HandleAttack;
                _attackExecuter.Hitted += HandleAttackerHit;
            }
        }

        protected override void UnsubscribeAttackEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack -= HandleAttack;
                _attackExecuter.Hitted -= HandleAttackerHit;
            }
        }

        protected void SubscribeReloadEvents()
        {
            if (_reloader != null)
            {
                _reloader.ReloadEnded += NotifyUpdateAmmo;

                _reloader.ReloadStarted += NotifyReloadStart;
                _reloader.ReloadEnded += NotifyReloadEnd;
                _reloader.ReloadCancelled += NotifyReloadStop;
            }
        }

        protected void UnsubscribeReloadEvents()
        {
            if (_reloader != null)
            {
                _reloader.ReloadEnded -= NotifyUpdateAmmo;

                _reloader.ReloadStarted -= NotifyReloadStart;
                _reloader.ReloadEnded -= NotifyReloadEnd;
                _reloader.ReloadCancelled -= NotifyReloadStop;
            }
        }
    }
}