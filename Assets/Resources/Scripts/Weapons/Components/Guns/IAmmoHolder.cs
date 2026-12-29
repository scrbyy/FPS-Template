using System;

namespace scrbyy.FpsTemplate.Weapons.Guns
{
    public interface IAmmoHolder
    {
        event Action AmmoChanged;
        int CurrentAmmo { get; }
        int ReserveAmmo { get; }
    }
}