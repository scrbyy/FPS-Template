using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using scrbyy.FpsTemplate.Weapons;
using scrbyy.FpsTemplate.Weapons.Guns;

namespace scrbyy.FpsTemplate.UI.ProgressBars
{
    public class ReloadProgressBar : UIProgressBar
    {
        [Header("Reload Settings")]
        [SerializeField] private float _fallbackReloadTime;
        [SerializeField] private float _showDuration;
        [SerializeField] private float _hideDelayAfterComplete;
        [SerializeField] private float _hideDuration;

        [Header("Weapon Reference")]
        [SerializeField] private WeaponInventory _weaponInventory;

        private IReloadable _currentReloadable;
        private CancellationTokenSource _reloadCts;

        private float _targetProgress;
        private bool _isReloading;

        public bool IsReloading => _isReloading;

        protected override void Awake()
        {
            base.Awake();
            SetProgressImmediate(0f);
        }

        private void OnEnable()
        {
            if (_weaponInventory != null)
            {
                _weaponInventory.OnWeaponSelected += HandleWeaponSelected;
                _weaponInventory.OnWeaponUnselected += HandleWeaponUnselected;

                HandleWeaponSelected(_weaponInventory.SelectedWeapon);
            }
        }

        protected override void OnDisable()
        {
            if (_weaponInventory != null)
            {
                _weaponInventory.OnWeaponSelected -= HandleWeaponSelected;
                _weaponInventory.OnWeaponUnselected -= HandleWeaponUnselected;
            }

            DetachCurrentWeapon();
            CancelAndDispose(ref _reloadCts);
            _isReloading = false;

            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            CancelAndDispose(ref _reloadCts);
            base.OnDestroy();
        }

        private void HandleWeaponSelected(Weapon weapon)
        {
            DetachCurrentWeapon();

            if (weapon is IReloadable reloadable)
            {
                _currentReloadable = reloadable;
                SubscribeToReloadableEvents(_currentReloadable);
            }
        }

        private void HandleWeaponUnselected(Weapon weapon)
        {
            if (_currentReloadable != null && ReferenceEquals(weapon, _currentReloadable))
            {
                DetachCurrentWeapon();
                CancelReload();
            }
        }

        private void SubscribeToReloadableEvents(IReloadable reloadable)
        {
            reloadable.ReloadStarted += BeginReload;
            reloadable.ReloadEnded += CompleteReload;
            reloadable.ReloadCancelled += CancelReload;
        }

        private void UnsubscribeFromReloadableEvents(IReloadable reloadable)
        {
            reloadable.ReloadStarted -= BeginReload;
            reloadable.ReloadEnded -= CompleteReload;
            reloadable.ReloadCancelled -= CancelReload;
        }

        private void DetachCurrentWeapon()
        {
            if (_currentReloadable != null)
            {
                UnsubscribeFromReloadableEvents(_currentReloadable);
                _currentReloadable = null;
            }
        }

        public void BeginReload()
        {
            if (_currentReloadable == null) return;

            float duration = _currentReloadable.ReloadDuration > 0f
                ? _currentReloadable.ReloadDuration
                : _fallbackReloadTime;

            BeginReload(duration);
        }

        public void BeginReload(float duration)
        {
            ResetTokenSource(ref _reloadCts, this.GetCancellationTokenOnDestroy());
            ReloadRoutineAsync(Mathf.Max(0.01f, duration), _reloadCts.Token).Forget();
        }

        public void CancelReload()
        {
            CancelAndDispose(ref _reloadCts);
            CancelFillTokens();
            _isReloading = false;

            float duration = _hideDuration > 0f ? _hideDuration : DefaultHideDuration;
            StartFadeTo(DefaultAlpha, duration, this.GetCancellationTokenOnDestroy());
        }

        public void CompleteReload()
        {
            ResetTokenSource(ref _reloadCts, this.GetCancellationTokenOnDestroy());
            _isReloading = false;
            _targetProgress = 1f;

            StartSmoothProgress(() => _targetProgress, _reloadCts.Token);
            HideAfterDelayAsync(_reloadCts.Token).Forget();
        }

        private async UniTaskVoid ReloadRoutineAsync(float duration, CancellationToken cancellationToken)
        {
            _isReloading = true;
            _targetProgress = 0f;
            SetProgressImmediate(0f);

            try
            {
                await FadeWithTokenAsync(1f, _showDuration, cancellationToken);

                float elapsed = 0f;
                while (elapsed < duration)
                {
                    elapsed += GetDeltaTime();
                    _targetProgress = Mathf.Clamp01(elapsed / duration);

                    CancelFillTokens();
                    StartSmoothProgress(() => _targetProgress, cancellationToken);

                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }

                _targetProgress = 1f;
                CancelFillTokens();
                StartSmoothProgress(() => _targetProgress, cancellationToken);
                _isReloading = false;

                await HideAfterDelayInternalAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTaskVoid HideAfterDelayAsync(CancellationToken cancellationToken)
        {
            try
            {
                await HideAfterDelayInternalAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTask HideAfterDelayInternalAsync(CancellationToken cancellationToken)
        {
            if (_hideDelayAfterComplete > 0f)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(_hideDelayAfterComplete),
                    ignoreTimeScale: IgnoreTimeScale,
                    cancellationToken: cancellationToken
                );
            }

            float duration = _hideDuration > 0f ? _hideDuration : DefaultHideDuration;
            await FadeWithTokenAsync(DefaultAlpha, duration, cancellationToken);
        }
    }
}