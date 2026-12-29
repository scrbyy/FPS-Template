using System;
using System.Threading;
using Cysharp.Threading.Tasks;

using scrbyy.FpsTemplate.Weapons.Data.Interfaces;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public class GunReloader : IReloadable
    {
        public event Action ReloadStarted;
        public event Action ReloadEnded;
        public event Action ReloadCancelled;

        public bool IsReloading => _isReloading;

        public int CurrentAmmo => _currentAmmo;
        public int ReserveAmmo => _reserveAmmo;
        public float ReloadDuration => _ammoData.ReloadDuration;

        private int _currentAmmo;
        private int _reserveAmmo;
        private bool _isReloading;

        private CancellationTokenSource _reloadCts;
        private IAmmoData _ammoData;

        public GunReloader(IAmmoData ammoData)
        {
            _ammoData = ammoData;
            _currentAmmo = ammoData.StartAmmo;
            _reserveAmmo = ammoData.ReserveAmmo;
        }

        public void Initialize()
        {
            _isReloading = false;

            _reloadCts = new CancellationTokenSource();
        }

        public void Deinitialize()
        {
            if (_isReloading)
            {
                _isReloading = false;
                _reloadCts?.Cancel();
                ReloadCancelled?.Invoke();
            }
        }

        public void Reload()
        {
            if (_isReloading) return;
            if (_reserveAmmo <= 0) return;
            if (_currentAmmo >= _ammoData.MagazineSize) return;
            ReloadTask().Forget();
        }

        public void UseBullet()
        {
            if(_currentAmmo == 0) return;
            _currentAmmo--;
        }

        public bool HasAmmo()
        {
            return _currentAmmo > 0;
        }

        private async UniTaskVoid ReloadTask()
        {
            _isReloading = true;

            ResetCts();

            ReloadStarted?.Invoke();

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_ammoData.ReloadDuration), cancellationToken: _reloadCts.Token);

                int neededAmmo = _ammoData.MagazineSize - _currentAmmo;
                int amountToReload = Math.Min(_reserveAmmo, neededAmmo);

                _currentAmmo += amountToReload;
                _reserveAmmo -= amountToReload;

                ReloadEnded?.Invoke();
            }
            catch (OperationCanceledException) { }
            finally
            {
                ReloadCancelled?.Invoke();
                _isReloading = false;
            }
        }

        private void ResetCts()
        {
            _reloadCts?.Cancel();
            _reloadCts?.Dispose();
            _reloadCts = new CancellationTokenSource();
        }
    }
}