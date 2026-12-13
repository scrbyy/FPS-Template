using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IWeaponInputProvider
    {
        public event Action OnAttackReleased;
        public event Action OnAttackStarted;

        public event Action OnReloadStarted;
    }
}