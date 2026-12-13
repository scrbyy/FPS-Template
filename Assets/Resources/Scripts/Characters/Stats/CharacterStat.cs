using scrbyy.FpsTemplate.GameCycle;
using UnityEngine;
using Zenject;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public abstract class CharacterStat : MonoBehaviour
    {
        public event System.Action<float> OnValueChanged;
        public event System.Action OnValueExhausted;

        public float MaxValue => _maxValue;
        public float CurrentValue => _currentValue;

        [Header("Main")]
        [SerializeField] protected float _currentValue;
        [SerializeField] protected float _maxValue;

        [Inject] private Pauser _pauser;

        private bool _isDead = false;

        public virtual void Increase(float increasingValue)
        {
            if (increasingValue > 0)
            {
                if (_currentValue + increasingValue > _maxValue)
                {
                    _currentValue = _maxValue;
                }
                else
                {
                    _currentValue += increasingValue;
                }
                OnValueChanged?.Invoke(_currentValue);
            }
        }

        public virtual void Decrease(float decreasingValue)
        {
            if (_isDead) return;

            if (decreasingValue > 0)
            {
                if (_currentValue > decreasingValue)
                {
                    _currentValue -= decreasingValue;
                    OnValueChanged?.Invoke(_currentValue);
                }
                else
                {
                    _currentValue = 0;
                    OnValueChanged?.Invoke(_currentValue);
                    HandleEmptyValue();
                }
            }
        }

        protected void NotifyValueChanged(float value)
        {
            OnValueChanged?.Invoke(value);
        }

        protected virtual void HandleEmptyValue()
        {
            _isDead = true;
            OnValueExhausted?.Invoke();
            _pauser.Pause();
        }
    }
}