using System;
using UnityEngine;

[Serializable]
public class LevelDescriptor
{
    public const string LevelNameFieldName = nameof(_levelName);
    public const string SceneNameFieldName = nameof(_sceneName);

    [SerializeField] private string _levelName;
    [SerializeField] private string _sceneName;

    public string LevelName => string.IsNullOrEmpty(_levelName) == false ? _levelName : _sceneName;

    public string SceneName => _sceneName;

    public bool IsPlayable => string.IsNullOrEmpty(_sceneName) == false;
}