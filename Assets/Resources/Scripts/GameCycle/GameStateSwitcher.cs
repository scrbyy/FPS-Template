using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.UI.Buttons;
using scrbyy.FpsTemplate.Characters.Stats;
using scrbyy.FpsTemplate.InputSystem.Interfaces;

namespace scrbyy.FpsTemplate.GameCycle
{
    public class GameStateSwitcher : MonoBehaviour
    {
        [SerializeField] private CharacterHealth _playerHealth;
        [SerializeField] private UIButton _unpauseButton;

        [Inject] private IUIMenuProvider _uiMenuProvider;
        [Inject] private GameFSM _gameFSM;

        private void TogglePauseState()
        {
            if (_gameFSM.CurrentState is DeathState)
                return;

            if (_gameFSM.CurrentState is PauseState)
                _gameFSM.SetState<GameplayState>();
            else if (_gameFSM.CurrentState is GameplayState)
                _gameFSM.SetState<PauseState>();
        }

        private void OnPlayerDeath()
        {
            _gameFSM.SetState<DeathState>();
        }

        private void OnEnable()
        {
            _uiMenuProvider.OnPauseMenuToggled += TogglePauseState;
            _playerHealth.OnValueExhausted += OnPlayerDeath;
            _unpauseButton.OnButtonClickedEvent += TogglePauseState;
        }

        private void OnDisable()
        {
            _uiMenuProvider.OnPauseMenuToggled -= TogglePauseState;
            _playerHealth.OnValueExhausted -= OnPlayerDeath;
            _unpauseButton.OnButtonClickedEvent -= TogglePauseState;
        }
    }
}