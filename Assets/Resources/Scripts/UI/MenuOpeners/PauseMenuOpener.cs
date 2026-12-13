using Zenject;
using UnityEngine;
using scrbyy.FpsTemplate.GameCycle;
using scrbyy.FpsTemplate.InputSystem.Interfaces;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class PauseMenuOpener : MenuOpener
    {
        [SerializeField] protected GameObject _hud;
        [Inject] private GameFSM _gameFSM;
        [Inject] private Pauser _pauser;
        [Inject] private IUIMenuProvider _uiMenuProvider;

        public override void OpenMenu()
        {
            base.OpenMenu();
            _hud.SetActive(false);
            _pauser.Pause();
        }

        public override void CloseMenu()
        {
            base.CloseMenu();
            _hud.SetActive(true);
            _pauser.Unpause();
        }

        public override void ToggleMenu()
        {
            if (_gameFSM.CurrentState is PauseState)
            {
                CloseMenu();        
            }
            else
            {
                OpenMenu();
            }
        }

        protected override void Subscribe()
        {
            _uiMenuProvider.OnPauseMenuToggled += ToggleMenu;
        }

        protected override void Unsubscribe()
        {
            _uiMenuProvider.OnPauseMenuToggled -= ToggleMenu;
        }
    }
}