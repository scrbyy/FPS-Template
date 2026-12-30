using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface ILoadoutInputProvider
    {
        event Action NextWeaponSelected;
        event Action PreviousWeaponSelected;
    }
}