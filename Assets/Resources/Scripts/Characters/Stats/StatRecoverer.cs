using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class StatRecoverer
    {
        private CancellationToken _ownerCancellationToken;
        private Func<float> _getCurrentValue;
        private Func<float> _getMaxValue;
        private Action<float> _increaseDeltaAction;
        private Action _onRecoveryCompleted;

        private float _recoveryCooldown;
        private float _recoverySpeed;
        private float _cooldownTimer;

        private CancellationTokenSource _recoveryCts;
        private bool _isRecovering;

        public bool IsRecovering => _isRecovering;

        public void Initialize(
            CancellationToken ownerCancellationToken,
            float recoveryCooldown,
            float recoverySpeed,
            Func<float> getCurrentValue,
            Func<float> getMaxValue,
            Action<float> increaseDeltaAction,
            Action onRecoveryCompleted = null)
        {
            _ownerCancellationToken = ownerCancellationToken;
            _recoveryCooldown = Mathf.Max(0f, recoveryCooldown);
            _recoverySpeed = Mathf.Max(0f, recoverySpeed);
            _getCurrentValue = getCurrentValue ?? throw new ArgumentNullException(nameof(getCurrentValue));
            _getMaxValue = getMaxValue ?? throw new ArgumentNullException(nameof(getMaxValue));
            _increaseDeltaAction = increaseDeltaAction ?? throw new ArgumentNullException(nameof(increaseDeltaAction));
            _onRecoveryCompleted = onRecoveryCompleted;
        }

        public void Deinitialize()
        {
            _isRecovering = false;
            _cooldownTimer = 0f;
            CancelAndDisposeRecoveryCts();
        }

        public void TriggerCooldownAndStart()
        {
            if (_getCurrentValue == null || _getMaxValue == null || _increaseDeltaAction == null) return;

            _cooldownTimer = _recoveryCooldown;

            if (!_isRecovering)
            {
                StartRecovery();
            }
        }

        public void StartRecovery()
        {
            if (_getCurrentValue == null || _getMaxValue == null || _increaseDeltaAction == null) return;

            CancelAndDisposeRecoveryCts();

            _recoveryCts = _ownerCancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(_ownerCancellationToken)
                : new CancellationTokenSource();

            _isRecovering = true;
            RecoveryAsync(_recoveryCts.Token).Forget();
        }

        private async UniTaskVoid RecoveryAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (_cooldownTimer > 0f)
                {
                    var canceled = await UniTask.Yield(
                        PlayerLoopTiming.Update,
                        cancellationToken: cancellationToken
                    ).SuppressCancellationThrow();

                    if (canceled) return;

                    _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
                }

                while (_getCurrentValue() < _getMaxValue())
                {
                    if (_cooldownTimer > 0f)
                    {
                        var canceled = await UniTask.Yield(
                            PlayerLoopTiming.Update,
                            cancellationToken: cancellationToken
                        ).SuppressCancellationThrow();

                        if (canceled) return;

                        _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
                        continue;
                    }

                    float currentValue = _getCurrentValue();
                    float maxValue = _getMaxValue();
                    float nextValue = Mathf.MoveTowards(currentValue, maxValue, _recoverySpeed * Time.deltaTime);
                    float delta = nextValue - currentValue;

                    if (delta > 0f)
                    {
                        _increaseDeltaAction(delta);
                    }

                    var yieldCanceled = await UniTask.Yield(
                        PlayerLoopTiming.Update,
                        cancellationToken: cancellationToken
                    ).SuppressCancellationThrow();

                    if (yieldCanceled) return;
                }

                _onRecoveryCompleted?.Invoke();
            }
            finally
            {
                _isRecovering = false;
            }
        }

        private void CancelAndDisposeRecoveryCts()
        {
            if (_recoveryCts == null) return;

            _recoveryCts.Cancel();
            _recoveryCts.Dispose();
            _recoveryCts = null;
        }
    }
}