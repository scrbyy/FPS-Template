using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

using scrbyy.FpsTemplate.Weapons;
using scrbyy.FpsTemplate.Weapons.Guns;

namespace scrbyy.FpsTemplate.UI.ProgressBars
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ReloadProgressBar : MonoBehaviour
    {
        [Header("Fill Settings")]
        [SerializeField] private FillDirection _fillDirection;
        [SerializeField] private float _fallbackReloadTime;
        [SerializeField] private bool _ignoreTimeScale;

        [Header("Visibility")]
        [SerializeField, Range(0f, 1f)] private float _defaultAlpha;
        [SerializeField] private float _showDuration;
        [SerializeField] private float _hideDelayAfterComplete;
        [SerializeField] private float _hideDuration;

        [Header("References")]
        [SerializeField] private WeaponInventory _weaponInventory;
        [SerializeField] private Image _fillImage;
        [SerializeField] private CanvasGroup _canvasGroup;

        private IReloadable _currentReloadable;

        private CancellationTokenSource _fadeCts;
        private CancellationTokenSource _reloadCts;

        private bool _isReloading;

        public bool IsReloading => _isReloading;

        private void Awake()
        {
            if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
            if (_fillImage == null) _fillImage = GetComponent<Image>();

            SetFillByProgress(0f);
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = _defaultAlpha;
            }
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

        private void OnDisable()
        {
            if (_weaponInventory != null)
            {
                _weaponInventory.OnWeaponSelected -= HandleWeaponSelected;
                _weaponInventory.OnWeaponUnselected -= HandleWeaponUnselected;
            }

            DetachCurrentWeapon();
            CancelAndDisposeTokens();

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = _defaultAlpha;
            }
        }

        private void OnDestroy()
        {
            CancelAndDisposeTokens();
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
            CancelReloadTokens();

            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
            _reloadCts = linkedCts;

            ReloadRoutineAsync(Mathf.Max(0.01f, duration), _reloadCts.Token).Forget();
        }

        public void CancelReload()
        {
            CancelReloadTokens();
            _isReloading = false;

            if (_canvasGroup == null) return;

            if (!isActiveAndEnabled || _hideDuration <= 0f)
            {
                CancelFadeTokens();
                _canvasGroup.alpha = _defaultAlpha;
                return;
            }

            FadeToAsync(_defaultAlpha, _hideDuration).Forget();
        }

        public void CompleteReload()
        {
            CancelReloadTokens();
            _isReloading = false;
            SetFillByProgress(1f);
            HideAfterDelayAsync().Forget();
        }

        private async UniTaskVoid ReloadRoutineAsync(float duration, CancellationToken cancellationToken)
        {
            _isReloading = true;
            SetFillByProgress(0f);

            try
            {
                await FadeWithTokenAsync(1f, _showDuration, cancellationToken);

                float elapsed = 0f;
                while (elapsed < duration)
                {
                    elapsed += _ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
                    float progress = Mathf.Clamp01(elapsed / duration);
                    SetFillByProgress(progress);

                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }

                SetFillByProgress(1f);
                _isReloading = false;

                await HideAfterDelayInternalAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTaskVoid HideAfterDelayAsync()
        {
            CancelReloadTokens();

            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
            _reloadCts = linkedCts;

            try
            {
                await HideAfterDelayInternalAsync(_reloadCts.Token);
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
                    ignoreTimeScale: _ignoreTimeScale,
                    cancellationToken: cancellationToken
                );
            }

            await FadeWithTokenAsync(_defaultAlpha, _hideDuration, cancellationToken);
        }

        private async UniTaskVoid FadeToAsync(float targetAlpha, float duration)
        {
            CancelFadeTokens();

            var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
            _fadeCts = linkedCts;

            try
            {
                await FadeWithTokenAsync(targetAlpha, duration, _fadeCts.Token);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private async UniTask FadeWithTokenAsync(float targetAlpha, float duration, CancellationToken cancellationToken)
        {
            if (_canvasGroup == null) return;

            float startAlpha = _canvasGroup.alpha;
            if (duration <= 0f || Mathf.Approximately(startAlpha, targetAlpha))
            {
                _canvasGroup.alpha = targetAlpha;
                return;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += _ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
            }

            _canvasGroup.alpha = targetAlpha;
        }

        private void SetFillByProgress(float progress)
        {
            if (_fillImage == null) return;

            float clamped = Mathf.Clamp01(progress);
            _fillImage.fillAmount = _fillDirection == FillDirection.FillUp
                ? clamped
                : 1f - clamped;
        }

        private void CancelReloadTokens()
        {
            if (_reloadCts != null)
            {
                _reloadCts.Cancel();
                _reloadCts.Dispose();
                _reloadCts = null;
            }
        }

        private void CancelFadeTokens()
        {
            if (_fadeCts != null)
            {
                _fadeCts.Cancel();
                _fadeCts.Dispose();
                _fadeCts = null;
            }
        }

        private void CancelAndDisposeTokens()
        {
            CancelReloadTokens();
            CancelFadeTokens();
            _isReloading = false;
        }
    }
}