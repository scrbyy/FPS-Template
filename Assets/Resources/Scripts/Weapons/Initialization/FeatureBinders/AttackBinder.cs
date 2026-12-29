using scrbyy.FpsTemplate.InputSystem.Interfaces;

namespace scrbyy.FpsTemplate.Weapons.Initialization
{
    public class AttackBinder : IFeatureBinder
    {
        private readonly IWeaponInputProvider _inputProvider;
        public AttackBinder(IWeaponInputProvider inputProvider) => _inputProvider = inputProvider;

        public void Subscribe(Weapon weapon)
        {
            _inputProvider.OnAttackStarted += weapon.Attack;
            _inputProvider.OnAttackReleased += weapon.StopAttack;
        }

        public void Unsubscribe(Weapon weapon)
        {
            _inputProvider.OnAttackStarted -= weapon.Attack;
            _inputProvider.OnAttackReleased -= weapon.StopAttack;
        }
    }
}