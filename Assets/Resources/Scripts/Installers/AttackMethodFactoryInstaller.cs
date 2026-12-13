using scrbyy.FpsTemplate.Weapons.AttackMethods;
using Zenject;

namespace Assets.Resources.Scripts.Installers
{
    public class AttackMethodFactoryInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<AttackMethodFactory>().AsSingle();
        }
    }
}
