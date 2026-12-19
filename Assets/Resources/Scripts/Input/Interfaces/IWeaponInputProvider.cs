using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IWeaponInputProvider
    {
        event Action OnAttackReleased;
        event Action OnAttackStarted;

        event Action OnReloadStarted;
    }
}