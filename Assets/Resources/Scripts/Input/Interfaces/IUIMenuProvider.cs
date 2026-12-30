using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IUIMenuProvider
    {
        event Action DebugMenuToggled;
        event Action PauseMenuToggled;
    }
}
