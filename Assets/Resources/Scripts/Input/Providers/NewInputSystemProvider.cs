using System;
using Zenject;
using UnityEngine;
using UnityEngine.InputSystem;

using scrbyy.FpsTemplate.InputSystem.Interfaces;

namespace scrbyy.FpsTemplate.InputSystem
{
    public class NewInputSystemProvider : MonoBehaviour, IWeaponInputProvider, IMovementInputProvider, 
        ILookInputProvider, ILoadoutInputProvider, IInteractionInputProvider, IUIMenuProvider
    {
        public Vector2 MoveInput => _inputActions?.Player.Move.ReadValue<Vector2>() ?? Vector2.zero;

        public Vector2 LookInput => _inputActions?.Player.Look.ReadValue<Vector2>() ?? Vector2.zero;

        public event Action AttackReleased;
        public event Action AttackStarted;
        public event Action ReloadStarted;

        public event Action JumpStarted;
        public event Action RunStarted;
        public event Action RunReleased;
        public event Action DashStarted;

        public event Action NextWeaponSelected;
        public event Action PreviousWeaponSelected;

        public event Action InteractStarted;

        public event Action DebugMenuToggled;
        public event Action PauseMenuToggled;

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

        private void OnJump(InputAction.CallbackContext ctx) => JumpStarted?.Invoke();

        private void OnInteract(InputAction.CallbackContext ctx) => InteractStarted?.Invoke();

        private void OnReload(InputAction.CallbackContext ctx) => ReloadStarted?.Invoke();

        private void OnNextWeapon(InputAction.CallbackContext ctx) => NextWeaponSelected?.Invoke();

        private void OnPreviousWeapon(InputAction.CallbackContext ctx) => PreviousWeaponSelected?.Invoke();

        private void OnRunStart(InputAction.CallbackContext ctx) => RunStarted?.Invoke();

        private void OnRunCancel(InputAction.CallbackContext ctx) => RunReleased?.Invoke();

        private void OnDashStart(InputAction.CallbackContext ctx) => DashStarted?.Invoke();

        private void OnShootStart(InputAction.CallbackContext ctx) => AttackStarted?.Invoke();

        private void OnShootCancel(InputAction.CallbackContext ctx) => AttackReleased?.Invoke();

        private void OnDebugMenu(InputAction.CallbackContext ctx) => DebugMenuToggled?.Invoke();

        private void OnPauseMenu(InputAction.CallbackContext ctx) => PauseMenuToggled?.Invoke();
    }
}