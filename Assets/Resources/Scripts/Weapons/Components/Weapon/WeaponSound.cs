using UnityEngine;
using UnityEngine.Audio;

namespace scrbyy.FpsTemplate.Weapons.Effects
{
    [RequireComponent(typeof(AudioSource))]
    public abstract class WeaponSound : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] protected AudioMixerGroup _mixerGroup;

        protected Weapon Weapon { get; set; }

        protected AudioSource _audioSource;

        private System.Action _playAttackSound;
        private System.Action _playOpenSound;

        protected virtual void Initialize(WeaponData weaponData)
        {
            _audioSource = GetComponent<AudioSource>();

            _audioSource.playOnAwake = false;

            if (_mixerGroup != null) _audioSource.outputAudioMixerGroup = _mixerGroup;

            _playAttackSound = () => PlaySound(weaponData.AttackSound);
            _playOpenSound = () => PlaySound(weaponData.OpenSound);
        }

        protected void PlaySound(SoundSystem.Sound sound)
        {
            if (sound.Clip == null || _audioSource == null) return;

            if (sound.IsPitchRandomized)
            {
                _audioSource.pitch = Random.Range(sound.PitchMin, sound.PitchMax);
            }

            _audioSource.PlayOneShot(sound.Clip, sound.Volume);
        }

        protected virtual void OnEnable()
        {
            Weapon.Attacked += _playAttackSound;
            Weapon.OpenStarted += _playOpenSound;
        }

        protected virtual void OnDisable()
        {
            Weapon.Attacked -= _playAttackSound;
            Weapon.OpenStarted -= _playOpenSound;
        }
    }
}