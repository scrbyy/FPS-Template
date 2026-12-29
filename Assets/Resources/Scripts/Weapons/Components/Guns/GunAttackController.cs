using scrbyy.FpsTemplate.Weapons.Data.Interfaces;
using System;

namespace scrbyy.FpsTemplate.Weapons.Guns   
{
    public class GunAttackController : WeaponAttackController
    {
        private readonly Func<bool> _canShootPredicate;

        public GunAttackController(IAttackData attackData, Func<bool> canShootPredicate) : base(attackData)
        {
            _canShootPredicate = canShootPredicate;
        }

        protected override bool CanAttack()
        {
            return _canShootPredicate() == false;
        }
    }
}