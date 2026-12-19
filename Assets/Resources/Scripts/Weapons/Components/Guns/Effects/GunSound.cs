using UnityEngine;
using System;

using scrbyy.FpsTemplate.Weapons.Effects;
using scrbyy.FpsTemplate.SoundSystem;

namespace scrbyy.FpsTemplate.Weapons.Guns.Effects
{
    public class GunSound : WeaponSound
    {
        [SerializeField] private Sound _reloadSound;

        [SerializeField] private Sound _noAmmoSound;

        [Header("References")]
        [SerializeField] private Gun _gun;

        private Action _playReloadSound;
        private Action _playNoAmmoSound;


        protected override void Awake()
        {
            base.Awake();
            Weapon = _gun;
            _playReloadSound = () => PlaySound(_reloadSound);
            _playNoAmmoSound = () => PlaySound(_noAmmoSound);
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