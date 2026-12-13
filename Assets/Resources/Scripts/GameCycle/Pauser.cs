using scrbyy.FpsTemplate.InputSystem;
using Zenject;

namespace scrbyy.FpsTemplate.GameCycle
{
    public class Pauser
    {
        [Inject] private GameFSM _gameFSM;
        [Inject] private ActionMapChanger _actionMapChanger;

        public void Pause()
        {
            _gameFSM.SetState<PauseState>();
            _actionMapChanger.SetUIActionMap();
        }

        public void Unpause()
        {
            _gameFSM.SetState<GameplayState>();
            _actionMapChanger.SetPlayerActionMap();
        }
    }
}
