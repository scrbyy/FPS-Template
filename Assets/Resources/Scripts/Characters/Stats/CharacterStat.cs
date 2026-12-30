using System;
using UnityEngine;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public abstract class CharacterStat : MonoBehaviour
    {
        public event Action<float> ValueChanged;
        public event Action ValueExhausted;

        public float MaxValue => _maxValue;
        public float CurrentValue => _currentValue;

        [Header("Main")]
        [SerializeField] protected float _currentValue;
        [SerializeField] protected float _maxValue;

        private bool _isEmpty = false;

        protected virtual void IncreaseValue(float increasingValue)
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
                ValueChanged?.Invoke(_currentValue);
            }
        }

        protected virtual void DecreaseValue(float decreasingValue)
        {
            if (_isEmpty) return;

            if (decreasingValue > 0)
            {
                if (_currentValue > decreasingValue)
                {
                    _currentValue -= decreasingValue;
                    ValueChanged?.Invoke(_currentValue);
                }
                else
                {
                    _currentValue = 0;
                    ValueChanged?.Invoke(_currentValue);
                    HandleEmptyValue();
                }
            }
        }

        protected void NotifyValueChanged(float value)
        {
            ValueChanged?.Invoke(value);
        }

        protected virtual void HandleEmptyValue()
        {
            _isEmpty = true;
            ValueExhausted?.Invoke();
        }
    }
}