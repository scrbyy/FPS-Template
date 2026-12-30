using UnityEngine;

using scrbyy.FpsTemplate.Weapons.Guns;
using scrbyy.FpsTemplate.Characters.Player.CameraSystem.Effects;

namespace scrbyy.FpsTemplate.Weapons.ViewModel
{
    public class GunHandRecoilRotation : RotationEffect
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
        [SerializeField] private Gun _gun;

        private Vector3 _initialRotation;
        private Vector3 _currentRotation;
        private Vector3 _targetRotation;

        private int _shotCount;
        private float _lastShotTime;

        private void Awake()
        {
            _initialRotation = Vector3.zero;
            _currentRotation = _initialRotation;
            _targetRotation = _initialRotation;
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

            _targetRotation = Vector3.Lerp(_targetRotation, _initialRotation, returnT);
            _currentRotation = Vector3.Lerp(_currentRotation, _targetRotation, snapT);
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

            _targetRotation += finalRecoil;

            Vector3 minAllowed = _initialRotation + _minBounds;
            Vector3 maxAllowed = _initialRotation + _maxBounds;

            _targetRotation.x = Mathf.Clamp(_targetRotation.x, minAllowed.x, maxAllowed.x);
            _targetRotation.y = Mathf.Clamp(_targetRotation.y, minAllowed.y, maxAllowed.y);
            _targetRotation.z = Mathf.Clamp(_targetRotation.z, minAllowed.z, maxAllowed.z);

            _shotCount++;
        }

        private void OnEnable()
        {
            if (_gun != null)
                _gun.Attacked += FireRecoil;
        }

        private void OnDisable()
        {
            if (_gun != null)
                _gun.Attacked -= FireRecoil;
        }

        public override Quaternion GetLocalRotationOffset()
        {
            return Quaternion.Euler(_currentRotation - _initialRotation);
        }
    }
}