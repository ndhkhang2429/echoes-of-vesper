namespace EchoGame.Editor.Level
{
    /// <summary>
    /// One level drawn as text, one character per tile, top row first (read by LevelGrayboxBuilder).
    /// <code>
    /// #  ground tile          .  empty
    /// =  second ground: red brick tower roof (Skyline zone only, task 3.4)
    /// O  landmark tower, round open-rim cylinder; U  landmark tower, domed roof (Skyline only, task 3.4):
    ///    draw a 4-wide column from the roof row down to where it stands. The tower stands behind the play space:
    ///    Wren walks through its body, and its roof is a one-way platform she can jump onto from below
    /// S  Wren's start (feet on the bottom of the cell)
    /// X  exit gate            K  ARC terminal (2 tiles wide, from this cell to the right)
    /// M  Memory Fragment      ^  spike
    /// P  pressure plate       T  timed button       L  lever
    /// A-H  door; a vertical run of the same letter is one door of that height
    /// </code>
    /// Doors listen to the sources named in <see cref="Links"/>.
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
        /// <summary>The level, top row first. Every row has the same length.</summary>
        public string[] Rows;
        /// <summary>Which sources each door listens to.</summary>
        public DoorLink[] Links = new DoorLink[0];
    }

    /// <summary>The art set a level is built with (01_GDD zones). Khu 3 reuses Skyline with other lighting (task 3.6).</summary>
    public enum LevelZone
    {
        Undercity,
        Skyline,
    }

    /// <summary>Door <see cref="Door"/> opens from the sources <see cref="Sources"/> (characters) under <see cref="Logic"/>.</summary>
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
}
