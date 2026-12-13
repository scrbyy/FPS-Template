using UnityEngine;
using scrbyy.FpsTemplate.Characters.Player.CameraSystem.Effects;

namespace scrbyy.FpsTemplate.Weapons.ViewModel
{
    public class GunHandRecoilPosition : PositionEffect
    {
        [Header("Recoil Settings per Shot")]
        [SerializeField] private Vector3 _recoilForce;
        [SerializeField] private Vector3 _recoilRandomness;

        [Header("Limits and Clamping")]
        [SerializeField] private Vector3 _minBounds;
        [SerializeField] private Vector3 _maxBounds;

        [Header("Return Speed and Snappiness")]
        [SerializeField, Min(0f)] private float _returnSpeed;
        [SerializeField, Min(0f)] private float _snappiness;

        [Header("Diminishing Dynamics")]
        [SerializeField, Range(0f, 1f)] private float _recoilDecreaseFactor;
        [SerializeField, Min(0f)] private float _minRecoilMultiplier;
        [SerializeField, Min(0f)] private float _resetTime;

        [Header("References")]
        [SerializeField] private Guns.Gun _gun;

        private Vector3 _initialPosition;
        private Vector3 _currentPosition;
        private Vector3 _targetPosition;

        private int _shotCount;
        private float _lastShotTime;

        private void Awake()
        {
            _initialPosition = Vector3.zero;
            _currentPosition = _initialPosition;
            _targetPosition = _initialPosition;
        }

        private void Update()
        {
            if (Time.time - _lastShotTime > _resetTime)
            {
                _shotCount = 0;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
                return;

            float returnT = 1f - Mathf.Exp(-_returnSpeed * dt);
            float snapT = 1f - Mathf.Exp(-_snappiness * dt);

            _targetPosition = Vector3.Lerp(_targetPosition, _initialPosition, returnT);
            _currentPosition = Vector3.Lerp(_currentPosition, _targetPosition, snapT);
        }

        public void FireRecoil()
        {
            _lastShotTime = Time.time;

            float decrease = Mathf.Clamp01(_recoilDecreaseFactor);
            float minMult = Mathf.Max(0f, _minRecoilMultiplier);
            float currentMultiplier = Mathf.Max(Mathf.Pow(decrease, _shotCount), minMult);

            Vector3 randomOffset = new Vector3(
                Random.Range(-_recoilRandomness.x, _recoilRandomness.x),
                Random.Range(-_recoilRandomness.y, _recoilRandomness.y),
                Random.Range(-_recoilRandomness.z, _recoilRandomness.z)
            );

            Vector3 finalRecoil = (_recoilForce + randomOffset) * currentMultiplier;

            _targetPosition += finalRecoil;

            Vector3 minAllowed = _initialPosition + _minBounds;
            Vector3 maxAllowed = _initialPosition + _maxBounds;

            _targetPosition.x = Mathf.Clamp(_targetPosition.x, minAllowed.x, maxAllowed.x);
            _targetPosition.y = Mathf.Clamp(_targetPosition.y, minAllowed.y, maxAllowed.y);
            _targetPosition.z = Mathf.Clamp(_targetPosition.z, minAllowed.z, maxAllowed.z);

            _shotCount++;
        }

        private void OnEnable()
        {
            if (_gun != null)
                _gun.OnAttack += FireRecoil;
        }

        private void OnDisable()
        {
            if (_gun != null)
                _gun.OnAttack -= FireRecoil;
        }

        public override Vector3 GetLocalOffset()
        {
            return _currentPosition - _initialPosition;
        }
    }
}