namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces
{
    public interface IStatData
    {
        float ReloadDuration { get; }

        float AfterAttackDelay { get; }

        FireMode FireMode { get; }
    }
}