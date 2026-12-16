using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TankVsMonsters.Editor
{
    public static class ValleyMaterialsEditor
    {
        private const string MenuPath = "Tools/Tank vs Monsters/Apply Materials";
        private const string UndoName = "Apply Valley Materials";
        private const string MaterialFolder = "Assets/Game/Materials/Valley/";
        private const string TextureFolder = "Assets/Game/Textures/";
        private const string ModelFolder = "Assets/Game/Models/";
        private const string TankFolder = "Assets/Cartoon_Tank_Free/";
        private const string TankMaterialPrefix = "CTF_Mat_TankFree_";
        private const string TankMaterials = TankFolder + "CTF_Materials/";
        private const string BaseMap = "_BaseMap";
        private const string MainTexture = "_MainTex";
        private const string ResultFormat = "Материалы с исправленными картами — {0}. Обновлено объектов — {1}.";
        private const string UrpShader = "Universal Render Pipeline/Lit";
        private const string ColorProperty = "_BaseColor";
        private const string MissingFormat = "Не найден ресурс {0}";

        [MenuItem(MenuPath, true)]
        private static bool CanApply()
        {
            string sceneName = SceneManager.GetActiveScene().name;

            return EditorApplication.isPlayingOrWillChangePlaymode == false &&
                   GetLevelNumber(sceneName) > 0;
        }

        [MenuItem(MenuPath)]
        private static void Apply()
        {
            Shader shader = Shader.Find(UrpShader);

            if (shader == null)
            {
                Debug.LogError("Для материалов уровня требуется Universal Render Pipeline/Lit.");

                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            Dictionary<string, Material> materials = new();

            Undo.IncrementCurrentGroup();

            int group = Undo.GetCurrentGroup();
            int textureCount = RestoreTextures(shader);
            int rendererCount = 0;
            int monsterCount = 0;
            bool hasRingRoad = false;
            bool hasMonsterTrail = false;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (TryApply(renderer, materials))
                    {
                        rendererCount++;
                    }

                    if (renderer.gameObject.activeInHierarchy == false ||
                        renderer.enabled == false ||
                        renderer.TryGetComponent(out MeshFilter filter) == false ||
                        filter.sharedMesh == null)
                    {
                        continue;
                    }

                    if (root.name == "Monsters" && filter.name == "Model")
                    {
                        monsterCount++;
                    }

                    if (filter.name == "RingRoad")
                    {
                        hasRingRoad = true;
                    }

                    if (filter.name == "MonsterTrail")
                    {
                        hasMonsterTrail = true;
                    }
                }
            }

            if (rendererCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }

            Undo.SetCurrentGroupName(UndoName);
            Undo.CollapseUndoOperations(group);

            SceneView.RepaintAll();
            Debug.LogFormat(ResultFormat, textureCount, rendererCount);

            if (monsterCount == 0 || hasRingRoad == false || hasMonsterTrail == false)
            {
                Debug.LogWarning("Проверьте группу Monsters, RingRoad и MonsterTrail. Откройте обновлённую сцену из Assets/Game/Scenes/Levels.");
            }
        }

        private static int RestoreTextures(Shader shader)
        {
            int count = 0;
            string[] names =
            {
                "Valley", "Asphalt", "Trail", "Turf", "Grassland", "Lake",
                "Dunes", "Glacier", "Orchid", "Sunset", "FrostPath", "RosePath", "ClayPath", "AmberPath",
                "Lagoon", "Maple", "Starlight", "LagoonPath", "MaplePath", "StarlightPath",
                "Yard", "Belt", "Coral", "Azure", "Honey", "Lime"
            };

            foreach (string name in names)
            {
                string materialPath = MaterialFolder + name + ".mat";
                string texturePath = TextureFolder + name + ".png";

                count += RestoreTexture(materialPath, texturePath, shader);
            }

            foreach (string color in new[] { "Red", "Blue", "Yel", "Green" })
            {
                string materialPath = TankMaterials + TankMaterialPrefix + color + ".mat";
                string texturePath = TankFolder + "CTF_Textures/CTF_TankFree/CTF_TankFree_Base_Color_" + color[0] + ".png";

                count += RestoreTexture(materialPath, texturePath, shader);
            }

            return count;
        }

        private static int RestoreTexture(string materialPath, string texturePath, Shader shader)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);

            if (material == null || texture == null)
            {
                Debug.LogWarningFormat(MissingFormat, material == null ? materialPath : texturePath);

                return 0;
            }

            if (material.shader == shader &&
                material.GetTexture(BaseMap) == texture &&
                material.GetColor(ColorProperty) == Color.white &&
                (material.HasProperty(MainTexture) == false || material.GetTexture(MainTexture) == texture))
            {
                return 0;
            }

            Undo.RecordObject(material, UndoName);

            material.shader = shader;
            material.SetTexture(BaseMap, texture);
            material.SetColor(ColorProperty, Color.white);

            if (material.HasProperty(MainTexture))
            {
                material.SetTexture(MainTexture, texture);
            }

            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssetIfDirty(material);

            return 1;
        }

        private static bool TryApply(MeshRenderer renderer, Dictionary<string, Material> materials)
        {
            if (renderer.TryGetComponent(out MeshFilter filter) == false)
            {
                return false;
            }

            bool changed = RestoreMesh(filter);
            string[] names = GetMaterialNames(filter);

            if (names == null)
            {
                return changed;
            }

            Material[] current = renderer.sharedMaterials;
            Material[] slots = new Material[names.Length];
            bool updateSlots = current.Length != names.Length;

            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];

                if (materials.TryGetValue(name, out Material material) == false)
                {
                    string folder = name.StartsWith(TankMaterialPrefix, StringComparison.Ordinal) ? TankMaterials : MaterialFolder;
                    string path = folder + name + ".mat";

                    material = AssetDatabase.LoadAssetAtPath<Material>(path);
                    materials.Add(name, material);

                    if (material == null)
                    {
                        Debug.LogWarningFormat(MissingFormat, path);
                    }
                }

                if (material == null)
                {
                    return changed;
                }

                slots[i] = material;

                if (i >= current.Length || current[i] != material)
                {
                    updateSlots = true;
                }
            }

            if (updateSlots == false && renderer.enabled)
            {
                return changed;
            }

            Undo.RecordObject(renderer, UndoName);

            renderer.sharedMaterials = slots;
            renderer.enabled = true;

            RecordPrefabChanges(renderer);

            return true;
        }

        private static void RecordPrefabChanges(Component component)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(component))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            }
        }

        private static int GetLevelNumber(string sceneName)
        {
            const string Prefix = "Level_";

            if (sceneName.StartsWith(Prefix, StringComparison.Ordinal) &&
                int.TryParse(sceneName.Substring(Prefix.Length), out int number))
            {
                return number;
            }

            return 0;
        }

        private static bool RestoreMesh(MeshFilter filter)
        {
            string parent = filter.transform.parent != null ? filter.transform.parent.name : string.Empty;
            int level = GetLevelNumber(filter.gameObject.scene.name);
            string model = filter.name switch
            {
                "RingRoad" when parent == "TankSpline" => "Roads/RingRoad_" + level,
                "MonsterTrail" when parent == "EnemySpline" => "Roads/MonsterTrail_" + level,
                "Model" => GetMonsterModel(parent),
                "Lake" when parent == "Water" => "Deck",
                "Island" when parent == "Shore" => "Deck",
                "Frame" when parent == "Conveyor" => "BeltFrame",
                "Collect" when parent.StartsWith("Tank ", StringComparison.Ordinal) => "CollectArrow",
                _ when parent == "ConveyorItems" => "EnergyCell",
                _ when parent == "Monsters" => GetMonsterModel(filter.name),
                _ => IsValleyModel(filter.name) ? filter.name : null
            };

            if (model == null)
            {
                return false;
            }

            string path = ModelFolder + model + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);

            if (mesh == null || mesh.vertexCount == 0)
            {
                Debug.LogWarningFormat(MissingFormat, path);

                return false;
            }

            if (filter.sharedMesh == mesh)
            {
                return false;
            }

            Undo.RecordObject(filter, UndoName);

            filter.sharedMesh = mesh;

            RecordPrefabChanges(filter);

            return true;
        }

        private static string GetMonsterModel(string name)
        {
            foreach (string model in new[] { "Ember", "Frost", "Pollen", "Sprout" })
            {
                if (name.StartsWith(model + " ", StringComparison.Ordinal))
                {
                    return "Monsters/" + model;
                }
            }

            return null;
        }

        private static string[] GetMaterialNames(MeshFilter filter)
        {
            string materialName = GetLevelMaterial(filter, filter.gameObject.scene.name);

            if (materialName != null)
            {
                return new[] { materialName };
            }

            Mesh mesh = filter.sharedMesh;

            if (mesh == null)
            {
                return null;
            }

            string path = AssetDatabase.GetAssetPath(mesh);

            if (path != ModelFolder + mesh.name + ".asset" &&
                path != ModelFolder + "Monsters/" + mesh.name + ".asset")
            {
                return null;
            }

            return mesh.name switch
            {
                "Ember" => new[] { "Coral", "Valley" },
                "Frost" => new[] { "Azure", "Valley" },
                "Pollen" => new[] { "Honey", "Valley" },
                "Sprout" => new[] { "Lime", "Valley" },
                "EnergyCell" => new[] { GetCellColor(filter.name), "Valley" },
                "Deck" when filter.name == "Lake" => new[] { "Lake" },
                "Deck" when filter.name == "Island" => new[] { "Yard" },
                _ => IsValleyModel(mesh.name) ? new[] { "Valley" } : null
            };
        }

        private static bool IsValleyModel(string name)
        {
            return name is "Amethyst" or "Apatite" or "Barrier" or "Basalt" or
                           "Beacon" or "BeltFrame" or "Clover" or "CollectArrow" or
                           "Crag" or "Daisies" or "Deck" or "Fern" or
                           "Fir" or "Foam" or "Glade" or "Granite" or
                           "Grass" or "Keep" or "Larch" or "LaunchPad" or
                           "Meadow" or "ParkingBay" or "Pebbles" or "Poppies" or
                           "ReadyArrows" or "RiftGate" or "Ripple" or "SplitRail" or
                           "Spruce" or "Straw" or "Sumac" or "Windmill";
        }

        private static string GetLevelMaterial(MeshFilter filter, string sceneName)
        {
            string parent = filter.transform.parent != null ? filter.transform.parent.name : string.Empty;

            if (filter.sharedMesh != null &&
                AssetDatabase.GetAssetPath(filter.sharedMesh).StartsWith(TankFolder, StringComparison.Ordinal))
            {
                string tankName = parent == "Tanks" ? filter.name : parent;

                return tankName switch
                {
                    "Tank Coral" => TankMaterialPrefix + "Red",
                    "Tank Honey" => TankMaterialPrefix + "Yel",
                    "Tank Azure" => TankMaterialPrefix + "Blue",
                    "Tank Lime" => TankMaterialPrefix + "Green",
                    _ => null
                };
            }

            return filter.name switch
            {
                "RingRoad" when parent == "TankSpline" => "Asphalt",
                "MonsterTrail" when parent == "EnemySpline" => GetTerrainMaterial(sceneName, true),
                "Background" when parent == "AttackPositions" => "Yard",
                "Ground" when parent == "GameObjects" => GetTerrainMaterial(sceneName, false),
                "Conveyor" when parent == "Conveyors" => "Belt",
                _ => null
            };
        }

        private static string GetTerrainMaterial(string sceneName, bool isTrail)
        {
            int number = GetLevelNumber(sceneName);

            return number switch
            {
                1 => isTrail ? "Trail" : "Turf",
                2 or 3 => isTrail ? "Trail" : "Grassland",
                4 or 5 or 6 => isTrail ? "ClayPath" : "Dunes",
                7 or 8 or 9 => isTrail ? "FrostPath" : "Glacier",
                10 or 11 or 12 => isTrail ? "RosePath" : "Orchid",
                16 or 17 or 18 => isTrail ? "LagoonPath" : "Lagoon",
                19 or 20 or 21 => isTrail ? "MaplePath" : "Maple",
                22 or 23 or 24 or 25 => isTrail ? "StarlightPath" : "Starlight",
                _ => isTrail ? "AmberPath" : "Sunset"
            };
        }

        private static string GetCellColor(string name)
        {
            return name switch
            {
                "Item Azure" => "Azure",
                "Item Honey" => "Honey",
                "Item Lime" => "Lime",
                _ => "Coral"
            };
        }
    }
}