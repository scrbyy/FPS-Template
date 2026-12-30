using System;
using UnityEngine;

using scrbyy.FpsTemplate.Weapons.Hit;
using scrbyy.FpsTemplate.Weapons.AttackMethods;
using scrbyy.FpsTemplate.Weapons.Data.Interfaces;

namespace scrbyy.FpsTemplate.Weapons
{
    public class WeaponAttackExecuter
    {
        public event Action<HitData> Hitted;

        protected IAttackMethod _attackMethod;
        protected HitHandler _hitHandler;
        protected readonly IAttackData _attackData;

        public WeaponAttackExecuter(AttackMethodFactory attackMethodFactory, 
            AttackMethodData attackMethodData, 
            Transform origin, 
            IAttackData attackData)
        {
            _attackMethod = attackMethodFactory.Create(attackMethodData, origin);
            _attackData = attackData;
            _hitHandler = new HitHandler();
        }

        public virtual void ExecuteAttack()
        {
            HitData hitData = _attackMethod.Execute();

            if (hitData.IsHit)
            {
                Hitted?.Invoke(hitData);
                _hitHandler.HandleHit(hitData, CalculateDamage(hitData));
            }
        }

        protected virtual float CalculateDamage(HitData hitData) => _attackData.Damage;
    }
}
