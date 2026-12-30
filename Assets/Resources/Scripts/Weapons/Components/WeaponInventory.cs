using System;
using Zenject;
using UnityEngine;
using System.Collections.Generic;

using scrbyy.FpsTemplate.InputSystem.Interfaces;
using scrbyy.FpsTemplate.Weapons.Initialization;

namespace scrbyy.FpsTemplate.Weapons
{
    public class WeaponInventory : MonoBehaviour
    {
        public event Action<Weapon> WeaponUnselected;
        public event Action<Weapon> WeaponSelected;

        public Weapon SelectedWeapon => _selectedWeapon;

        [SerializeField] private List<Weapon> _weaponList = new List<Weapon>();

        [SerializeField] private int _selectedWeaponId = 0;

        [Inject] private ILoadoutInputProvider _inputProvider;
        [Inject] private WeaponInitializersRegistry _initializersRegistry;

        private Weapon _selectedWeapon;

        private void Start()
        {
            foreach (var weapon in _weaponList)
            {
                weapon.gameObject.SetActive(false);
            }

            if (_weaponList.Count > 0)
            {
                SelectWeaponInternal(_selectedWeaponId);
            }
        }

        public void SwitchWeapon(int newWeaponID)
        {
            if (newWeaponID < 0 || newWeaponID >= _weaponList.Count) return;

            if (_selectedWeapon != null && _initializersRegistry.TryGetInitializer(_selectedWeapon, out var oldInitializer))
            {
                oldInitializer.Unselect(_selectedWeapon);
                _selectedWeapon.gameObject.SetActive(false);
                _selectedWeapon.Deinitialize();
                WeaponUnselected?.Invoke(_selectedWeapon);
            }

            SelectWeaponInternal(newWeaponID);
        }

        private void SelectWeaponInternal(int id)
        {
            _selectedWeaponId = id;
            _selectedWeapon = _weaponList[_selectedWeaponId];

            if (_initializersRegistry.TryGetInitializer(_selectedWeapon, out var newInitializer))
            {
                _selectedWeapon.gameObject.SetActive(true);
                _selectedWeapon.Initialize();
                newInitializer.Select(_selectedWeapon);
                WeaponSelected?.Invoke(_selectedWeapon);
            }
        }

        private void SetPreviousWeapon()
        {
            int newWeaponID = (_selectedWeaponId - 1 < 0) ? _weaponList.Count - 1 : _selectedWeaponId - 1;
            SwitchWeapon(newWeaponID);
        }

        private void SetNextWeapon()
        {
            int newWeaponID = (_selectedWeaponId + 1) % _weaponList.Count;
            SwitchWeapon(newWeaponID);
        }

        private void OnEnable()
        {
            _inputProvider.NextWeaponSelected += SetNextWeapon;
            _inputProvider.PreviousWeaponSelected += SetPreviousWeapon;
        }

        private void OnDisable()
        {
            _inputProvider.NextWeaponSelected -= SetNextWeapon;
            _inputProvider.PreviousWeaponSelected -= SetPreviousWeapon;
        }
    }
}