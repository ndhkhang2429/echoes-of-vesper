using System.Collections.Generic;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.Gameplay.Player;
using EchoGame.Gameplay.Puzzle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Builds graybox level scenes from text layouts (menu EchoGame → Level → Build Graybox Levels).
    /// Each scene starts as a copy of Level_1-2 (LevelRig, Grid, background, camera bounds, lighting), is
    /// emptied of that level's tiles and objects, then gets the layout's ground tiles, Wren's start, the exit
    /// gate, doors (wired to their sources), plates, buttons, levers, spikes, a terminal and a Memory Fragment.
    /// The scenes are added to the Scene List in LevelCatalog order. Running it again rebuilds them from scratch,
    /// so decorate a level only once its layout is final.
    /// </summary>
    public static class LevelGrayboxBuilder
    {
        private const string BuilderName = "Build Graybox Levels";
        private const string TemplateScenePath = "Assets/_Project/Scenes/Levels/Level_1-2.unity";
        private const string SceneFolder = "Assets/_Project/Scenes/Levels/";
        private const string GroundTilePath = "Assets/_Project/Art/Tiles/tile_undercity_ground.asset";
        private const string LevelCatalogPath = "Assets/_Project/Data/Levels/LevelCatalog.asset";
        private const string DoorPrefabPath = "Assets/_Project/Prefabs/Puzzle/Door.prefab";
        private const string PlatePrefabPath = "Assets/_Project/Prefabs/Puzzle/PressurePlate.prefab";
        private const string ButtonPrefabPath = "Assets/_Project/Prefabs/Puzzle/TimedButton.prefab";
        private const string LeverPrefabPath = "Assets/_Project/Prefabs/Puzzle/Lever.prefab";
        private const string TerminalPrefabPath = "Assets/_Project/Prefabs/Narrative/Terminal.prefab";
        private const string FragmentPrefabPath = "Assets/_Project/Prefabs/Narrative/MemoryFragment.prefab";
        private const string SpikePrefabPath = "Assets/_Project/Prefabs/Hazards/Spike.prefab";
        private const string PitPrefabPath = "Assets/_Project/Prefabs/Hazards/Pit.prefab";
        private const string NeonPrefabPath = "Assets/_Project/Prefabs/Environment/NeonLight.prefab";
        private const string BackgroundPrefabPath = "Assets/_Project/Prefabs/Level/Background_Undercity.prefab";

        // Wren stands with her collider centre half her height (2.875 / 2) above the floor.
        private const float WrenHalfHeight = 1.4375f;
        // Plates and buttons are a quarter tile thick and lie on the floor.
        private const float PlateHalfThickness = 0.125f;
        // Spikes are half a tile tall.
        private const float SpikeHalfHeight = 0.25f;
        // Cinemachine keeps Wren a little below the centre of the screen (Screen Position Y 0.1 of 13.5 tiles).
        private const float CameraAboveWren = 1.35f;
        private const float ViewHalfWidth = 12f;
        private const float ViewHalfHeight = 6.75f;
        // Where the background sat relative to the camera's start in Level_1-2, so the parallax lines up the same.
        private static readonly Vector2 BackgroundFromCamera = new Vector2(19.2264f, 0.1458f);

        // Objects of the template level that a new layout replaces.
        private static readonly string[] RemovedPrefabPaths =
        {
            DoorPrefabPath, PlatePrefabPath, ButtonPrefabPath, LeverPrefabPath, TerminalPrefabPath,
            FragmentPrefabPath, SpikePrefabPath, PitPrefabPath, NeonPrefabPath,
        };

        private sealed class Prefabs
        {
            public GameObject Door;
            public GameObject Plate;
            public GameObject Button;
            public GameObject Lever;
            public GameObject Terminal;
            public GameObject Fragment;
            public GameObject Spike;
        }

        [MenuItem("EchoGame/Level/Build Graybox Levels")]
        private static void BuildAll()
        {
            var tile = AssetDatabase.LoadAssetAtPath<TileBase>(GroundTilePath);
            var prefabs = new Prefabs
            {
                Door = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath),
                Plate = AssetDatabase.LoadAssetAtPath<GameObject>(PlatePrefabPath),
                Button = AssetDatabase.LoadAssetAtPath<GameObject>(ButtonPrefabPath),
                Lever = AssetDatabase.LoadAssetAtPath<GameObject>(LeverPrefabPath),
                Terminal = AssetDatabase.LoadAssetAtPath<GameObject>(TerminalPrefabPath),
                Fragment = AssetDatabase.LoadAssetAtPath<GameObject>(FragmentPrefabPath),
                Spike = AssetDatabase.LoadAssetAtPath<GameObject>(SpikePrefabPath),
            };
            bool hasTemplate = AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null;
            if (!hasTemplate || tile == null || prefabs.Door == null || prefabs.Plate == null || prefabs.Button == null
                || prefabs.Lever == null || prefabs.Terminal == null || prefabs.Fragment == null || prefabs.Spike == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing files. Needed:\n- " + TemplateScenePath + "\n- " + GroundTilePath
                    + "\n- the Door, PressurePlate, TimedButton, Lever, Terminal, MemoryFragment and Spike prefabs.", "OK");
                return;
            }

            LevelBlueprint[] blueprints = UndercityBlueprints.All;
            var problems = new List<string>();
            foreach (LevelBlueprint blueprint in blueprints)
            {
                Validate(blueprint, problems);
            }

            if (problems.Count > 0)
            {
                EditorUtility.DisplayDialog(BuilderName, "Fix the layouts first:\n- " + string.Join("\n- ", problems), "OK");
                return;
            }

            var existing = new List<string>();
            foreach (LevelBlueprint blueprint in blueprints)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePathOf(blueprint)) != null)
                {
                    existing.Add(blueprint.SceneName);
                }
            }

            if (existing.Count > 0 && !EditorUtility.DisplayDialog(BuilderName,
                    string.Join(", ", existing) + " already exist. Rebuild them? Changes made to them by hand will be lost.",
                    "Rebuild", "Cancel"))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            // Close whatever is open, so a scene about to be replaced is not the open one.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (LevelBlueprint blueprint in blueprints)
            {
                if (!Build(blueprint, tile, prefabs))
                {
                    return;
                }
            }

            AddToSceneList();
            EditorSceneManager.OpenScene(ScenePathOf(blueprints[0]), OpenSceneMode.Single);
            Debug.Log($"[Level] Built {blueprints.Length} graybox level(s). Scene List follows the LevelCatalog order.");
        }

        private static string ScenePathOf(LevelBlueprint blueprint)
        {
            return SceneFolder + blueprint.SceneName + ".unity";
        }

        private static void Validate(LevelBlueprint blueprint, List<string> problems)
        {
            string name = blueprint.SceneName;
            if (blueprint.Rows == null || blueprint.Rows.Length == 0)
            {
                problems.Add(name + ": no rows.");
                return;
            }

            int width = blueprint.Rows[0].Length;
            int starts = 0;
            int exits = 0;
            foreach (string row in blueprint.Rows)
            {
                if (row.Length != width)
                {
                    problems.Add(name + ": rows have different lengths.");
                    return;
                }

                foreach (char c in row)
                {
                    starts += c == 'S' ? 1 : 0;
                    exits += c == 'X' ? 1 : 0;
                }
            }

            if (starts != 1 || exits != 1)
            {
                problems.Add(name + ": needs exactly one S and one X.");
            }

            if (AssetDatabase.LoadAssetAtPath<LevelDataSO>(blueprint.LevelDataPath) == null)
            {
                problems.Add(name + ": missing " + blueprint.LevelDataPath);
            }
        }

        private static bool Build(LevelBlueprint blueprint, TileBase tile, Prefabs prefabs)
        {
            string scenePath = ScenePathOf(blueprint);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
            {
                AssetDatabase.DeleteAsset(scenePath);
            }

            if (!AssetDatabase.CopyAsset(TemplateScenePath, scenePath))
            {
                Debug.LogError($"[Level] Could not copy {TemplateScenePath} to {scenePath}.");
                return false;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Tilemap ground = null;
            BoxCollider2D cameraBounds = null;
            LevelManager levelManager = null;
            GameObject background = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                string source = PrefabUtility.IsAnyPrefabInstanceRoot(root)
                    ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root)
                    : string.Empty;
                if (System.Array.IndexOf(RemovedPrefabPaths, source) >= 0)
                {
                    Object.DestroyImmediate(root);
                    continue;
                }

                if (source == BackgroundPrefabPath)
                {
                    background = root;
                }

                switch (root.name)
                {
                    case "Grid":
                        // Ground and Decor: the new level paints its own tiles.
                        foreach (Tilemap tilemap in root.GetComponentsInChildren<Tilemap>(true))
                        {
                            tilemap.ClearAllTiles();
                            if (tilemap.gameObject.name == "Ground")
                            {
                                ground = tilemap;
                            }
                        }

                        break;
                    case "CameraBounds":
                        cameraBounds = root.GetComponent<BoxCollider2D>();
                        break;
                    case "Lights":
                        for (int i = root.transform.childCount - 1; i >= 0; i--)
                        {
                            Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
                        }

                        break;
                }

                if (levelManager == null)
                {
                    levelManager = root.GetComponentInChildren<LevelManager>(true);
                }
            }

            if (ground == null || cameraBounds == null || levelManager == null)
            {
                Debug.LogError($"[Level] {TemplateScenePath} needs Grid/Ground, CameraBounds and LevelRig. {scenePath} was left half built.");
                return false;
            }

            Transform rig = levelManager.transform.root;
            int width = blueprint.Rows[0].Length;
            int height = blueprint.Rows.Length;
            var puzzle = new GameObject("Puzzle").transform;
            var narrative = new GameObject("Narrative").transform;
            var hazards = new GameObject("Hazards").transform;
            // Sources and doors by their layout character, to wire the links afterwards.
            var sources = new Dictionary<char, List<SignalSource>>();
            var doors = new Dictionary<char, List<Door>>();
            var groundCells = new List<Vector3Int>();
            Vector2 start = Vector2.zero;
            Vector2 exit = Vector2.zero;

            for (int row = 0; row < height; row++)
            {
                // Row 0 is the top of the level; cell y counts up from the bottom row.
                int y = height - 1 - row;
                for (int x = 0; x < width; x++)
                {
                    char c = blueprint.Rows[row][x];
                    switch (c)
                    {
                        case '#':
                            groundCells.Add(new Vector3Int(x, y, 0));
                            break;
                        case 'S':
                            start = new Vector2(x + 0.5f, y + WrenHalfHeight);
                            break;
                        case 'X':
                            // The gate is two tiles tall, standing on the floor.
                            exit = new Vector2(x + 0.5f, y + 1f);
                            break;
                        case 'P':
                            AddSource(sources, c, Place(prefabs.Plate, puzzle, "PressurePlate_" + c, x + 0.5f, y + PlateHalfThickness));
                            break;
                        case 'T':
                            GameObject button = Place(prefabs.Button, puzzle, "TimedButton_" + c, x + 0.5f, y + PlateHalfThickness);
                            SetFloat(button.GetComponent<TimedButton>(), "_activeDuration", blueprint.ButtonSeconds);
                            AddSource(sources, c, button);
                            break;
                        case 'L':
                            AddSource(sources, c, Place(prefabs.Lever, puzzle, "Lever_" + c, x + 0.5f, y));
                            break;
                        case 'K':
                            GameObject terminal = Place(prefabs.Terminal, narrative, "Terminal", x + 1f, y);
                            SetObject(terminal.GetComponent<TerminalTrigger>(), "_dialogue",
                                LoadOptional<DialogueSO>(blueprint.TerminalDialoguePath));
                            break;
                        case 'M':
                            GameObject fragment = Place(prefabs.Fragment, narrative, "MemoryFragment", x + 0.5f, y + 0.5f);
                            SetObject(fragment.GetComponent<MemoryFragment>(), "_fragment",
                                LoadOptional<MemoryFragmentSO>(blueprint.FragmentPath));
                            break;
                        case '^':
                            Place(prefabs.Spike, hazards, "Spike", x + 0.5f, y + SpikeHalfHeight);
                            break;
                        default:
                            if (c >= 'A' && c <= 'H' && IsDoorTop(blueprint, row, x))
                            {
                                int length = DoorLength(blueprint, row, x);
                                GameObject door = Place(prefabs.Door, puzzle, "Door_" + c, x + 0.5f, y + 1f - length * 0.5f);
                                door.transform.localScale = new Vector3(1f, length, 1f);
                                PrefabUtility.RecordPrefabInstancePropertyModifications(door.transform);
                                if (!doors.TryGetValue(c, out List<Door> list))
                                {
                                    list = new List<Door>();
                                    doors.Add(c, list);
                                }

                                list.Add(door.GetComponent<Door>());
                            }

                            break;
                    }
                }
            }

            var tiles = new TileBase[groundCells.Count];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = tile;
            }

            ground.SetTiles(groundCells.ToArray(), tiles);
            ground.CompressBounds();
            // The colliders keep the template level's shape until rebuilt, and a scene saved in the same
            // frame would keep it too: Wren would fall through the new floor. Rebuild them now.
            if (ground.TryGetComponent(out TilemapCollider2D tilemapCollider))
            {
                tilemapCollider.ProcessTilemapChanges();
            }

            if (ground.TryGetComponent(out CompositeCollider2D composite))
            {
                composite.GenerateGeometry();
            }

            EditorUtility.SetDirty(ground);

            WireDoors(blueprint, doors, sources);

            // LevelRig: level data, Wren's start, exit gate, camera start.
            SetObject(levelManager, "_levelData", AssetDatabase.LoadAssetAtPath<LevelDataSO>(blueprint.LevelDataPath));
            PlayerController player = rig.GetComponentInChildren<PlayerController>(true);
            MoveInstance(player.transform, start);
            ExitGate gate = rig.GetComponentInChildren<ExitGate>(true);
            MoveInstance(gate.transform, exit);

            cameraBounds.transform.position = Vector3.zero;
            cameraBounds.offset = new Vector2(width * 0.5f, height * 0.5f);
            cameraBounds.size = new Vector2(width, height);
            EditorUtility.SetDirty(cameraBounds);

            Vector2 cameraStart = new Vector2(
                Mathf.Clamp(start.x, ViewHalfWidth, width - ViewHalfWidth),
                Mathf.Clamp(start.y + CameraAboveWren, ViewHalfHeight, height - ViewHalfHeight));
            Camera mainCamera = rig.GetComponentInChildren<Camera>(true);
            MoveInstance(mainCamera.transform, cameraStart);
            CameraRig cameraRig = rig.GetComponentInChildren<CameraRig>(true);
            if (cameraRig != null)
            {
                MoveInstance(cameraRig.transform, cameraStart);
            }

            if (background != null)
            {
                MoveInstance(background.transform, cameraStart + BackgroundFromCamera);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError($"[Level] Could not save {scenePath}.");
                return false;
            }

            return true;
        }

        // Only the top cell of a vertical run of door letters places the door.
        private static bool IsDoorTop(LevelBlueprint blueprint, int row, int x)
        {
            return row == 0 || blueprint.Rows[row - 1][x] != blueprint.Rows[row][x];
        }

        private static int DoorLength(LevelBlueprint blueprint, int row, int x)
        {
            char c = blueprint.Rows[row][x];
            int length = 0;
            while (row + length < blueprint.Rows.Length && blueprint.Rows[row + length][x] == c)
            {
                length++;
            }

            return length;
        }

        private static void WireDoors(LevelBlueprint blueprint, Dictionary<char, List<Door>> doors,
            Dictionary<char, List<SignalSource>> sources)
        {
            foreach (DoorLink link in blueprint.Links)
            {
                if (!doors.TryGetValue(link.Door, out List<Door> linkedDoors))
                {
                    Debug.LogWarning($"[Level] {blueprint.SceneName}: no door '{link.Door}' in the layout.");
                    continue;
                }

                var linkedSources = new List<SignalSource>();
                foreach (char c in link.Sources)
                {
                    if (sources.TryGetValue(c, out List<SignalSource> found))
                    {
                        linkedSources.AddRange(found);
                    }
                    else
                    {
                        Debug.LogWarning($"[Level] {blueprint.SceneName}: door '{link.Door}' listens to '{c}', which is not in the layout.");
                    }
                }

                var logic = AssetDatabase.LoadAssetAtPath<ActivationLogicSO>(link.Logic);
                foreach (Door door in linkedDoors)
                {
                    var serialized = new SerializedObject(door);
                    SerializedProperty array = serialized.FindProperty("_sources");
                    array.arraySize = linkedSources.Count;
                    for (int i = 0; i < linkedSources.Count; i++)
                    {
                        array.GetArrayElementAtIndex(i).objectReferenceValue = linkedSources[i];
                    }

                    serialized.FindProperty("_logic").objectReferenceValue = logic;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            foreach (KeyValuePair<char, List<Door>> pair in doors)
            {
                bool isLinked = false;
                foreach (DoorLink link in blueprint.Links)
                {
                    isLinked |= link.Door == pair.Key;
                }

                if (!isLinked)
                {
                    Debug.LogWarning($"[Level] {blueprint.SceneName}: door '{pair.Key}' has no link and will never open.");
                }
            }
        }

        private static GameObject Place(GameObject prefab, Transform parent, string name, float x, float y)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.gameObject.scene);
            instance.transform.SetParent(parent, false);
            instance.transform.position = new Vector3(x, y, 0f);
            instance.name = name;
            // Keep the position and name as overrides of the new prefab instance.
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
            return instance;
        }

        private static void AddSource(Dictionary<char, List<SignalSource>> sources, char c, GameObject instance)
        {
            if (!sources.TryGetValue(c, out List<SignalSource> list))
            {
                list = new List<SignalSource>();
                sources.Add(c, list);
            }

            list.Add(instance.GetComponent<SignalSource>());
        }

        // Moves an object inside a prefab instance (LevelRig, background) and keeps the move as an override.
        private static void MoveInstance(Transform target, Vector2 position)
        {
            target.position = new Vector3(position.x, position.y, target.position.z);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }

        private static void SetObject(Object target, string field, Object value)
        {
            if (target == null)
            {
                return;
            }

            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string field, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T LoadOptional<T>(string path) where T : Object
        {
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<T>(path);
        }

        /// <summary>
        /// Puts every level scene that exists into the Scene List in LevelCatalog order, as one block
        /// where the first of them was (or right after the main menu).
        /// </summary>
        private static void AddToSceneList()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalogSO>(LevelCatalogPath);
            if (catalog == null)
            {
                Debug.LogWarning($"[Level] {LevelCatalogPath} not found; add the new scenes to File → Build Profiles → Scene List by hand.");
                return;
            }

            var levelPaths = new List<string>();
            for (int i = 0; i < catalog.Count; i++)
            {
                LevelDataSO level = catalog.Get(i);
                string path = level != null ? SceneFolder + level.SceneName + ".unity" : null;
                if (path != null && AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                {
                    levelPaths.Add(path);
                }
            }

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            int insertAt = scenes.FindIndex(entry => levelPaths.Contains(entry.path));
            if (insertAt < 0)
            {
                int menuIndex = scenes.FindIndex(entry => entry.path.EndsWith("/MainMenu.unity"));
                insertAt = menuIndex >= 0 ? menuIndex + 1 : scenes.Count;
            }

            scenes.RemoveAll(entry => levelPaths.Contains(entry.path));
            insertAt = Mathf.Min(insertAt, scenes.Count);
            for (int i = 0; i < levelPaths.Count; i++)
            {
                scenes.Insert(insertAt + i, new EditorBuildSettingsScene(levelPaths[i], true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
