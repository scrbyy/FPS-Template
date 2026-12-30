using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.InputSystem;

namespace scrbyy.FpsTemplate.Installers
{
    public class MapChangerInstaller : MonoInstaller
    {
        [SerializeField] private ActionMapChanger _actionMapChanger;

        public override void InstallBindings()
        {
            Container.Bind<ActionMapChanger>().FromInstance(_actionMapChanger).AsSingle().NonLazy();
        }
    }
}