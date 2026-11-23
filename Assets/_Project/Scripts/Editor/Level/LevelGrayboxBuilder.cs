using System.Collections.Generic;
using EchoGame.Editor.Narrative;
using EchoGame.Editor.Tiles;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Enemies;
using EchoGame.Gameplay.Environment;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Narrative;
using EchoGame.Gameplay.Player;
using EchoGame.Gameplay.Puzzle;
using EchoGame.Gameplay.Sandbox;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Builds graybox level scenes from text layouts (menu EchoGame → Level → Build Graybox Levels for Khu 1,
    /// Build Skyline Levels for Khu 2, task 3.4). Each scene starts as a copy of Level_1-2 (LevelRig, Grid,
    /// background, camera bounds, lighting), is emptied of that level's tiles and objects, then gets the layout's
    /// ground tiles, Wren's start, the exit gate, doors (wired to their sources), plates, buttons, levers, spikes,
    /// a terminal and a Memory Fragment; since task 3.5 also moving platforms, laser fences, enemies (Enemies root,
    /// wired to the LevelManager) and a kill zone under any gap that reaches the bottom row. The blueprint's zone picks the ground tile and the background prefab
    /// (a Skyline level swaps the Undercity background for Background_Skyline and drops the Undercity props).
    /// A Tower level (Khu 3, task 3.6) is built like a Skyline level, then gets the Tower lights and volume.
    /// Catalog levels are added to the Scene List in LevelCatalog order. Running it again rebuilds them from
    /// scratch, so decorate a level only once its layout is final.
    /// </summary>
    public static class LevelGrayboxBuilder
    {
        private const string BuilderName = "Build Graybox Levels";
        private const string TemplateScenePath = "Assets/_Project/Scenes/Levels/Level_1-2.unity";
        private const string SceneFolder = "Assets/_Project/Scenes/Levels/";
        private const string GroundTilePath = "Assets/_Project/Art/Tiles/tile_undercity_ground.asset";
        private const string SkylineGroundTilePath = "Assets/_Project/Art/Tiles/tile_skyline_ground.asset";
        private const string SkylineTowerTilePath = "Assets/_Project/Art/Tiles/tile_skyline_tower.asset";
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
        private const string PlatformPrefabPath = "Assets/_Project/Prefabs/Puzzle/MovingPlatform.prefab";
        private const string LaserPrefabPath = "Assets/_Project/Prefabs/Puzzle/LaserBarrier.prefab";
        private const string TurretPrefabPath = "Assets/_Project/Prefabs/Enemies/Turret.prefab";
        private const string DronePrefabPath = "Assets/_Project/Prefabs/Enemies/Drone.prefab";
        private const string CopPrefabPath = "Assets/_Project/Prefabs/Enemies/Cop.prefab";
        private const string EggTurretPrefabPath = "Assets/_Project/Prefabs/Enemies/EggTurret.prefab";
        private const string CruiserPrefabPath = "Assets/_Project/Prefabs/Enemies/PatrolCruiser.prefab";
        // Decoration (task 3.5): NeonSign_<Name>.prefab and TrafficLight.prefab from task 2.17, wall text in Silkscreen.
        private const string SignFolder = "Assets/_Project/Prefabs/Environment/Signs/";
        private const string PropFontFolder = "Assets/_Project/Fonts/Silkscreen";
        // In front of the Ground tilemap (-10), like the neon signs: a wall text on a brick face stays visible.
        private const int WallTextOrder = -9;
        // Receivers that run without a link (an always-on platform) still need a logic asset.
        private const string DefaultLogicPath = "Assets/_Project/Data/Settings/Logic_Or.asset";
        // Pit.prefab's trigger is 40 × 2 tiles; it is stretched to the level width and hung just below it.
        private const float PitPrefabWidth = 40f;
        private const float PitCentreY = -1f;
        // A moving platform is 3 × 0.5 tiles, drawn as 3 letters with its top on the top of the cells.
        private const int PlatformWidth = 3;
        private const float PlatformHalfThickness = 0.25f;
        private const string BackgroundPrefabPath = "Assets/_Project/Prefabs/Level/Background_Undercity.prefab";
        private const string SkylineBackgroundPrefabPath = "Assets/_Project/Prefabs/Level/Background_Skyline.prefab";
        private const string LandmarkSheetPath = "Assets/_Project/Art/Sprites/Environment/spr_skyline_landmark.png";
        private const string LandmarkKinds = "OU";
        private const float PixelsPerUnit = 16f;
        // Landmark towers sit just behind the Ground tilemap (-10), in front of Decor (-20): roofs in front of
        // them hide the foot of a tower that stands on one.
        private const int LandmarkSortingOrder = -15;
        // Thickness of a tower's one-way roof collider: more than Wren falls in one tick (18 u/s × 0.02 s).
        private const float LandmarkRoofThickness = 0.5f;
        // Only the roof is solid, and only from above (≤ 80° from straight up, so the sides never block).
        private const float LandmarkRoofArc = 160f;

        // Wren stands with her collider centre half her height (2.875 / 2) above the floor.
        private const float WrenHalfHeight = 1.4375f;
        // Plates and buttons are a quarter tile thick and lie on the floor.
        private const float PlateHalfThickness = 0.125f;
        // The exit gate art (task 4.1c) is 1.75 × 3.5 tiles, its bottom on the floor. The gate's root stays one
        // tile above the floor (where the old 2-tile gate had its centre), so scenes built before 4.1c need no rebuild.
        private const float ExitGateHalfWidth = 0.875f;
        private const int ExitGateCellsTall = 4;
        // Spikes are half a tile tall.
        private const float SpikeHalfHeight = 0.25f;
        // Cinemachine keeps Wren a little below the centre of the screen (Screen Position Y 0.1 of 13.5 tiles).
        private const float CameraAboveWren = 1.35f;
        private const float ViewHalfWidth = 12f;
        private const float ViewHalfHeight = 6.75f;
        // Where the background sat relative to the camera's start in Level_1-2, so the parallax lines up the same.
        private static readonly Vector2 BackgroundFromCamera = new Vector2(19.2264f, 0.1458f);

        /// <summary>Ground tile and background of one zone.</summary>
        private struct ZoneArt
        {
            public string GroundTile;
            /// <summary>Second ground ('=' in a blueprint), or null when the zone has none.</summary>
            public string TowerTile;
            /// <summary>True: support pillars are hung under floating slabs on the Decor tilemap.</summary>
            public bool AutoPillars;
            /// <summary>True: 'O' and 'U' in a blueprint are landmark towers (whole round brick towers).</summary>
            public bool Landmarks;
            public string Background;
            /// <summary>Background root position relative to the camera's start.</summary>
            public Vector2 BackgroundFromCamera;
            /// <summary>False: the Undercity neon signs under the template's Props object are removed.</summary>
            public bool KeepProps;
            /// <summary>True: the LevelRig's Global Light 2D gets <see cref="LightColor"/> and <see cref="LightIntensity"/>.</summary>
            public bool SetGlobalLight;
            public Color LightColor;
            public float LightIntensity;
            /// <summary>True: the LevelRig's Background Light 2D gets <see cref="BackgroundLightColor"/> and its intensity (task 3.6).</summary>
            public bool SetBackgroundLight;
            public Color BackgroundLightColor;
            public float BackgroundLightIntensity;
            /// <summary>Profile for the LevelRig's Global Volume, or null to keep the prefab's vol_Undercity (task 3.6).</summary>
            public string VolumeProfile;
        }

        // Skyline is lit by a warm dusk sky: brighter and pinker than the Undercity's blue 8C88B8 at 0.7.
        private static readonly Color SkylineLightColor = new Color32(235, 215, 235, 255);
        private const float SkylineLightIntensity = 0.85f;
        private const string GlobalLightName = "Global Light 2D";
        private const string BackgroundLightName = "Background Light 2D";
        private const string GlobalVolumeName = "Global Volume";

        // Chronos Tower (Khu 3, task 3.6): the same rooftop art under a cold, steady light, as if the frozen
        // time inside the tower drained the sunset out of it. Wren's warm Aura Light and the echoes' cyan glow
        // are unchanged, so both read clearly against it. Values from the task 3.6 mock-up; the background was made colder after the first look in Sandbox_Tower.
        private static readonly Color TowerLightColor = new Color32(200, 210, 245, 255);
        private const float TowerLightIntensity = 0.95f;
        // The city far below goes night blue: its red walls fall into shadow and the white windows stay lit.
        private static readonly Color TowerBackgroundLightColor = new Color32(104, 144, 224, 255);
        private const float TowerBackgroundLightIntensity = 0.8f;

        private static ZoneArt ArtOf(LevelZone zone)
        {
            switch (zone)
            {
                case LevelZone.Skyline:
                    // Background_Skyline's layers are placed around its root, so the root sits on the camera.
                    return new ZoneArt
                    {
                        GroundTile = SkylineGroundTilePath, TowerTile = SkylineTowerTilePath, AutoPillars = true, Landmarks = true,
                        Background = SkylineBackgroundPrefabPath,
                        BackgroundFromCamera = Vector2.zero, KeepProps = false,
                        SetGlobalLight = true, LightColor = SkylineLightColor, LightIntensity = SkylineLightIntensity,
                    };
                case LevelZone.Tower:
                    return new ZoneArt
                    {
                        GroundTile = SkylineGroundTilePath, TowerTile = SkylineTowerTilePath, AutoPillars = true, Landmarks = true,
                        Background = SkylineBackgroundPrefabPath,
                        BackgroundFromCamera = Vector2.zero, KeepProps = false,
                        SetGlobalLight = true, LightColor = TowerLightColor, LightIntensity = TowerLightIntensity,
                        SetBackgroundLight = true, BackgroundLightColor = TowerBackgroundLightColor,
                        BackgroundLightIntensity = TowerBackgroundLightIntensity,
                        VolumeProfile = TowerVolumeBuilder.ProfilePath,
                    };
                default:
                    return new ZoneArt { GroundTile = GroundTilePath, Background = BackgroundPrefabPath, BackgroundFromCamera = BackgroundFromCamera, KeepProps = true };
            }
        }

        // Objects of the template level that a new layout replaces.
        private static readonly string[] RemovedPrefabPaths =
        {
            DoorPrefabPath, PlatePrefabPath, ButtonPrefabPath, LeverPrefabPath, TerminalPrefabPath,
            FragmentPrefabPath, SpikePrefabPath, PitPrefabPath, NeonPrefabPath,
            PlatformPrefabPath, LaserPrefabPath, TurretPrefabPath, DronePrefabPath, CopPrefabPath,
            EggTurretPrefabPath, CruiserPrefabPath,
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
            public GameObject Pit;
            public GameObject Platform;
            public GameObject Laser;
            public GameObject Turret;
            public GameObject Drone;
            public GameObject Cop;
            public GameObject EggTurret;
            public GameObject Cruiser;
        }

        [MenuItem("EchoGame/Level/Build Graybox Levels")]
        private static void BuildUndercity()
        {
            BuildSet(UndercityBlueprints.All);
        }

        [MenuItem("EchoGame/Level/Build Skyline Levels")]
        private static void BuildSkyline()
        {
            BuildSet(SkylineBlueprints.All);
        }

        [MenuItem("EchoGame/Level/Build Tower Levels")]
        private static void BuildTower()
        {
            BuildSet(TowerBlueprints.All);
        }

        private static void BuildSet(LevelBlueprint[] blueprints)
        {
            var prefabs = new Prefabs
            {
                Door = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath),
                Plate = AssetDatabase.LoadAssetAtPath<GameObject>(PlatePrefabPath),
                Button = AssetDatabase.LoadAssetAtPath<GameObject>(ButtonPrefabPath),
                Lever = AssetDatabase.LoadAssetAtPath<GameObject>(LeverPrefabPath),
                Terminal = AssetDatabase.LoadAssetAtPath<GameObject>(TerminalPrefabPath),
                Fragment = AssetDatabase.LoadAssetAtPath<GameObject>(FragmentPrefabPath),
                Spike = AssetDatabase.LoadAssetAtPath<GameObject>(SpikePrefabPath),
                Pit = AssetDatabase.LoadAssetAtPath<GameObject>(PitPrefabPath),
                Platform = AssetDatabase.LoadAssetAtPath<GameObject>(PlatformPrefabPath),
                Laser = AssetDatabase.LoadAssetAtPath<GameObject>(LaserPrefabPath),
                Turret = AssetDatabase.LoadAssetAtPath<GameObject>(TurretPrefabPath),
                Drone = AssetDatabase.LoadAssetAtPath<GameObject>(DronePrefabPath),
                Cop = AssetDatabase.LoadAssetAtPath<GameObject>(CopPrefabPath),
                EggTurret = AssetDatabase.LoadAssetAtPath<GameObject>(EggTurretPrefabPath),
                Cruiser = AssetDatabase.LoadAssetAtPath<GameObject>(CruiserPrefabPath),
            };
            bool hasTemplate = AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null;
            if (!hasTemplate || prefabs.Door == null || prefabs.Plate == null || prefabs.Button == null
                || prefabs.Lever == null || prefabs.Terminal == null || prefabs.Fragment == null || prefabs.Spike == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing files. Needed:\n- " + TemplateScenePath
                    + "\n- the Door, PressurePlate, TimedButton, Lever, Terminal, MemoryFragment and Spike prefabs.", "OK");
                return;
            }

            var problems = new List<string>();
            foreach (LevelBlueprint blueprint in blueprints)
            {
                Validate(blueprint, problems);
                ValidateObjects(blueprint, prefabs, problems);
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
                if (!Build(blueprint, prefabs))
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
            string folder = string.IsNullOrEmpty(blueprint.SceneFolder) ? SceneFolder : blueprint.SceneFolder;
            return folder + blueprint.SceneName + ".unity";
        }

        /// <summary>
        /// The exit gate (task 4.1c) must not overlap a block, door or anything else: every cell it covers, from the
        /// X row up, must be empty ('.'). Rows above the top of the layout count as open sky.
        /// </summary>
        private static void ValidateExitSpace(LevelBlueprint blueprint, List<string> problems)
        {
            string[] rows = blueprint.Rows;
            for (int row = 0; row < rows.Length; row++)
            {
                int x = rows[row].IndexOf('X');
                if (x < 0)
                {
                    continue;
                }

                float centre = x + 0.5f + blueprint.ExitOffsetX;
                int first = Mathf.FloorToInt(centre - ExitGateHalfWidth);
                int last = Mathf.CeilToInt(centre + ExitGateHalfWidth) - 1;
                for (int up = 0; up < ExitGateCellsTall; up++)
                {
                    int r = row - up;
                    if (r < 0)
                    {
                        break;
                    }

                    for (int column = first; column <= last; column++)
                    {
                        char c = column >= 0 && column < rows[r].Length ? rows[r][column] : '#';
                        if (c != '.' && c != 'X')
                        {
                            problems.Add($"{blueprint.SceneName}: the exit gate needs {ExitGateCellsTall} empty rows over "
                                + $"columns {first}-{last} from the X row up; found '{c}' at column {column}, row {r}.");
                            return;
                        }
                    }
                }

                return;
            }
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
            else
            {
                ValidateExitSpace(blueprint, problems);
            }

            if (AssetDatabase.LoadAssetAtPath<LevelDataSO>(blueprint.LevelDataPath) == null)
            {
                problems.Add(name + ": missing " + blueprint.LevelDataPath);
            }

            ZoneArt art = ArtOf(blueprint.Zone);
            string hint = blueprint.Zone != LevelZone.Undercity ? " (run EchoGame → Art → Build Skyline Tiles first)" : string.Empty;
            if (AssetDatabase.LoadAssetAtPath<TileBase>(art.GroundTile) == null)
            {
                problems.Add(name + ": missing ground tile " + art.GroundTile + hint);
            }

            bool usesTower = false;
            foreach (string row in blueprint.Rows)
            {
                usesTower |= row.IndexOf('=') >= 0;
            }

            if (usesTower && art.TowerTile == null)
            {
                problems.Add(name + ": '=' (tower ground) only exists in the Skyline and Tower zones.");
            }
            else if (usesTower && AssetDatabase.LoadAssetAtPath<TileBase>(art.TowerTile) == null)
            {
                problems.Add(name + ": missing tower tile " + art.TowerTile + hint);
            }

            if (art.VolumeProfile != null && AssetDatabase.LoadAssetAtPath<VolumeProfile>(art.VolumeProfile) == null)
            {
                problems.Add(name + ": missing " + art.VolumeProfile + " (run EchoGame → Art → Build Tower Volume first)");
            }

            var towerProblems = new List<string>();
            List<LandmarkTowerPlanner.Tower> landmarks = LandmarkTowerPlanner.Find(blueprint.Rows, LandmarkKinds, towerProblems);
            foreach (string problem in towerProblems)
            {
                problems.Add(name + ": " + problem);
            }

            if (landmarks.Count > 0 && !art.Landmarks)
            {
                problems.Add(name + ": 'O' and 'U' (landmark towers) only exist in the Skyline and Tower zones.");
            }
        }

        /// <summary>
        /// Task 3.5 objects: every lowercase letter must be described once in Platforms, Lasers or Enemies,
        /// platforms are drawn exactly 3 wide, and the prefabs they need exist.
        /// </summary>
        private static void ValidateObjects(LevelBlueprint blueprint, Prefabs prefabs, List<string> problems)
        {
            string name = blueprint.SceneName;
            var used = new HashSet<char>();
            foreach (string row in blueprint.Rows)
            {
                foreach (char c in row)
                {
                    if (c >= 'a' && c <= 'z')
                    {
                        used.Add(c);
                    }
                }
            }

            foreach (char c in used)
            {
                int described = (FindPlatform(blueprint, c, out _) ? 1 : 0) + (FindLaser(blueprint, c, out _) ? 1 : 0)
                    + (FindEnemy(blueprint, c, out _) ? 1 : 0);
                if (described != 1)
                {
                    problems.Add($"{name}: '{c}' must be described exactly once in Platforms, Lasers or Enemies.");
                }
            }

            foreach (PlatformSpec platform in blueprint.Platforms)
            {
                if (prefabs.Platform == null)
                {
                    problems.Add(name + ": missing " + PlatformPrefabPath);
                }

                if (platform.Points == null || platform.Points.Length < 2)
                {
                    problems.Add($"{name}: platform '{platform.Key}' needs at least two stops.");
                }

                for (int row = 0; row < blueprint.Rows.Length; row++)
                {
                    string line = blueprint.Rows[row];
                    for (int x = 0; x < line.Length; x++)
                    {
                        if (line[x] == platform.Key && (x == 0 || line[x - 1] != platform.Key) && RunLength(line, x) != PlatformWidth)
                        {
                            problems.Add($"{name}: platform '{platform.Key}' must be drawn {PlatformWidth} letters wide.");
                        }
                    }
                }
            }

            if (blueprint.Lasers.Length > 0 && prefabs.Laser == null)
            {
                problems.Add(name + ": missing " + LaserPrefabPath);
            }

            foreach (EnemySpec enemy in blueprint.Enemies)
            {
                if (EnemyPrefab(prefabs, enemy.Kind) == null)
                {
                    problems.Add($"{name}: missing the {enemy.Kind} prefab (Prefabs/Enemies).");
                }
            }

            foreach (PropSpec prop in blueprint.Props)
            {
                if (prop.Kind == PropKind.WallText)
                {
                    if (FindPropFont() == null)
                    {
                        problems.Add($"{name}: wall text needs a TMP font in {PropFontFolder}.");
                    }
                }
                else if (AssetDatabase.LoadAssetAtPath<GameObject>(PropPrefabPath(prop)) == null)
                {
                    problems.Add($"{name}: missing {PropPrefabPath(prop)} (run EchoGame → Level → Build Neon Sign And Traffic Light Prefabs).");
                }
            }

            int bottom = blueprint.Rows.Length - 1;
            if (prefabs.Pit == null && blueprint.Rows[bottom].IndexOf('.') >= 0)
            {
                problems.Add(name + ": a gap reaches the bottom row but " + PitPrefabPath + " is missing.");
            }
        }

        private static int RunLength(string line, int x)
        {
            int length = 0;
            while (x + length < line.Length && line[x + length] == line[x])
            {
                length++;
            }

            return length;
        }

        private static bool FindPlatform(LevelBlueprint blueprint, char key, out PlatformSpec found)
        {
            foreach (PlatformSpec spec in blueprint.Platforms)
            {
                if (spec.Key == key)
                {
                    found = spec;
                    return true;
                }
            }

            found = default;
            return false;
        }

        private static bool FindLaser(LevelBlueprint blueprint, char key, out LaserSpec found)
        {
            foreach (LaserSpec spec in blueprint.Lasers)
            {
                if (spec.Key == key)
                {
                    found = spec;
                    return true;
                }
            }

            found = default;
            return false;
        }

        private static bool FindEnemy(LevelBlueprint blueprint, char key, out EnemySpec found)
        {
            foreach (EnemySpec spec in blueprint.Enemies)
            {
                if (spec.Key == key)
                {
                    found = spec;
                    return true;
                }
            }

            found = default;
            return false;
        }

        private static GameObject EnemyPrefab(Prefabs prefabs, EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Turret: return prefabs.Turret;
                case EnemyKind.Drone: return prefabs.Drone;
                case EnemyKind.EggTurret: return prefabs.EggTurret;
                case EnemyKind.Cruiser: return prefabs.Cruiser;
                default: return prefabs.Cop;
            }
        }

        private static bool Build(LevelBlueprint blueprint, Prefabs prefabs)
        {
            ZoneArt art = ArtOf(blueprint.Zone);
            var tile = AssetDatabase.LoadAssetAtPath<TileBase>(art.GroundTile);
            TileBase towerTile = art.TowerTile != null ? AssetDatabase.LoadAssetAtPath<TileBase>(art.TowerTile) : null;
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
            Tilemap decor = null;
            BoxCollider2D cameraBounds = null;
            LevelManager levelManager = null;
            GameObject background = null;
            Transform props = null;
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
                            else if (tilemap.gameObject.name == "Decor")
                            {
                                decor = tilemap;
                            }
                        }

                        break;
                    case "CameraBounds":
                        cameraBounds = root.GetComponent<BoxCollider2D>();
                        break;
                    case "Lights":
                        DestroyChildren(root.transform);
                        break;
                    case "Props":
                        props = root.transform;
                        if (!art.KeepProps)
                        {
                            DestroyChildren(root.transform);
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

            background = SwapBackground(scene, background, art);
            Transform rig = levelManager.transform.root;
            if (art.SetGlobalLight)
            {
                SetRigLight(rig, GlobalLightName, art.LightColor, art.LightIntensity);
            }

            if (art.SetBackgroundLight)
            {
                SetRigLight(rig, BackgroundLightName, art.BackgroundLightColor, art.BackgroundLightIntensity);
            }

            if (art.VolumeProfile != null)
            {
                SetVolumeProfile(rig, AssetDatabase.LoadAssetAtPath<VolumeProfile>(art.VolumeProfile));
            }
            int width = blueprint.Rows[0].Length;
            int height = blueprint.Rows.Length;
            var puzzle = new GameObject("Puzzle").transform;
            var narrative = new GameObject("Narrative").transform;
            var hazards = new GameObject("Hazards").transform;
            Transform enemies = blueprint.Enemies.Length > 0 ? new GameObject("Enemies").transform : null;
            // Sources and receivers (doors, platforms, lasers) by their layout character, to wire the links afterwards.
            var sources = new Dictionary<char, List<SignalSource>>();
            var doors = new Dictionary<char, List<SignalReceiver>>();
            var groundCells = new List<Vector3Int>();
            var towerCells = new List<Vector3Int>();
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
                        case '=':
                            towerCells.Add(new Vector3Int(x, y, 0));
                            break;
                        case 'S':
                            start = new Vector2(x + 0.5f, y + WrenHalfHeight);
                            break;
                        case 'X':
                            // The gate's root sits one tile above the floor; the 3.5-tile art stands on the floor.
                            exit = new Vector2(x + 0.5f + blueprint.ExitOffsetX, y + 1f);
                            break;
                        case 'P':
                        case 'Q':
                        case 'R':
                        case 'W':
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
                                AddReceiver(doors, c, door.GetComponent<Door>());
                            }
                            else if (c >= 'a' && c <= 'z')
                            {
                                PlaceObject(blueprint, prefabs, row, x, y, puzzle, enemies, levelManager, doors);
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
            if (towerCells.Count > 0)
            {
                var towers = new TileBase[towerCells.Count];
                for (int i = 0; i < towers.Length; i++)
                {
                    towers[i] = towerTile;
                }

                ground.SetTiles(towerCells.ToArray(), towers);
            }

            if (art.Landmarks)
            {
                PlaceLandmarks(scene, blueprint, ground);
            }

            ground.CompressBounds();
            if (art.AutoPillars)
            {
                if (decor != null)
                {
                    PlacePillars(blueprint, decor);
                }
                else
                {
                    Debug.LogWarning($"[Level] {TemplateScenePath} has no Grid/Decor tilemap; {blueprint.SceneName} gets no pillars.");
                }
            }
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
            PlaceKillZone(blueprint, prefabs, hazards);
            PlaceProps(scene, blueprint, props);

            // LevelRig: level data, Wren's start, exit gate, camera start.
            SetObject(levelManager, "_levelData", AssetDatabase.LoadAssetAtPath<LevelDataSO>(blueprint.LevelDataPath));
            PlayerController player = rig.GetComponentInChildren<PlayerController>(true);
            MoveInstance(player.transform, start);
            ExitGate gate = rig.GetComponentInChildren<ExitGate>(true);
            MoveInstance(gate.transform, exit);
            if (blueprint.HasEnding)
            {
                EndingSceneBuilder.Add(scene, rig, levelManager, player, exit, height);
            }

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
                MoveInstance(background.transform, cameraStart + art.BackgroundFromCamera);
            }

            if (blueprint.AddDesyncTest)
            {
                AddDesyncTest(scene, rig, levelManager, player);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError($"[Level] Could not save {scenePath}.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Adds the 1.13 desync tool (DesyncTestRunner, ⋮ → Start Desync Test) to a test scene, wired to the rig,
        /// so a rebuilt test scene can be measured straight away.
        /// </summary>
        private static void AddDesyncTest(Scene scene, Transform rig, LevelManager levelManager, PlayerController player)
        {
            var go = new GameObject("DesyncTest");
            SceneManager.MoveGameObjectToScene(go, scene);
            var runner = go.AddComponent<DesyncTestRunner>();
            SetObject(runner, "_levelManager", levelManager);
            SetObject(runner, "_player", player);
            SetObject(runner, "_recorder", rig.GetComponentInChildren<CommandRecorder>(true));
            SetObject(runner, "_echoManager", rig.GetComponentInChildren<EchoManager>(true));
        }

        /// <summary>
        /// Menu EchoGame → Level → Add Desync Test To Open Level (task 3.5): adds the same wired DesyncTest object to
        /// the level that is open, to measure echo drift in a real level. Delete it before saving the scene.
        /// </summary>
        [MenuItem("EchoGame/Level/Add Desync Test To Open Level")]
        private static void AddDesyncTestToOpenLevel()
        {
            const string title = "Add Desync Test To Open Level";
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog(title, "Leave Play Mode first.", "OK");
                return;
            }

            var existing = Object.FindFirstObjectByType<DesyncTestRunner>(FindObjectsInactive.Include);
            if (existing != null)
            {
                Selection.activeGameObject = existing.gameObject;
                EditorUtility.DisplayDialog(title, "This scene already has " + existing.name + ".", "OK");
                return;
            }

            var levelManager = Object.FindFirstObjectByType<LevelManager>(FindObjectsInactive.Include);
            if (levelManager == null)
            {
                EditorUtility.DisplayDialog(title, "Open a level scene (with a LevelRig) first.", "OK");
                return;
            }

            Scene scene = levelManager.gameObject.scene;
            Transform rig = levelManager.transform.root;
            AddDesyncTest(scene, rig, levelManager, rig.GetComponentInChildren<PlayerController>(true));
            Selection.activeGameObject = Object.FindFirstObjectByType<DesyncTestRunner>(FindObjectsInactive.Include).gameObject;
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Level] Added DesyncTest to " + scene.name + ". Delete it before you save the scene.");
        }

        /// <summary>Hangs support pillars under the floating rooftop slabs ('#') of a Skyline level (Decor, no collider).</summary>
        private static void PlacePillars(LevelBlueprint blueprint, Tilemap decor)
        {
            string[] rows = blueprint.Rows;
            int width = rows[0].Length;
            int height = rows.Length;
            List<SupportPillarPlanner.Placement> plan = SupportPillarPlanner.Plan(width, height, (x, y) =>
            {
                if (x < 0 || x >= width || y < 0 || y >= height)
                {
                    return SupportPillarPlanner.Cell.Empty;
                }

                int row = height - 1 - y;
                char c = rows[row][x];
                switch (c)
                {
                    case '.': return SupportPillarPlanner.Cell.Empty;
                    case '#': return SupportPillarPlanner.Cell.Slab;
                    case '=': return SupportPillarPlanner.Cell.Solid;
                    case 'O':
                    case 'U':
                        // A landmark tower's roof can carry a pillar; its body is see-through, so none crosses it.
                        return row == 0 || rows[row - 1][x] != c ? SupportPillarPlanner.Cell.Solid : SupportPillarPlanner.Cell.Blocked;
                    default: return SupportPillarPlanner.Cell.Blocked;
                }
            });

            var tiles = new Dictionary<SupportPillarPlanner.Piece, TileBase>();
            foreach (SupportPillarPlanner.Placement placement in plan)
            {
                if (!tiles.TryGetValue(placement.Piece, out TileBase pieceTile))
                {
                    pieceTile = AssetDatabase.LoadAssetAtPath<TileBase>(SkylineTileBuilder.DecorTilePath(placement.Piece));
                    tiles.Add(placement.Piece, pieceTile);
                }

                if (pieceTile == null)
                {
                    Debug.LogWarning($"[Level] {SkylineTileBuilder.DecorTilePath(placement.Piece)} not found; run EchoGame → Art → Build Skyline Tiles.");
                    return;
                }

                decor.SetTile(new Vector3Int(placement.X, placement.Y, 0), pieceTile);
            }

            EditorUtility.SetDirty(decor);
        }

        /// <summary>Sprites of one landmark tower kind in spr_skyline_landmark and where the floor line is.</summary>
        private struct LandmarkArt
        {
            public string Cap;
            public string Body;
            /// <summary>Pixels of roof (the back of the rim) drawn above the line Wren stands on.</summary>
            public int RoofAbovePx;

            public LandmarkArt(string cap, string body, int roofAbovePx)
            {
                Cap = cap;
                Body = body;
                RoofAbovePx = roofAbovePx;
            }
        }

        private static LandmarkArt LandmarkArtOf(char kind)
        {
            return kind == 'U'
                ? new LandmarkArt("spr_skyline_landmark_dome_cap", "spr_skyline_landmark_dome_body", 4)
                : new LandmarkArt("spr_skyline_landmark_cylinder_cap", "spr_skyline_landmark_cylinder_body", 6);
        }

        /// <summary>
        /// Builds the landmark towers ('O' cylinder, 'U' domed roof) of a Skyline level under a 'Landmarks' root.
        /// A tower stands behind the play space: Wren walks through its body, and only its roof is ground, one-way
        /// (a BoxCollider2D with a PlatformEffector2D on the Ground layer), so she can jump up onto it from below.
        /// Art: the roof cap on the top row and brick courses repeated down to the tower's foot, with the Ground
        /// tilemap's material so the zone light applies.
        /// </summary>
        private static void PlaceLandmarks(Scene scene, LevelBlueprint blueprint, Tilemap ground)
        {
            var sprites = new Dictionary<string, Sprite>();
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(LandmarkSheetPath))
            {
                if (asset is Sprite sprite)
                {
                    sprites[sprite.name] = sprite;
                }
            }

            var groundRenderer = ground.GetComponent<TilemapRenderer>();
            PhysicsMaterial2D groundMaterial = ground.TryGetComponent(out CompositeCollider2D groundComposite)
                ? groundComposite.sharedMaterial
                : ground.TryGetComponent(out TilemapCollider2D groundCollider) ? groundCollider.sharedMaterial : null;
            var root = new GameObject("Landmarks").transform;
            SceneManager.MoveGameObjectToScene(root.gameObject, scene);
            foreach (LandmarkTowerPlanner.Tower tower in LandmarkTowerPlanner.Find(blueprint.Rows, LandmarkKinds, null))
            {
                LandmarkArt art = LandmarkArtOf(tower.Kind);
                if (!sprites.TryGetValue(art.Cap, out Sprite cap) || !sprites.TryGetValue(art.Body, out Sprite body))
                {
                    Debug.LogWarning($"[Level] {LandmarkSheetPath} is missing {art.Cap} or {art.Body}; {blueprint.SceneName} gets colliders but no tower art.");
                    return;
                }

                var towerRoot = new GameObject($"Landmark_{tower.Kind}_{tower.X}").transform;
                towerRoot.SetParent(root, false);
                float centreX = tower.X + LandmarkTowerPlanner.Width * 0.5f;
                AddLandmarkRoof(towerRoot, centreX, tower.TopY + 1f, ground.gameObject.layer, groundMaterial);
                float top = tower.TopY + 1f + art.RoofAbovePx / PixelsPerUnit;
                top = AddLandmarkPart(towerRoot, "Roof", cap, centreX, top, groundRenderer);
                // Down to the foot cell; a tower standing on the level's bottom row runs one course further down.
                float foot = tower.BottomY == 0 ? -body.rect.height / PixelsPerUnit : tower.BottomY;
                int course = 0;
                while (top > foot)
                {
                    top = AddLandmarkPart(towerRoot, "Course_" + course++, body, centreX, top, groundRenderer);
                }
            }
        }

        // One-way roof: static collider on the Ground layer, solid only when landed on from above.
        // CharacterMotor ignores it as ground until Wren's feet are above it (see its PickGround).
        private static void AddLandmarkRoof(Transform tower, float centreX, float top, int layer, PhysicsMaterial2D material)
        {
            var go = new GameObject("Roof_OneWay");
            go.layer = layer;
            go.transform.SetParent(tower, false);
            go.transform.position = new Vector3(centreX, top - LandmarkRoofThickness * 0.5f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(LandmarkTowerPlanner.Width, LandmarkRoofThickness);
            box.sharedMaterial = material;
            box.usedByEffector = true;
            var effector = go.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = LandmarkRoofArc;
            effector.useColliderMask = false;
        }

        // Places one sprite (centre pivot) with its top edge at top; returns its bottom edge.
        private static float AddLandmarkPart(Transform parent, string name, Sprite sprite, float centreX, float top, TilemapRenderer groundRenderer)
        {
            float height = sprite.rect.height / PixelsPerUnit;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(centreX, top - height * 0.5f, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            if (groundRenderer != null)
            {
                renderer.sharedMaterial = groundRenderer.sharedMaterial;
                renderer.sortingLayerID = groundRenderer.sortingLayerID;
            }

            renderer.sortingOrder = LandmarkSortingOrder;
            return top - height;
        }

        // Light2D is set by property name (written before this assembly referenced URP in task 3.6).
        private static void SetRigLight(Transform rig, string lightName, Color color, float intensity)
        {
            foreach (Behaviour behaviour in rig.GetComponentsInChildren<Behaviour>(true))
            {
                if (behaviour == null || behaviour.GetType().Name != "Light2D" || behaviour.gameObject.name != lightName)
                {
                    continue;
                }

                var serialized = new SerializedObject(behaviour);
                serialized.FindProperty("m_Color").colorValue = color;
                serialized.FindProperty("m_Intensity").floatValue = intensity;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(behaviour);
                return;
            }

            Debug.LogWarning($"[Level] No '{lightName}' found in the LevelRig; the light was not changed.");
        }

        /// <summary>Points the LevelRig's Global Volume at the zone's profile (a prefab override in this scene only).</summary>
        private static void SetVolumeProfile(Transform rig, VolumeProfile profile)
        {
            foreach (Volume volume in rig.GetComponentsInChildren<Volume>(true))
            {
                if (volume.gameObject.name != GlobalVolumeName)
                {
                    continue;
                }

                volume.sharedProfile = profile;
                PrefabUtility.RecordPrefabInstancePropertyModifications(volume);
                return;
            }

            Debug.LogWarning($"[Level] No '{GlobalVolumeName}' found in the LevelRig; the volume was not changed.");
        }

        private static void DestroyChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(parent.GetChild(i).gameObject);
            }
        }

        /// <summary>
        /// Replaces the template's background with the zone's one. Until the zone's prefab exists the template's
        /// background stays, with a warning, so a level can be built before its background is made.
        /// </summary>
        private static GameObject SwapBackground(Scene scene, GameObject current, ZoneArt art)
        {
            if (art.Background == BackgroundPrefabPath)
            {
                return current;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(art.Background);
            if (prefab == null)
            {
                Debug.LogWarning($"[Level] {art.Background} not found yet; {scene.name} keeps the Undercity background.");
                return current;
            }

            if (current != null)
            {
                Object.DestroyImmediate(current);
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = prefab.name;
            return instance;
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

        private static void WireDoors(LevelBlueprint blueprint, Dictionary<char, List<SignalReceiver>> doors,
            Dictionary<char, List<SignalSource>> sources)
        {
            foreach (DoorLink link in blueprint.Links)
            {
                if (!doors.TryGetValue(link.Door, out List<SignalReceiver> linkedDoors))
                {
                    Debug.LogWarning($"[Level] {blueprint.SceneName}: no door, platform or laser '{link.Door}' in the layout.");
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
                        Debug.LogWarning($"[Level] {blueprint.SceneName}: '{link.Door}' listens to '{c}', which is not in the layout.");
                    }
                }

                var logic = AssetDatabase.LoadAssetAtPath<ActivationLogicSO>(link.Logic);
                foreach (SignalReceiver door in linkedDoors)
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

            var defaultLogic = AssetDatabase.LoadAssetAtPath<ActivationLogicSO>(DefaultLogicPath);
            foreach (KeyValuePair<char, List<SignalReceiver>> pair in doors)
            {
                bool isLinked = false;
                foreach (DoorLink link in blueprint.Links)
                {
                    isLinked |= link.Door == pair.Key;
                }

                if (isLinked)
                {
                    continue;
                }

                // Unlinked: give it the OR logic with no sources, so it starts off (or always on) without errors.
                foreach (SignalReceiver receiver in pair.Value)
                {
                    SetObject(receiver, "_logic", defaultLogic);
                }

                bool alwaysOn = FindPlatform(blueprint, pair.Key, out PlatformSpec platform) && platform.AlwaysOn;
                if (!alwaysOn)
                {
                    Debug.LogWarning($"[Level] {blueprint.SceneName}: '{pair.Key}' has no link and will never switch on.");
                }
            }
        }

        private static void AddReceiver(Dictionary<char, List<SignalReceiver>> receivers, char c, SignalReceiver receiver)
        {
            if (!receivers.TryGetValue(c, out List<SignalReceiver> list))
            {
                list = new List<SignalReceiver>();
                receivers.Add(c, list);
            }

            list.Add(receiver);
        }

        /// <summary>
        /// Places the task 3.5 object a lowercase letter stands for: a moving platform (on the leftmost of its
        /// 3 letters), a vertical laser (on the top of its run) or an enemy.
        /// </summary>
        private static void PlaceObject(LevelBlueprint blueprint, Prefabs prefabs, int row, int x, int y,
            Transform puzzle, Transform enemies, LevelManager levelManager, Dictionary<char, List<SignalReceiver>> receivers)
        {
            char c = blueprint.Rows[row][x];
            string line = blueprint.Rows[row];
            if (FindPlatform(blueprint, c, out PlatformSpec platform))
            {
                if (x > 0 && line[x - 1] == c)
                {
                    return;
                }

                GameObject go = Place(prefabs.Platform, puzzle, "MovingPlatform_" + c, x + PlatformWidth * 0.5f, y + 1f - PlatformHalfThickness);
                var serialized = new SerializedObject(go.GetComponent<MovingPlatform>());
                SerializedProperty points = serialized.FindProperty("_points");
                points.arraySize = platform.Points.Length;
                for (int i = 0; i < platform.Points.Length; i++)
                {
                    points.GetArrayElementAtIndex(i).vector2Value = platform.Points[i];
                }

                serialized.FindProperty("_mode").intValue = (int)platform.Mode;
                serialized.FindProperty("_alwaysOn").boolValue = platform.AlwaysOn;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AddReceiver(receivers, c, go.GetComponent<MovingPlatform>());
                return;
            }

            if (FindLaser(blueprint, c, out LaserSpec laser))
            {
                if (!IsDoorTop(blueprint, row, x))
                {
                    return;
                }

                int length = DoorLength(blueprint, row, x);
                GameObject go = Place(prefabs.Laser, puzzle, "LaserBarrier_" + c, x + 0.5f, y + 1f - length * 0.5f);
                go.transform.localScale = new Vector3(1f, length, 1f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
                var serialized = new SerializedObject(go.GetComponent<LaserBarrier>());
                serialized.FindProperty("_invert").boolValue = laser.Invert;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AddReceiver(receivers, c, go.GetComponent<LaserBarrier>());
                return;
            }

            if (!FindEnemy(blueprint, c, out EnemySpec enemy))
            {
                return;
            }

            // Turrets, egg turrets and cops stand with their root on the floor; a drone's and a cruiser's root
            // is their centre (task 3.7: the cruiser's letter marks the middle of the car).
            float enemyY = enemy.Kind == EnemyKind.Drone || enemy.Kind == EnemyKind.Cruiser ? y + 0.5f : y;
            GameObject instance = Place(EnemyPrefab(prefabs, enemy.Kind), enemies, enemy.Kind + "_" + c, x + 0.5f, enemyY);
            EnemyBrain brain = instance.GetComponent<EnemyBrain>();
            var brainSerialized = new SerializedObject(brain);
            brainSerialized.FindProperty("_levelManager").objectReferenceValue = levelManager;
            brainSerialized.FindProperty("_startsFacingRight").boolValue = enemy.FacesRight;
            switch (enemy.Kind)
            {
                case EnemyKind.Turret:
                    brainSerialized.FindProperty("_periodSeconds").floatValue = enemy.PeriodSeconds;
                    brainSerialized.FindProperty("_firstShotSeconds").floatValue = enemy.FirstShotSeconds;
                    break;
                case EnemyKind.Drone:
                    Vector2[] stops = enemy.Points != null && enemy.Points.Length > 0 ? enemy.Points : new[] { Vector2.zero };
                    SerializedProperty points = brainSerialized.FindProperty("_points");
                    points.arraySize = stops.Length;
                    for (int i = 0; i < stops.Length; i++)
                    {
                        points.GetArrayElementAtIndex(i).vector2Value = stops[i];
                    }

                    break;
                case EnemyKind.Cop:
                    brainSerialized.FindProperty("_patrolLeft").floatValue = enemy.PatrolLeft;
                    brainSerialized.FindProperty("_patrolRight").floatValue = enemy.PatrolRight;
                    break;
                case EnemyKind.Cruiser:
                    brainSerialized.FindProperty("_laneLeft").floatValue = enemy.PatrolLeft;
                    brainSerialized.FindProperty("_laneRight").floatValue = enemy.PatrolRight;
                    brainSerialized.FindProperty("_periodSeconds").floatValue = enemy.PeriodSeconds;
                    brainSerialized.FindProperty("_firstShotSeconds").floatValue = enemy.FirstShotSeconds;
                    break;
            }

            brainSerialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A gap in the bottom row is a fall: stretch one Pit kill zone under the whole level.</summary>
        private static void PlaceKillZone(LevelBlueprint blueprint, Prefabs prefabs, Transform hazards)
        {
            string bottom = blueprint.Rows[blueprint.Rows.Length - 1];
            bool open = false;
            foreach (char c in bottom)
            {
                open |= c != '#' && c != '=';
            }

            if (!open || prefabs.Pit == null)
            {
                return;
            }

            float width = bottom.Length;
            GameObject pit = Place(prefabs.Pit, hazards, "Pit_Bottom", width * 0.5f, PitCentreY);
            pit.transform.localScale = new Vector3((width + 4f) / PitPrefabWidth, 1f, 1f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pit.transform);
        }

        private static string PropPrefabPath(PropSpec prop)
        {
            return prop.Kind == PropKind.TrafficLight ? SignFolder + "TrafficLight.prefab" : SignFolder + "NeonSign_" + prop.Name + ".prefab";
        }

        private static TMP_FontAsset FindPropFont()
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { PropFontFolder });
            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }

        /// <summary>
        /// Puts the blueprint's decoration under the scene's Props object (created if the template has none), so a
        /// rebuilt level keeps its signs. Wall texts are TextMeshPro objects in front of the ground.
        /// </summary>
        private static void PlaceProps(Scene scene, LevelBlueprint blueprint, Transform props)
        {
            if (blueprint.Props.Length == 0)
            {
                return;
            }

            if (props == null)
            {
                var root = new GameObject("Props");
                SceneManager.MoveGameObjectToScene(root, scene);
                props = root.transform;
            }

            var counts = new Dictionary<string, int>();
            foreach (PropSpec prop in blueprint.Props)
            {
                string baseName = prop.Kind == PropKind.WallText ? "WallText" : System.IO.Path.GetFileNameWithoutExtension(PropPrefabPath(prop));
                counts.TryGetValue(baseName, out int count);
                counts[baseName] = count + 1;
                string objectName = count == 0 ? baseName : $"{baseName} ({count})";

                if (prop.Kind == PropKind.WallText)
                {
                    AddWallText(props, objectName, prop);
                    continue;
                }

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PropPrefabPath(prop));
                Place(prefab, props, objectName, prop.Position.x, prop.Position.y);
            }
        }

        private static void AddWallText(Transform parent, string objectName, PropSpec prop)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(prop.Position.x, prop.Position.y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, prop.Angle);
            var text = go.AddComponent<TextMeshPro>();
            text.font = FindPropFont();
            text.text = prop.Name;
            text.fontSize = prop.Size;
            text.color = prop.Color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(14f, 3f);
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = WallTextOrder;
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
