using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class CharacterStamina : CharacterStat
    {
        [Header("Recovery Settings")]
        [SerializeField] private bool _autoRecover;

        [Space]
        [SerializeField] private float _recoveryCooldown;
        [SerializeField] private float _recoverySpeed;

        private CancellationTokenSource _recoveryCts;
        private float _cooldownTimer;
        private bool _isRecovering;
        private bool _isExhausted;

        public void Spend(float amount)
        {
            DecreaseValue(amount);
        }

        public bool IsEnoughStamina(float amount)
        {
            return !_isExhausted && _currentValue >= amount;
        }

        protected override void DecreaseValue(float reducingValue)
        {
            if (_isExhausted) return;

            if (reducingValue > 0)
            {
                _currentValue = Mathf.Max(_currentValue - reducingValue, 0);
                NotifyValueChanged(_currentValue);

                if (_currentValue <= 0)
                    _isExhausted = true;

                if (!_autoRecover) return;

                _cooldownTimer = _recoveryCooldown;

                if (!_isRecovering)
                {
                    StartRecovery();
                }
            }
        }

        private void StartRecovery()
        {
            CancelAndDisposeRecoveryCts();
            _recoveryCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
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

                    _cooldownTimer -= Time.deltaTime;
                }

                while (_currentValue < MaxValue)
                {
                    if (_cooldownTimer > 0f)
                    {
                        var canceled = await UniTask.Yield(
                            PlayerLoopTiming.Update,
                            cancellationToken: cancellationToken
                        ).SuppressCancellationThrow();

                        if (canceled) return;

                        _cooldownTimer -= Time.deltaTime;
                        continue;
                    }

                    _currentValue = Mathf.MoveTowards(_currentValue, MaxValue, _recoverySpeed * Time.deltaTime);
                    NotifyValueChanged(_currentValue);

                    var yieldCanceled = await UniTask.Yield(
                        PlayerLoopTiming.Update,
                        cancellationToken: cancellationToken
                    ).SuppressCancellationThrow();

                    if (yieldCanceled) return;
                }

                _isExhausted = false;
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

        private void OnDestroy()
        {
            _isRecovering = false;
            CancelAndDisposeRecoveryCts();
        }
    }
}