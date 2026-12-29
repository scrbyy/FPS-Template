using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace scrbyy.FpsTemplate.UI.ProgressBars
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIProgressBar : MonoBehaviour
    {
        [Header("Base Fill Settings")]
        [SerializeField] private FillDirection _fillDirection;
        [SerializeField] private float _smoothSpeed = 12f;
        [SerializeField] private bool _ignoreTimeScale;

        [Header("Base Visibility")]
        [SerializeField, Range(0f, 1f)] private float _defaultAlpha;
        [SerializeField] private float _defaultHideDuration = 0.25f;

        [Header("Base References")]
        [SerializeField] private Image _fillImage;
        [SerializeField] private CanvasGroup _canvasGroup;

        private CancellationTokenSource _fadeCts;
        private CancellationTokenSource _fillCts;
        private bool _isFilling;

        protected FillDirection FillDirection => _fillDirection;
        protected float SmoothSpeed => _smoothSpeed;
        protected bool IgnoreTimeScale => _ignoreTimeScale;
        protected float DefaultAlpha => _defaultAlpha;
        protected float DefaultHideDuration => _defaultHideDuration;

        protected Image FillImage
        {
            get => _fillImage;
            set => _fillImage = value;
        }

        protected CanvasGroup CanvasGroup
        {
            get => _canvasGroup;
            set => _canvasGroup = value;
        }

        protected float CurrentFillAmount => _fillImage != null ? _fillImage.fillAmount : 0f;

        protected virtual void Awake()
        {
            InitializeComponents();
            SetAlphaImmediate(_defaultAlpha);
        }

        protected virtual void OnDisable()
        {
            CancelFillTokens();
            CancelFadeTokens();
            SetAlphaImmediate(_defaultAlpha);
        }

        protected virtual void OnDestroy()
        {
            CancelFillTokens();
            CancelFadeTokens();
        }

        protected void InitializeComponents()
        {
            if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
            if (_fillImage == null) _fillImage = GetComponent<Image>();
        }

        protected float MapProgressToFill(float progress)
        {
            float clamped = Mathf.Clamp01(progress);
            return _fillDirection == FillDirection.FillUp ? clamped : 1f - clamped;
        }

        protected void SetProgressImmediate(float progress)
        {
            if (_fillImage == null) return;
            _fillImage.fillAmount = MapProgressToFill(progress);
        }

        protected void StartSmoothProgress(
            Func<float> getTargetProgress,
            CancellationToken baseToken,
            float? speedOverride = null)
        {
            if (_fillImage == null || getTargetProgress == null) return;

            if (_isFilling) return;

            ResetTokenSource(ref _fillCts, baseToken);
            SmoothProgressAsync(getTargetProgress, speedOverride ?? _smoothSpeed, _fillCts.Token).Forget();
        }

        private async UniTaskVoid SmoothProgressAsync(
            Func<float> getTargetProgress,
            float speed,
            CancellationToken cancellationToken)
        {
            _isFilling = true;

            try
            {
                while (true)
                {
                    float targetFill = MapProgressToFill(getTargetProgress());
                    float currentFill = _fillImage.fillAmount;

                    if (Mathf.Approximately(currentFill, targetFill))
                    {
                        _fillImage.fillAmount = targetFill;
                        break;
                    }

                    float t = speed > 0f ? 1f - Mathf.Exp(-speed * GetDeltaTime()) : 1f;
                    _fillImage.fillAmount = Mathf.Lerp(currentFill, targetFill, t);

                    await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _isFilling = false;
            }
        }

        protected void SetAlphaImmediate(float alpha)
        {
            if (_canvasGroup == null) return;
            _canvasGroup.alpha = Mathf.Clamp01(alpha);
        }

        protected void ShowImmediate()
        {
            CancelFadeTokens();
            SetAlphaImmediate(1f);
        }

        protected void HideImmediate()
        {
            CancelFadeTokens();
            SetAlphaImmediate(_defaultAlpha);
        }

        protected void StartFadeTo(float targetAlpha, float duration, CancellationToken? baseToken = null)
        {
            if (CanvasGroup == null) return;

            if (!isActiveAndEnabled || duration <= 0f)
            {
                CancelFadeTokens();
                SetAlphaImmediate(targetAlpha);
                return;
            }

            ResetTokenSource(ref _fadeCts, baseToken);
            FadeWithTokenAsync(targetAlpha, duration, _fadeCts.Token).Forget();
        }

        protected async UniTask FadeWithTokenAsync(
            float targetAlpha,
            float duration,
            CancellationToken cancellationToken)
        {
            if (_canvasGroup == null) return;

            float clampedTarget = Mathf.Clamp01(targetAlpha);
            float startAlpha = _canvasGroup.alpha;

            if (duration <= 0f || Mathf.Approximately(startAlpha, clampedTarget))
            {
                _canvasGroup.alpha = clampedTarget;
                return;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += GetDeltaTime();
                float t = Mathf.Clamp01(elapsed / duration);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, clampedTarget, t);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
            }

            _canvasGroup.alpha = clampedTarget;
        }

        protected float GetDeltaTime()
        {
            return _ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
        }

        protected static void ResetTokenSource(ref CancellationTokenSource cts, CancellationToken? linkedToken = null)
        {
            CancelAndDispose(ref cts);

            cts = linkedToken.HasValue
                ? CancellationTokenSource.CreateLinkedTokenSource(linkedToken.Value)
                : new CancellationTokenSource();
        }

        protected static void CancelAndDispose(ref CancellationTokenSource cts)
        {
            if (cts == null) return;

            cts.Cancel();
            cts.Dispose();
            cts = null;
        }

        protected void CancelFillTokens()
        {
            CancelAndDispose(ref _fillCts);
            _isFilling = false;
        }

        protected void CancelFadeTokens()
        {
            CancelAndDispose(ref _fadeCts);
        }
    }
}