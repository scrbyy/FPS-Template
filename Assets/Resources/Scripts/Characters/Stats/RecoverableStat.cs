using UnityEngine;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class RecoverableStat : CharacterStat
    {
        [Header("Recovery Settings")]
        [SerializeField] protected bool _autoRecover;

        [Tooltip("Time in seconds before recovery starts after the stat has been spent")]
        [SerializeField, Min(0f)] protected float _recoveryCooldown;

        [Tooltip("Recovery speed in units per second")]
        [SerializeField, Min(0f)] protected float _recoverySpeed;

        protected readonly StatRecoverer _recoverer = new();

        protected override void Awake()
        {
            base.Awake();
            _recoverer.Initialize(
                ownerCancellationToken: destroyCancellationToken,
                recoveryCooldown: _recoveryCooldown,
                recoverySpeed: _recoverySpeed,
                getCurrentValue: () => CurrentValue,
                getMaxValue: () => MaxValue,
                increaseDeltaAction: delta => Add(delta),
                onRecoveryCompleted: () => _isExhausted = false
            );
        }

        public override void Add(float value)
        {
            if (value < 0f) return;
            IncreaseValue(value);
        }

        public override void Spend(float value)
        {
            if (value < 0f) return;
            DecreaseValue(value);
        }

        protected override void DecreaseValue(float decreasingValue)
        {
            base.DecreaseValue(decreasingValue);

            if (_autoRecover && decreasingValue > 0f)
            {
                _recoverer.TriggerCooldownAndStart();
            }
        }

        private void OnDestroy()
        {
            _recoverer.Deinitialize();
        }
    }
}
