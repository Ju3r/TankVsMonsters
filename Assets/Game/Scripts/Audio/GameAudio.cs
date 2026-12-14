using TankVsMonsters.Settings;
using UnityEngine;
using UnityEngine.Audio;

namespace TankVsMonsters.Audio
{
    [DisallowMultipleComponent]
    public class GameAudio : MonoBehaviour
    {
        private const float ThemeVolume = 0.6f;

        [SerializeField] private AudioMixerGroup _musicGroup;
        [SerializeField] private AudioMixerGroup _effectsGroup;
        [SerializeField] private AudioClip _theme;

        [SerializeField] private AudioClip _click;
        [SerializeField] private AudioClip _pickup;
        [SerializeField] private AudioClip _ready;
        [SerializeField] private AudioClip _revive;
        [SerializeField] private AudioClip _victory;
        [SerializeField] private AudioClip _defeat;
        [SerializeField] private AudioClip _departure;
        [SerializeField] private AudioClip _pop;
        [SerializeField] private AudioClip _monster;
        [SerializeField] private AudioClip _damage;

        private static GameAudio s_instance;

        private AudioSource _music;
        private AudioSource _effects;

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);

                return;
            }

            s_instance = this;

            DontDestroyOnLoad(gameObject);

            _music = CreateSource(_musicGroup);
            _effects = CreateSource(_effectsGroup);
        }

        private void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            GameSettings.Instance.Changed += OnSettingsChanged;

            OnSettingsChanged();
#else
            GameSettings.Instance.ConfigureMixer(_musicGroup.audioMixer);

            _music.volume = ThemeVolume;
#endif
            _music.clip = _theme;
            _music.loop = true;

            _music.Play();
        }

        private void OnDestroy()
        {
            if (s_instance != this)
            {
                return;
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            GameSettings.Instance.Changed -= OnSettingsChanged;
#endif
            s_instance = null;
        }

        public static void Play(SoundEffect effect)
        {
            if (s_instance == null)
            {
                return;
            }

            AudioClip clip = s_instance.GetClip(effect);

            if (clip != null)
            {
                s_instance._effects.PlayOneShot(clip);
            }
        }

        private AudioSource CreateSource(AudioMixerGroup group)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();

            source.playOnAwake = false;

#if !UNITY_WEBGL || UNITY_EDITOR
            source.outputAudioMixerGroup = group;
#endif

            return source;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private void OnSettingsChanged()
        {
            GameSettings settings = GameSettings.Instance;

            _music.volume = ThemeVolume * settings.MasterVolume * settings.MusicVolume;
            _effects.volume = settings.MasterVolume * settings.SfxVolume;
        }
#endif

        private AudioClip GetClip(SoundEffect effect)
        {
            return effect switch
            {
                SoundEffect.Click => _click,
                SoundEffect.Pickup => _pickup,
                SoundEffect.Ready => _ready,
                SoundEffect.Revive => _revive,
                SoundEffect.Victory => _victory,
                SoundEffect.Defeat => _defeat,
                SoundEffect.Departure => _departure,
                SoundEffect.Pop => _pop,
                SoundEffect.Monster => _monster,
                SoundEffect.Damage => _damage,
                _ => null
            };
        }
    }
}