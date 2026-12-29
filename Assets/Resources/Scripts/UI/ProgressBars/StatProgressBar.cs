using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using scrbyy.FpsTemplate.Characters.Stats;

namespace scrbyy.FpsTemplate.UI.ProgressBars
{
    public class StatProgressBar : UIProgressBar
    {
        [Header("Auto Hide")]
        [SerializeField] private bool _autoHide;
        [SerializeField] private float _hideCooldown;
        [SerializeField] private float _hideDuration;

        [Header("Stat Reference")]
        [SerializeField] private CharacterStat _characterStat;

        private float _targetProgress;
        private float _previousTargetProgress;
        private CancellationTokenSource _hideCts;

        protected override void Awake()
        {
            base.Awake();

            if (_characterStat != null)
            {
                _targetProgress = GetNormalizedStatValue(_characterStat.CurrentValue);
                _previousTargetProgress = _targetProgress;
                SetProgressImmediate(_targetProgress);
            }
        }

        private void OnEnable()
        {
            if (_characterStat != null)
            {
                _characterStat.OnValueChanged += SetValue;
            }
        }

        protected override void OnDisable()
        {
            if (_characterStat != null)
            {
                _characterStat.OnValueChanged -= SetValue;
            }

            CancelAndDispose(ref _hideCts);
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            CancelAndDispose(ref _hideCts);
            base.OnDestroy();
        }

        private void SetValue(float currentValue)
        {
            if (_characterStat == null) return;

            _targetProgress = GetNormalizedStatValue(currentValue);

            if (_autoHide)
            {
                ShowImmediate();

                if (!Mathf.Approximately(_targetProgress, _previousTargetProgress))
                {
                    RestartHideTimer();
                    _previousTargetProgress = _targetProgress;
                }
            }

            StartSmoothProgress(() => _targetProgress, this.GetCancellationTokenOnDestroy());
        }

        private float GetNormalizedStatValue(float currentValue)
        {
            if (_characterStat == null || Mathf.Approximately(_characterStat.MaxValue, 0f))
            {
                return 0f;
            }

            return Mathf.Clamp01(currentValue / _characterStat.MaxValue);
        }

        private void RestartHideTimer()
        {
            ResetTokenSource(ref _hideCts, this.GetCancellationTokenOnDestroy());
            HideAfterCooldownAsync(_hideCts.Token).Forget();
        }

        private async UniTaskVoid HideAfterCooldownAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (_hideCooldown > 0f)
                {
                    await UniTask.Delay(
                        TimeSpan.FromSeconds(_hideCooldown),
                        ignoreTimeScale: IgnoreTimeScale,
                        cancellationToken: cancellationToken
                    );
                }

                float duration = _hideDuration > 0f ? _hideDuration : DefaultHideDuration;
                await FadeWithTokenAsync(DefaultAlpha, duration, cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}