namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces.Sound
{
    public interface IGunSoundData : IWeaponSoundData
    {
        SoundSystem.Sound ReloadSound { get; }
        SoundSystem.Sound NoAmmoSound { get; }
    }
}
