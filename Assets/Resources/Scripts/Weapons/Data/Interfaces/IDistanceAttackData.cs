namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces
{
    public interface IDistanceAttackData
    {
        float DistanceDamageMultiplier { get; }

        float DamageDecreasingStep { get; }
    }
}