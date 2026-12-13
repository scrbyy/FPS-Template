using scrbyy.FpsTemplate.GameCycle;
using Zenject;

namespace Assets.Resources.Scripts.Installers
{
    public class PauserInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<Pauser>().AsSingle();
        }
    }
}
