using scrbyy.FpsTemplate.Weapons.AttackMethods;

namespace scrbyy.FpsTemplate.Weapons.Data.Interfaces
{
    public interface IAttackData
    {
        float Damage { get; }

        float AfterAttackDelay { get; }

        AttackType AttackMethod { get; }
        FireMode FireMode { get; }
    }
}