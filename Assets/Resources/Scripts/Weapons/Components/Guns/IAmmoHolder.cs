using System;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public interface IAmmoHolder
    {
        event Action<int, int> OnAmmoChanged;
        int CurrentAmmo { get; }
        int ReserveAmmo { get; }
    }
}