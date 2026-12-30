namespace scrbyy.FpsTemplate.Characters.Stats
{
    public class CharacterStamina : RecoverableStat
    {
        public bool IsEnoughStamina(float amount)
        {
            return !_isExhausted && _currentValue >= amount;
        }
    }
}