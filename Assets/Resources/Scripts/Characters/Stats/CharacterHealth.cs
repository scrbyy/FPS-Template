using scrbyy.FpsTemplate.Characters.Damage;
using scrbyy.FpsTemplate.GameCycle;
using Zenject;

namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class CharacterHealth : CharacterStat, IDamageable
    {
        [Inject] private GameFSM _gameFSM;

        public virtual void TakeDamage(float damage)
        {
            Decrease(damage);
        }

        protected override void HandleEmptyValue()
        {
            base.HandleEmptyValue();
            _gameFSM.SetState<PauseState>();
        }
    }
}