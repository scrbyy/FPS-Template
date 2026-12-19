using UnityEngine;

using scrbyy.FpsTemplate.Weapons.Data.Interfaces;
using scrbyy.FpsTemplate.Weapons.Data.Interfaces.Sound;
using scrbyy.FpsTemplate.SoundSystem;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    [CreateAssetMenu(fileName = "GunData", menuName = "FPS Template/Data Assets/Weapons/Gun Data Asset")]
    public class GunData : WeaponData, IAmmoData, IStatData, IDistanceAttackData, IGunSoundData
    {
        public int StartAmmo => _startAmmo;
        public int MagazineSize => _magazineSize;
        public int ReserveAmmo => _reserveAmmo;

        public float ReloadDuration => _reloadDuration;

        public float DistanceDamageMultiplier => _distanceDamageMultiplier;
        public float DamageDecreasingStep => _damageDecreasingStep;

        public Sound ReloadSound => _reloadSound;

        public Sound NoAmmoSound => _noAmmoSound;

        [SerializeField] private Sound _noAmmoSound;
        [SerializeField] private Sound _reloadSound;

        [Header("Distance")]
        [SerializeField] private float _distanceDamageMultiplier;
        [SerializeField] private float _damageDecreasingStep;

        [Header("Ammunition")]
        [SerializeField] private int _startAmmo;
        [SerializeField] private int _reserveAmmo;

        [Space]
        [SerializeField] private int _magazineSize;

        [Header("Reloading")]
        [SerializeField] private float _reloadDuration;

    }
}