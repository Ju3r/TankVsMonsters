using System;
using TankVsMonsters.Localization;
using TankVsMonsters.Settings;
using UnityEngine;

namespace TankVsMonsters.Levels
{
    [Serializable]
    public class LevelDescriptor
    {
        public const string LevelNameFieldName = nameof(_levelName);
        public const string SceneNameFieldName = nameof(_sceneName);

        [SerializeField] private string _levelName;
        [SerializeField] private string _englishLevelName;
        [SerializeField] private string _turkishLevelName;
        [SerializeField] private string _sceneName;

        public string LevelName
        {
            get
            {
                string name = GameSettings.Instance.Language.GetTranslation(_englishLevelName, _levelName, _turkishLevelName);

                return string.IsNullOrEmpty(name) == false ? name : _sceneName;
            }
        }

        public string SceneName => _sceneName;

        public bool IsPlayable => string.IsNullOrEmpty(_sceneName) == false;
    }
}