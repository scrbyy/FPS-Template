using scrbyy.FpsTemplate.Weapons.AttackMethods;
using scrbyy.FpsTemplate.Weapons.Data.Interfaces;
using scrbyy.FpsTemplate.Weapons.Hit;
using System;
using UnityEngine;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public class GunAttackExecuter : WeaponAttackExecuter
    {
        private readonly IDistanceAttackData _distanceAttackData;

        public GunAttackExecuter(
            IDistanceAttackData distanceAttackData,
            AttackMethodFactory attackMethodFactory,
            AttackMethodData attackMethodData,
            Transform origin,   
            IAttackData attackData) : base(attackMethodFactory, attackMethodData, origin, attackData)
        {
            _distanceAttackData = distanceAttackData;
        }

        protected override float CalculateDamage(HitData hitData)
        {
            if (_distanceAttackData == null || _distanceAttackData.DamageDecreasingStep <= 0)
                return _attackData.Damage;

            float damageExponent = hitData.Distance / _distanceAttackData.DamageDecreasingStep;
            return _attackData.Damage * Mathf.Pow(_distanceAttackData.DistanceDamageMultiplier, damageExponent);
        }
    }
}