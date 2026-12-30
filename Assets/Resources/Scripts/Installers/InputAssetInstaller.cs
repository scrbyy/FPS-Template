using Zenject;

using scrbyy.FpsTemplate.InputSystem;

namespace scrbyy.FpsTemplate.Installers
{
    public class InputAssetInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<InputActionsAsset>().AsSingle().NonLazy();
        }
    }
}