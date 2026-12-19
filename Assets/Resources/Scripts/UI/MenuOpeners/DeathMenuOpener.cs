using scrbyy.FpsTemplate.Characters.Stats;
using UnityEngine;

namespace scrbyy.FpsTemplate.UI.MenuOpeners
{
    public class DeathMenuOpener : MenuOpener
    {
        [SerializeField] private CharacterHealth _playerHealth;
        [SerializeField] private GameObject _hud;

        public override void OpenMenu()
        {
            base.OpenMenu();
            _hud.SetActive(false);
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