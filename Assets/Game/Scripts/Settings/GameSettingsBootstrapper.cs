using UnityEngine;
using UnityEngine.Audio;

namespace TankVsMonsters.Settings
{
    [DisallowMultipleComponent]
    public class GameSettingsBootstrapper : MonoBehaviour
    {
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private bool _keepBetweenScenes = true;

        private void Awake()
        {
            if (_keepBetweenScenes)
            {
                DontDestroyOnLoad(gameObject);
            }

            GameSettings settings = GameSettings.Instance;

            if (_mixer != null)
            {
                settings.ConfigureMixer(_mixer);
            }

            settings.ApplyVolumes();
        }
    }
}