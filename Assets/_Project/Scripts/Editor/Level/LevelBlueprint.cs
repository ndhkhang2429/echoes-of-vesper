using EchoGame.Gameplay.Puzzle;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// One level drawn as text, one character per tile, top row first (read by LevelGrayboxBuilder).
    /// <code>
    /// #  ground tile          .  empty
    /// =  second ground: red brick tower roof (Skyline and Tower zones, task 3.4)
    /// O  landmark tower, round open-rim cylinder; U  landmark tower, domed roof (Skyline and Tower, task 3.4):
    ///    draw a 4-wide column from the roof row down to where it stands. The tower stands behind the play space:
    ///    Wren walks through its body, and its roof is a one-way platform she can jump onto from below
    /// S  Wren's start (feet on the bottom of the cell)
    /// X  exit gate            K  ARC terminal (2 tiles wide, from this cell to the right)
    /// M  Memory Fragment      ^  spike
    /// P Q R W  pressure plates (four letters so they can be wired apart; W added in task 3.8 for 3-F)
    /// T  timed button         L  lever
    /// A-H  door; a vertical run of the same letter is one door of that height
    /// Lowercase letters are the task 3.5 objects, each described once in a list below:
    ///    a platform letter (Platforms) drawn 3 wide: a moving platform, its top on the top of the cell
    ///    a laser letter (Lasers) drawn as a vertical run: a vertical laser fence of that height
    ///    an enemy letter (Enemies): a turret, egg turret or cop standing on the bottom of the cell, or a drone
    ///    or Patrol Cruiser at its centre (task 3.7)
    /// </code>
    /// Doors, platforms and lasers listen to the sources named in <see cref="Links"/>.
    /// A gap that reaches the bottom row is a fall: the builder puts a kill zone under the level.
    /// </summary>
    public sealed class LevelBlueprint
    {
        /// <summary>Scene file name, e.g. "Level_1-3". The scene goes to <see cref="SceneFolder"/>.</summary>
        public string SceneName;
        /// <summary>Folder of the scene. Empty = Scenes/Levels (task 3.4: test scenes go to Scenes/Sandbox).</summary>
        public string SceneFolder;
        /// <summary>Which zone's ground tile and background the level uses (task 3.4).</summary>
        public LevelZone Zone = LevelZone.Undercity;
        /// <summary>True: the scene gets a "DesyncTest" object with a wired DesyncTestRunner (test scenes, task 3.4).</summary>
        public bool AddDesyncTest;
        /// <summary>LevelDataSO the scene's LevelManager uses.</summary>
        public string LevelDataPath;
        /// <summary>Optional. DialogueSO of the terminal (K).</summary>
        public string TerminalDialoguePath;
        /// <summary>Optional. MemoryFragmentSO of the fragment (M).</summary>
        public string FragmentPath;
        /// <summary>Seconds every timed button (T) in this level stays on.</summary>
        public float ButtonSeconds = 3f;
        /// <summary>
        /// Moves the exit gate sideways from the centre of its X cell, in tiles (task 4.1c). The gate is 1.75 tiles
        /// wide, so in a 2-cell gap (a door on one side, a wall on the other) 0.5 centres it in the gap.
        /// </summary>
        public float ExitOffsetX;
        /// <summary>The level, top row first. Every row has the same length.</summary>
        public string[] Rows;
        /// <summary>Which sources each door, platform and laser listens to.</summary>
        public DoorLink[] Links = new DoorLink[0];
        /// <summary>Moving platforms, one per lowercase letter used for them (task 3.5).</summary>
        public PlatformSpec[] Platforms = new PlatformSpec[0];
        /// <summary>Vertical laser fences, one per lowercase letter used for them (task 3.5).</summary>
        public LaserSpec[] Lasers = new LaserSpec[0];
        /// <summary>Enemies, one per lowercase letter used for them (task 3.5).</summary>
        public EnemySpec[] Enemies = new EnemySpec[0];
        /// <summary>Decoration placed under the scene's Props object: neon signs, traffic lights, wall text (task 3.5).</summary>
        public PropSpec[] Props = new PropSpec[0];
        /// <summary>
        /// True for the last level (3-F, task 3.8): the builder adds the scene's Ending object (EndingSceneBuilder),
        /// placed from the exit gate: the core room runs west of X.
        /// </summary>
        public bool HasEnding;
    }

    /// <summary>The art set a level is built with (01_GDD zones).</summary>
    public enum LevelZone
    {
        Undercity,
        Skyline,
        /// <summary>Khu 3 Chronos Tower (task 3.6): the Skyline tiles and background under the Tower lights and vol_Tower.</summary>
        Tower,
    }

    /// <summary>
    /// Receiver <see cref="Door"/> (a door, platform or laser letter) turns on from the sources
    /// <see cref="Sources"/> (characters) under <see cref="Logic"/>.
    /// </summary>
    public struct DoorLink
    {
        public char Door;
        public string Sources;
        public string Logic;

        public DoorLink(char door, string sources, string logic)
        {
            Door = door;
            Sources = sources;
            Logic = logic;
        }
    }

    /// <summary>A moving platform drawn as three <see cref="Key"/> letters in a row (task 3.5).</summary>
    public struct PlatformSpec
    {
        public char Key;
        /// <summary>Stops relative to where it is drawn, in tiles; the first is (0, 0).</summary>
        public Vector2[] Points;
        public PlatformMode Mode;
        /// <summary>Runs without a signal (no link needed).</summary>
        public bool AlwaysOn;

        public PlatformSpec(char key, PlatformMode mode, bool alwaysOn, params Vector2[] points)
        {
            Key = key;
            Mode = mode;
            AlwaysOn = alwaysOn;
            Points = points;
        }
    }

    /// <summary>A vertical laser drawn as a vertical run of <see cref="Key"/> (task 3.5).</summary>
    public struct LaserSpec
    {
        public char Key;
        /// <summary>True: a signal switches the beam ON instead of off.</summary>
        public bool Invert;

        public LaserSpec(char key, bool invert)
        {
            Key = key;
            Invert = invert;
        }
    }

    public enum EnemyKind
    {
        Turret,
        Drone,
        Cop,
        /// <summary>Task 3.7: aims at the closest target and fires a burst (3.3).</summary>
        EggTurret,
        /// <summary>Task 3.7: the flying police car that drops bombs on whoever is under it (3.3b).</summary>
        Cruiser,
    }

    /// <summary>An enemy drawn as one <see cref="Key"/> letter (task 3.5). Unused fields are ignored.</summary>
    public struct EnemySpec
    {
        public char Key;
        public EnemyKind Kind;
        public bool FacesRight;
        /// <summary>Turret and Cruiser: seconds between shots (drops) and the time of the first one.</summary>
        public float PeriodSeconds;
        public float FirstShotSeconds;
        /// <summary>Drone: patrol stops relative to where it is drawn, in tiles.</summary>
        public Vector2[] Points;
        /// <summary>Cop: patrol ends relative to where it is drawn; both 0 = a guard that never walks.
        /// Cruiser: the lane's ends relative to where it is drawn.</summary>
        public float PatrolLeft;
        public float PatrolRight;

        public static EnemySpec Turret(char key, bool facesRight, float periodSeconds = 2f, float firstShotSeconds = 1f)
        {
            return new EnemySpec { Key = key, Kind = EnemyKind.Turret, FacesRight = facesRight, PeriodSeconds = periodSeconds, FirstShotSeconds = firstShotSeconds };
        }

        public static EnemySpec Drone(char key, params Vector2[] points)
        {
            return new EnemySpec { Key = key, Kind = EnemyKind.Drone, Points = points };
        }

        public static EnemySpec Cop(char key, bool facesRight, float patrolLeft = 0f, float patrolRight = 0f)
        {
            return new EnemySpec { Key = key, Kind = EnemyKind.Cop, FacesRight = facesRight, PatrolLeft = patrolLeft, PatrolRight = patrolRight };
        }

        public static EnemySpec EggTurret(char key, bool facesRight)
        {
            return new EnemySpec { Key = key, Kind = EnemyKind.EggTurret, FacesRight = facesRight };
        }

        public static EnemySpec Cruiser(char key, bool facesRight, float laneLeft = 6f, float laneRight = 6f,
            float periodSeconds = 1f, float firstShotSeconds = 1f)
        {
            return new EnemySpec
            {
                Key = key, Kind = EnemyKind.Cruiser, FacesRight = facesRight, PatrolLeft = laneLeft, PatrolRight = laneRight,
                PeriodSeconds = periodSeconds, FirstShotSeconds = firstShotSeconds,
            };
        }
    }

    public enum PropKind
    {
        Sign,
        TrafficLight,
        WallText,
    }

    /// <summary>
    /// One decoration (task 3.5). <see cref="Position"/> is in world tiles: the centre of a neon sign, the foot of a
    /// traffic light, the centre of a wall text. Whole or half tiles keep every sign pixel on the grid.
    /// </summary>
    public struct PropSpec
    {
        public PropKind Kind;
        /// <summary>Sign: the part after "NeonSign_" (Screen, Life, Box, Bars, Mini, Kanji...). Wall text: the text.</summary>
        public string Name;
        public Vector2 Position;
        /// <summary>Wall text only: font size, rotation in degrees, colour.</summary>
        public float Size;
        public float Angle;
        public Color Color;

        public static PropSpec Sign(string name, float x, float y)
        {
            return new PropSpec { Kind = PropKind.Sign, Name = name, Position = new Vector2(x, y) };
        }

        public static PropSpec TrafficLight(float x, float y)
        {
            return new PropSpec { Kind = PropKind.TrafficLight, Name = "TrafficLight", Position = new Vector2(x, y) };
        }

        public static PropSpec WallText(string text, float x, float y, float size, float angle, Color color)
        {
            return new PropSpec { Kind = PropKind.WallText, Name = text, Position = new Vector2(x, y), Size = size, Angle = angle, Color = color };
        }
    }
}
