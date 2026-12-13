using scrbyy.FpsTemplate.Weapons.AttackMethods;
using Zenject;

namespace scrbyy.FpsTemplate.Installers
{
    public class AttackMethodFactoryInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<AttackMethodFactory>().AsSingle();
        }
    }
}
