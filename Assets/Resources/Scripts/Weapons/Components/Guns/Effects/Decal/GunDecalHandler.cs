using System;
using UnityEngine;
using System.Collections.Generic;

using scrbyy.FpsTemplate.Weapons.Hit;

namespace scrbyy.FpsTemplate.Weapons.Guns.Effects.Decal
{
    public class GunDecalHandler : MonoBehaviour
    {
        public event Action DecalSpawned;

        [SerializeField] private List<WeaponInventory> _shootingCharacters;
        [SerializeField] private DecalPool _decalPool;

        private void Start()
        {
            if (_decalPool == null)
            {
                _decalPool = FindFirstObjectByType<DecalPool>();
            }

            foreach (var character in _shootingCharacters)
            {
                if (character == null) continue;

                SubscribeToGun(character.SelectedWeapon);

                character.WeaponSelected += HandleWeaponSelected;
                character.WeaponUnselected += HandleWeaponUnselected;
            }
        }

        private void OnDestroy()
        {
            foreach (var character in _shootingCharacters)
            {
                if (character != null)
                {
                    UnsubscribeFromGun(character.SelectedWeapon);
                    character.WeaponSelected -= HandleWeaponSelected;
                    character.WeaponUnselected -= HandleWeaponUnselected;
                }
            }
        }

        private void HandleWeaponSelected(Weapon weapon)
        {
            SubscribeToGun(weapon);
        }

        private void HandleWeaponUnselected(Weapon weapon)
        {
            UnsubscribeFromGun(weapon);
        }

        private void SubscribeToGun(Weapon weapon)
        {
            if (weapon is Gun gun)
            {
                gun.Contacted -= CreateDecal;
                gun.Contacted += CreateDecal;
            }
        }

        private void UnsubscribeFromGun(Weapon weapon)
        {
            if (weapon is Gun gun)
            {
                gun.Contacted -= CreateDecal;
            }
        }

        private void CreateDecal(HitData hitData)
        {
            if (_decalPool != null)
            {
                _decalPool.Get(hitData);
                DecalSpawned?.Invoke();
            }
        }
    }
}