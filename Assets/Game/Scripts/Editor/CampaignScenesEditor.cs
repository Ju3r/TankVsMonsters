using System.Collections.Generic;
using TankVsMonsters.Levels;
using UnityEditor;
using UnityEngine;

namespace TankVsMonsters.Editor
{
    public static class CampaignScenesEditor
    {
        private const string MenuPath = "Tools/Tank vs Monsters/Add Campaign Scenes";
        private const string CatalogPath = "Assets/Game/ScriptableObjects/LevelCatalog.asset";
        private const string MenuScenePath = "Assets/Game/Scenes/MainMenu.unity";
        private const string LevelFolder = "Assets/Game/Scenes/Levels/";

        [MenuItem(MenuPath)]
        private static void AddCampaignScenes()
        {
            LevelCatalog catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);

            if (catalog == null)
            {
                Debug.LogError($"Не найден каталог {CatalogPath}");

                return;
            }

            List<string> paths = new() { MenuScenePath };

            foreach (LevelDescriptor level in catalog.BuildLevels())
            {
                paths.Add(LevelFolder + level.SceneName + ".unity");
            }

            List<EditorBuildSettingsScene> scenes = new(EditorBuildSettings.scenes);

            foreach (string path in paths)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                {
                    Debug.LogError($"Не найдена сцена {path}");

                    return;
                }

                int index = scenes.FindIndex(scene => scene.path == path);
                EditorBuildSettingsScene entry = new(path, true);

                if (index >= 0)
                {
                    scenes[index] = entry;
                }
                else
                {
                    scenes.Add(entry);
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();

            Debug.Log($"В списке сборки включены меню и уровни из каталога. Уровней в каталоге — {catalog.Count}.");
        }
    }
}