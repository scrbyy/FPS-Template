using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.InputSystem.Interfaces;
using scrbyy.FpsTemplate.Characters.Player.CameraSystem.Effects;

namespace scrbyy.FpsTemplate.Characters.Player.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    public class CameraLook : RotationEffect
    {
        [Header("Sensitivity")]
        [SerializeField, Range(0.01f, 1f)] private float _sensitivity;

        [Header("Clamping")]
        [SerializeField] private float _maxViewAngle;
        [SerializeField] private float _minViewAngle;

        [Header("References")]
        [SerializeField] private Transform _headTransform;
        [SerializeField] private Transform _playerTransform;
        [Inject] private ILookInputProvider _inputProvider;

        private float _yRotation;
        private float _xRotation;

        public override Quaternion GetLocalRotationOffset()
        {
            return Quaternion.Euler(_yRotation, 0, _headTransform.localEulerAngles.z);
        }

        private void Update()
        {
            Vector2 rawInput = _inputProvider.LookInput;

            float lookInputX = rawInput.x * _sensitivity;
            float lookInputY = rawInput.y * _sensitivity;

            _xRotation += lookInputX;
            _playerTransform.localRotation = Quaternion.Euler(0, _xRotation, 0);

            _yRotation -= lookInputY;
            _yRotation = Mathf.Clamp(_yRotation, _minViewAngle, _maxViewAngle);
        }
    }
}