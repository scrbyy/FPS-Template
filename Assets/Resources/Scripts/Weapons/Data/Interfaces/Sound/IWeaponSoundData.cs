namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces.Sound
{
    public interface IWeaponSoundData
    {
        SoundSystem.Sound AttackSound { get; }
        SoundSystem.Sound OpenSound { get; }
    }
}
