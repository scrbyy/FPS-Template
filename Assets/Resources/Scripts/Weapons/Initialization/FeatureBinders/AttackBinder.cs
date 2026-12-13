using scrbyy.FpsTemplate.InputSystem.Interfaces;
using scrbyy.FpsTemplate.Weapons.Data;

namespace scrbyy.FpsTemplate.Weapons.Initialization
{
    public class AttackBinder : IFeatureBinder
    {
        private readonly IWeaponInputProvider _inputProvider;
        public AttackBinder(IWeaponInputProvider inputProvider) => _inputProvider = inputProvider;

        public void Subscribe(Weapon weapon)
        {
            if (weapon.FireMode == FireMode.Automatic) _inputProvider.OnAttackStarted += weapon.Attack;
            else _inputProvider.OnAttackReleased += weapon.Attack;
            _inputProvider.OnAttackReleased += weapon.StopAttack;

        }

        public void Unsubscribe(Weapon weapon)
        {
            if (weapon.FireMode == FireMode.Automatic) _inputProvider.OnAttackStarted -= weapon.Attack;
            else _inputProvider.OnAttackReleased -= weapon.Attack;
            _inputProvider.OnAttackReleased -= weapon.StopAttack;
        }
    }
}