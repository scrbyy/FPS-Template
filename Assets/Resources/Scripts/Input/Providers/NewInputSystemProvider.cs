using System;
using UnityEngine;
using UnityEngine.InputSystem;

using scrbyy.FpsTemplate.InputSystem.Interfaces;
using Zenject;

namespace scrbyy.FpsTemplate.InputSystem
{
    public class NewInputSystemProvider : MonoBehaviour, IWeaponInputProvider, IMovementInputProvider, 
        ILookInputProvider, ILoadoutInputProvider, IInteractionInputProvider, IUIMenuProvider
    {
        public Vector2 MoveInput => _inputActions?.Player.Move.ReadValue<Vector2>() ?? Vector2.zero;

        public Vector2 LookInput => _inputActions?.Player.Look.ReadValue<Vector2>() ?? Vector2.zero;

        public event Action OnAttackReleased;
        public event Action OnAttackStarted;
        public event Action OnReloadStarted;

        public event Action OnJumpStarted;
        public event Action OnRunStarted;
        public event Action OnRunReleased;
        public event Action OnDashStarted;

        public event Action OnNextWeaponSelected;
        public event Action OnPreviousWeaponSelected;

        public event Action OnInteractStarted;

        public event Action OnDebugMenuToggled;
        public event Action OnPauseMenuToggled;

        [Inject] private InputActionsAsset _inputActions;

        private void Awake()
        {
            _inputActions.Player.Jump.performed += OnJump;
            _inputActions.Player.Interact.performed += OnInteract;
            _inputActions.Player.Reload.performed += OnReload;
            _inputActions.Player.NextWeapon.performed += OnNextWeapon;
            _inputActions.Player.PreviousWeapon.performed += OnPreviousWeapon;

            _inputActions.Player.Run.started += OnRunStart;
            _inputActions.Player.Run.canceled += OnRunCancel;

            _inputActions.Player.Dash.started += OnDashStart;

            _inputActions.Player.Attack.started += OnShootStart;
            _inputActions.Player.Attack.canceled += OnShootCancel;

            _inputActions.Player.ToggleDebug.performed += OnDebugMenu;
            _inputActions.Player.TogglePause.performed += OnPauseMenu;
            _inputActions.UI.TogglePause.performed += OnPauseMenu;
        }

        private void OnDestroy()
        {
            _inputActions.Player.Jump.performed -= OnJump;
            _inputActions.Player.Interact.performed -= OnInteract;
            _inputActions.Player.Reload.performed -= OnReload;
            _inputActions.Player.NextWeapon.performed -= OnNextWeapon;
            _inputActions.Player.PreviousWeapon.performed -= OnPreviousWeapon;

            _inputActions.Player.Run.started -= OnRunStart;
            _inputActions.Player.Run.canceled -= OnRunCancel;

            _inputActions.Player.Dash.started -= OnDashStart;

            _inputActions.Player.Attack.started -= OnShootStart;
            _inputActions.Player.Attack.canceled -= OnShootCancel;

            _inputActions.Player.ToggleDebug.performed -= OnDebugMenu;
            _inputActions.Player.TogglePause.performed -= OnPauseMenu;
            _inputActions.UI.TogglePause.performed -= OnPauseMenu;
        }

        private void OnJump(InputAction.CallbackContext ctx) => OnJumpStarted?.Invoke();

        private void OnInteract(InputAction.CallbackContext ctx) => OnInteractStarted?.Invoke();

        private void OnReload(InputAction.CallbackContext ctx) => OnReloadStarted?.Invoke();

        private void OnNextWeapon(InputAction.CallbackContext ctx) => OnNextWeaponSelected?.Invoke();

        private void OnPreviousWeapon(InputAction.CallbackContext ctx) => OnPreviousWeaponSelected?.Invoke();

        private void OnRunStart(InputAction.CallbackContext ctx) => OnRunStarted?.Invoke();

        private void OnRunCancel(InputAction.CallbackContext ctx) => OnRunReleased?.Invoke();

        private void OnDashStart(InputAction.CallbackContext ctx) => OnDashStarted?.Invoke();

        private void OnShootStart(InputAction.CallbackContext ctx) => OnAttackStarted?.Invoke();

        private void OnShootCancel(InputAction.CallbackContext ctx) => OnAttackReleased?.Invoke();

        private void OnDebugMenu(InputAction.CallbackContext ctx) => OnDebugMenuToggled?.Invoke();

        private void OnPauseMenu(InputAction.CallbackContext ctx) => OnPauseMenuToggled?.Invoke();
    }
}