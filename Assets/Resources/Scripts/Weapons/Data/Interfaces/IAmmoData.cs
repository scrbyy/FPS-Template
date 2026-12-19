namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces
{
    public interface IAmmoData
    {
        int StartAmmo { get; }

        int MagazineSize { get; }

        int ReserveAmmo { get; }

        float ReloadDuration { get; }
    }
}