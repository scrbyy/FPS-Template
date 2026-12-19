using UnityEngine;

using scrbyy.FpsTemplate.Weapons.Effects;

namespace scrbyy.FpsTemplate.Weapons.Knifes.Effects
{
    public class KnifeSound : WeaponSound
    {
        [Header("References")]
        [SerializeField] private Knife _knife;
        [SerializeField] private KnifeData _knifeData;

        protected void Awake()
        {
            Initialize(_knifeData);
            Weapon = _knife;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }
    }
}