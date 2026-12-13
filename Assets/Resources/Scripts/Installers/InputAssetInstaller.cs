using scrbyy.FpsTemplate.InputSystem;
using Zenject;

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