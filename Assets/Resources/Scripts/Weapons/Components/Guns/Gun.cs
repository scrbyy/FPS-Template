using Cysharp.Threading.Tasks;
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

            if (_attackController == null && _reloader == null)
            {
                _reloader = new GunReloader(gunData);
                _attackController = new GunAttackController(gunData, _reloader.IsReloading);
                _attackExecuter = new GunAttackExecuter(gunData, _attackMethodFactory, gunData.GetAttackConfig(), _origin, gunData);
            }

            _reloader.Initialize();
            _attackController.Initialize();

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

            if (_attackController != null)
            {
                _attackController.Deinitialize();
                UnsubscribeAttackerEvents();
            }
        }

        public override void Attack()
        {
            _attackController.StartAttack().Forget();
        }

        public void Reload()
        {
            if (!_isOpened) return;
            if (!_attackController.IsAutoAttacking)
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

        protected override void SubscribeAttackerEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack += HandleAttack;
                _attackExecuter.OnHit += HandleAttackerHit;
            }
        }

        protected override void UnsubscribeAttackerEvents()
        {
            if (_attackController != null)
            {
                _attackController.ReadyToAttack -= HandleAttack;
                _attackExecuter.OnHit -= HandleAttackerHit;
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