using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IWeaponInputProvider
    {
        event Action AttackReleased;
        event Action AttackStarted;

        event Action ReloadStarted;
    }
}