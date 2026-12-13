using scrbyy.FpsTemplate.Characters.Stats;
using scrbyy.FpsTemplate.GameCycle;
using UnityEngine;
using Zenject;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class DeathMenuOpener : MenuOpener
    {
        [SerializeField] private CharacterHealth _playerHealth;
        [SerializeField] private GameObject _hud;
        [Inject] private GameFSM _gameFSM;

        public override void OpenMenu()
        {
            base.OpenMenu();
            _hud.SetActive(false);
            _gameFSM.SetState<PauseState>();
        }

        protected override void Subscribe()
        {
            _playerHealth.OnValueExhausted += OpenMenu;
        }

        protected override void Unsubscribe()
        {
            _playerHealth.OnValueExhausted -= OpenMenu;
        }
    }
}