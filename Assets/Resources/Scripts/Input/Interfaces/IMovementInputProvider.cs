using System;
using UnityEngine;

namespace scrbyy.FpsTemplate.InputSystem.Interfaces
{
    public interface IMovementInputProvider
    {
        public Vector2 MoveInput { get; }

        public event Action OnJumpStarted;

        public event Action OnRunStarted;
        public event Action OnRunReleased;

        public event Action OnDashStarted;
    }
}