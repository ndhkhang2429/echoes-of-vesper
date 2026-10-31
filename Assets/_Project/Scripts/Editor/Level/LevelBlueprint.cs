namespace EchoGame.Editor.Level
{
    /// <summary>
    /// One level drawn as text, one character per tile, top row first (read by LevelGrayboxBuilder).
    /// <code>
    /// #  ground tile          .  empty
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
        /// <summary>Scene file name, e.g. "Level_1-3". The scene goes to Scenes/Levels.</summary>
        public string SceneName;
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
