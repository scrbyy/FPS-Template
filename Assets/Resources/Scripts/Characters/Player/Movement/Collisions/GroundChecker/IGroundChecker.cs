using System;

namespace scrbyy.FpsTemplate.Characters.Player.Movement.Collisions.GroundChecker
{
    public interface IGroundChecker
    {
        event Action Grounded;

        bool IsGrounded { get; }
    }
}