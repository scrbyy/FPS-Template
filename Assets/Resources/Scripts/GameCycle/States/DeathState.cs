using scrbyy.FpsTemplate.InputSystem;
using scrbyy.FpsTemplate.Services.UI;
using UnityEngine;
using Zenject;

namespace scrbyy.FpsTemplate.GameCycle
{
    public class DeathState : IGameState
    {
        [Inject] private ActionMapChanger _actionMapChanger;

        public void Enter()
        {
            CursorVisibility.Show();
            Time.timeScale = 0f;
            _actionMapChanger.ActivateUIActionMap();
        }

        public void Exit() { }
    }
}
