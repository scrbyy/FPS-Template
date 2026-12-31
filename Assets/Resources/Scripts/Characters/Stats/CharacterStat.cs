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

        [SerializeField] protected float _startValue;
        [SerializeField] protected float _maxValue;
        [SerializeField] protected float _currentValue;

        protected bool _isExhausted;

        public abstract void Add(float value);
        public abstract void Spend(float value);

        protected virtual void Awake()
        {
            _currentValue = Mathf.Clamp(_startValue, 0f, _maxValue);
        }

        protected virtual void IncreaseValue(float increasingValue)
        {
            if (increasingValue <= 0f) return;

            ApplyValueDelta(increasingValue);
        }

        protected virtual void DecreaseValue(float decreasingValue)
        {
            if (_isExhausted || decreasingValue <= 0f) return;

            float previous = _currentValue;
            ApplyValueDelta(-decreasingValue);

            if (previous > 0f && _currentValue <= 0f)
            {
                HandleEmptyValue();
            }
        }

        protected void SetCurrentValueClamped(float newValue)
        {
            float clamped = Mathf.Clamp(newValue, 0f, _maxValue);
            if (Mathf.Approximately(clamped, _currentValue)) return;

            _currentValue = clamped;
            NotifyValueChanged(_currentValue);
        }

        protected void NotifyValueChanged(float value)
        {
            ValueChanged?.Invoke(value);
        }

        protected virtual void HandleEmptyValue()
        {
            _isExhausted = true;
            ValueExhausted?.Invoke();
        }

        private void ApplyValueDelta(float delta)
        {
            float clamped = Mathf.Clamp(_currentValue + delta, 0f, _maxValue);
            if (Mathf.Approximately(clamped, _currentValue)) return;

            _currentValue = clamped;

            if (_currentValue > 0f)
            {
                _isExhausted = false;
            }

            NotifyValueChanged(_currentValue);
        }
    }
}