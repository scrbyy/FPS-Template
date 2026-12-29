using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.GameCycle;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class PauseMenuOpener : MenuOpener
    {
        [SerializeField] protected GameObject _hud;
        [Inject] private GameFSM _gameFSM;

        private bool _isOpen;

        public override void OpenMenu()
        {
            if (_isOpen) return;
            _isOpen = true;

            base.OpenMenu();
            _hud.SetActive(false);
        }

        public override void CloseMenu()
        {
            if (!_isOpen) return;
            _isOpen = false;

            base.CloseMenu();
            _hud.SetActive(true);
        }

        protected override void Subscribe()
        {
            _gameFSM.OnStateChanged += HandleStateChanged;
        }

        protected override void Unsubscribe()
        {
            _gameFSM.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(IGameState currentState)
        {
            if (currentState is PauseState)
                OpenMenu();
            else
                CloseMenu();
        }
    }
}