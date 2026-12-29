using Zenject;
using UnityEngine;

using scrbyy.FpsTemplate.Characters.Stats;
using scrbyy.FpsTemplate.Weapons.AttackMethods;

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

            if (_data is not KnifeData knifeData) return;

            if (_attackController == null && _attackExecuter == null)
            {
                _attackController = new WeaponAttackController(_knifeData, CanAttack);
                _attackExecuter = new WeaponAttackExecuter(_attackMethodFactory, _knifeData.GetAttackConfig(), _origin, _knifeData);
            }

            _attackController.Initialize();

            SubscribeAttackEvents();
        }

        public override void Deinitialize()
        {
            base.Deinitialize();

            if (_attackController != null)
            {
                _attackController.Deinitialize();
                UnsubscribeAttackEvents();
            }
        }

        protected override void HandleAttack()
        {
            base.HandleAttack();
            _characterStamina.Decrease(_knifeData.StaminaCost);
        }

        protected override bool CanAttack()
        {
            return _characterStamina.IsEnoughStamina(_knifeData.StaminaCost);
        }
    }
}