using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.GameCycle;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class DeathMenuOpener : MenuOpener
    {
        [SerializeField] private GameObject _hud;

        [Inject] private GameFSM _gameFSM;
        
        public override void OpenMenu()
        {
            base.OpenMenu();
            _hud.SetActive(false);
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
            if (currentState is DeathState) OpenMenu();
        }
    }
}