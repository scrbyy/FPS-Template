using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface ILoadoutInputProvider
    {
        event Action OnNextWeaponSelected;
        event Action OnPreviousWeaponSelected;
    }
}