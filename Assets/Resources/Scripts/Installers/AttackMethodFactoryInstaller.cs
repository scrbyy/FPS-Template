using Zenject;
using scrbyy.FpsTemplate.GameCycle;

namespace scrbyy.FpsTemplate.Installers
{
    public class AttackMethodFactoryInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<Pauser>().AsSingle();
        }
    }
}