using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.InputSystem.Interfaces;
using scrbyy.FpsTemplate.Characters.Player.Movement;
using scrbyy.FpsTemplate.Characters.Player.Movement.Collisions.GroundChecker;

namespace scrbyy.FpsTemplate.Characters.Player.CameraSystem.Effects
{
    [RequireComponent(typeof(PositionEffectHandler))]
    public class BobbingEffect : PositionEffect
    {
        [Header("Amplitude & Shape")]
        [SerializeField] private float _verticalBob;
        [SerializeField] private float _horizontalBob;
        [SerializeField] private float _bobScaleBySpeed;
        [SerializeField] private float _minBobScale;
        [SerializeField] private float _maxBobScale;
        [SerializeField] private AnimationCurve _stepShapeCurve;

        [Header("Step Rhythm")]
        [SerializeField] private float _baseStepFrequency;
        [SerializeField] private float _speedStepFrequency;

        [Header("Thresholds & Smoothing")]
        [SerializeField] private float _fadeOutTime;

        [Header("Dependencies")]
        [SerializeField] private CharacterEngine _characterEngine;

        [Inject] private IGroundChecker _groundChecker;
        [Inject] private IMovementInputProvider _inputProvider;

        private float _stepCycleProgress;
        private Vector3 _currentOffset;
        private Vector3 _targetOffset;
        private Vector3 _fadeVelocity;

        private const float HalfCycleMultiplier = 0.5f;
        private const float CurveNormalizationOffset = 0.5f;
        private const float CurveNormalizationScale = 2f;
        private const float MinSmoothTime = 0.0001f;

        public override Vector3 GetLocalOffset() => _currentOffset;

        private void LateUpdate()
        {
            bool canBob = !_characterEngine.IsImpulseActive
                          && _characterEngine.IsMoving()
                          && _groundChecker.IsGrounded;

            if (canBob)
            {
                Vector3 velocity = _characterEngine.Velocity;
                float horizontalSpeed = new Vector3(velocity.x, 0f, velocity.z).magnitude;

                float stepFrequency = _baseStepFrequency + (Mathf.Sqrt(horizontalSpeed) * _speedStepFrequency);
                _stepCycleProgress += Time.deltaTime * stepFrequency;

                _targetOffset = CalculateTargetOffset(horizontalSpeed);
            }
            else
            {
                _targetOffset = Vector3.zero;
                _stepCycleProgress = 0f;
            }

            float smoothTime = Mathf.Max(MinSmoothTime, _fadeOutTime);
            _currentOffset = Vector3.SmoothDamp(
                _currentOffset,
                _targetOffset,
                ref _fadeVelocity,
                smoothTime
            );
        }

        private Vector3 CalculateTargetOffset(float speed)
        {
            float waveX = Mathf.Sin(_stepCycleProgress * HalfCycleMultiplier);
            float waveY = Mathf.Sin(speed > 0f ? _stepCycleProgress : 0f);

            float normalizedCurveX = _stepShapeCurve.Evaluate((waveX + 1f) * CurveNormalizationOffset) * CurveNormalizationScale - 1f;
            float normalizedCurveY = _stepShapeCurve.Evaluate((waveY + 1f) * CurveNormalizationOffset) * CurveNormalizationScale - 1f;

            float bobScale = Mathf.Clamp(speed * _bobScaleBySpeed, _minBobScale, _maxBobScale);

            return new Vector3(
                normalizedCurveX * _horizontalBob * bobScale,
                normalizedCurveY * _verticalBob * bobScale,
                0f
            );
        }
    }
}