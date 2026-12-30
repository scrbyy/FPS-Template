using UnityEngine;

using scrbyy.FpsTemplate.Characters.Stats;

namespace scrbyy.FpsTemplate.Weapons.Knifes
{
    [CreateAssetMenu(fileName = "KnifeData", menuName = "FPS Template/Data Assets/Weapons/Knife Data Asset")]
    public class KnifeData : WeaponData, IStaminaReducer
    {
        public float StaminaCost => _staminaCost;

        [Header("Stamina")]
        [SerializeField] private float _staminaCost;
    }
}