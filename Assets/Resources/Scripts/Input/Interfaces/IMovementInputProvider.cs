using System;
using UnityEngine;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IMovementInputProvider
    {
        Vector2 MoveInput { get; }

        event Action OnJumpStarted;

        event Action OnRunStarted;
        event Action OnRunReleased;

        event Action OnDashStarted;
    }
}