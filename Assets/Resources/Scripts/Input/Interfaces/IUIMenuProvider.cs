using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IUIMenuProvider
    {
        event Action OnDebugMenuToggled;
        event Action OnPauseMenuToggled;
    }
}
