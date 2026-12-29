using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.Characters.Stats;
using scrbyy.FpsTemplate.Weapons.AttackMethods;
using scrbyy.FpsTemplate.Weapons.Guns;

namespace scrbyy.FpsTemplate.Weapons.Knifes
{
    public class Knife : Weapon
    {
        [SerializeField] private CharacterStamina _characterStamina;

        [Inject] private AttackMethodFactory _attackMethodFactory;

        private KnifeData _knifeData => _data as KnifeData;

        public override void Initialize()
        {
            base.Initialize();

            _attackController = new WeaponAttackController(_knifeData);
            _attackExecuter = new WeaponAttackExecuter(_attackMethodFactory, _knifeData.GetAttackConfig(), _origin, _knifeData);
            _attackController.Initialize();
            SubscribeAttackerEvents();
        }

        public override void Deinitialize()
        {
            base.Deinitialize();
            _attackController.Deinitialize();
            UnsubscribeAttackerEvents();
        }

        public override void Attack()
        {
            if(!_characterStamina.IsEnoughStamina(_knifeData.StaminaCost)) return;
            if(!_isOpened) return;
            base.Attack();
            _characterStamina.Decrease(_knifeData.StaminaCost);
        }
    }
}