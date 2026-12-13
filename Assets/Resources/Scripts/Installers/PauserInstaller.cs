using scrbyy.FpsTemplate.GameCycle;
using Zenject;

namespace scrbyy.FpsTemplate.Installers
{
    public class PauserInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<Pauser>().AsSingle();
        }
    }
}
