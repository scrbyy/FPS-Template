using scrbyy.FpsTemplate.Characters.Damage;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class CharacterHealth : RecoverableStat, IDamageable
    {
        public void TakeDamage(float damage)
        {
            Spend(damage);
        }
    }
}