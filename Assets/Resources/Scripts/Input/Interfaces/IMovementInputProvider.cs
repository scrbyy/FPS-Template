using System;
using UnityEngine;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IMovementInputProvider
    {
        Vector2 MoveInput { get; }

        event Action JumpStarted;

        event Action RunStarted;
        event Action RunReleased;

        event Action DashStarted;
    }
}