using scrbyy.FpsTemplate.Weapons.AttackMethods;
using System;
using Zenject;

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

            if (_attacker == null && _reloader == null)
            {
                _reloader = new GunReloader(gunData);
                _attacker = new GunAttacker(_origin, _reloader.CanShoot, gunData, gunData, _attackMethodFactory);
            }

            _reloader.Initialize();
            _attacker.Initialize();

            SubscribeReloaderEvents();
            SubscribeAttackerEvents();

            NotifyUpdateAmmo();
        }

        public override void Deinitialize()
        {
            base.Deinitialize();

            if (_reloader != null)
            {
                _reloader.Deinitialize();
                UnsubscribeReloaderEvents();

            }

            if (_attacker != null)
            {
                _attacker.Deinitialize();
                UnsubscribeAttackerEvents();
            }
        }

        public void Reload()
        {
            if (!_isOpened) return;
            if (!_attacker.IsAutoAttacking)
            {
                _reloader.Reload();
            }
        }

        public void HandleAttack()
        {
            if (_reloader.HasAmmo())
            {
                NotifyAttack();
                _reloader.UseBullet();
                NotifyUpdateAmmo();
            }
            else
            {
                OnNoAmmoLeft?.Invoke();
                _attacker.StopAttack();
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

        protected override void SubscribeAttackerEvents()
        {
            if (_attacker != null)
            {
                _attacker.OnAttack += HandleAttack;
                _attacker.OnHit += HandleAttackerHit;
            }
        }

        protected override void UnsubscribeAttackerEvents()
        {
            if (_attacker != null)
            {
                _attacker.OnAttack -= HandleAttack;
                _attacker.OnHit -= HandleAttackerHit;
            }
        }

        protected void SubscribeReloaderEvents()
        {
            if (_reloader != null)
            {
                _reloader.OnReloadEnd += NotifyUpdateAmmo;
                _reloader.OnReloadStart += NotifyReloadStart;
            }
        }

        protected void UnsubscribeReloaderEvents()
        {
            if (_reloader != null)
            {
                _reloader.OnReloadEnd -= NotifyUpdateAmmo;
                _reloader.OnReloadStart -= NotifyReloadStart;
            }
        }
    }
}