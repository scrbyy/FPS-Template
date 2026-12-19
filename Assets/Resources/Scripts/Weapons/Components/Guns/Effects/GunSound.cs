using UnityEngine;
using System;

using scrbyy.FpsTemplate.Weapons.Effects;

namespace scrbyy.FpsTemplate.Weapons.Guns.Effects
{
    public class GunSound : WeaponSound
    {
        [Header("References")]
        [SerializeField] private Gun _gun;
        [SerializeField] private GunData _gunData;

        private Action _playReloadSound;
        private Action _playNoAmmoSound;


        protected void Awake()
        {
            Initialize(_gunData);
            Weapon = _gun;
            _playReloadSound = () => PlaySound(_gunData.ReloadSound);
            _playNoAmmoSound = () => PlaySound(_gunData.NoAmmoSound);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _gun.OnReloadStart += _playReloadSound;
            _gun.OnNoAmmoLeft += _playNoAmmoSound;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _gun.OnReloadStart -= _playReloadSound;
            _gun.OnNoAmmoLeft -= _playNoAmmoSound;
        }
    }
}