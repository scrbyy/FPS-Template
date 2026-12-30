using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.GameCycle;

namespace scrbyy.FpsTemplate.Installers
{
    public class GameStateSwitcherInstaller : MonoInstaller
    {
        [SerializeField] private GameStateSwitcher _gameStateSwitcher;

        public override void InstallBindings()
        {
            Container.Bind<GameStateSwitcher>().FromInstance(_gameStateSwitcher).AsSingle();
        }
    }
}