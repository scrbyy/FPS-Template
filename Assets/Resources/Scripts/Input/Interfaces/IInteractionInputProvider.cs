using System;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IInteractionInputProvider
    {
        event Action OnInteractStarted;
    }
}