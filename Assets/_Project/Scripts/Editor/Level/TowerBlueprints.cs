namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Layouts of the Chronos Tower levels (Khu 3, 06_Levels), built by EchoGame → Level → Build Tower Levels.
    /// Task 3.6 only has Sandbox_Tower: a copy of Level_2-7 (every Khu 2 object: ferry, laser, turret, drone, cop,
    /// plates, timed button, door, terminal, two landmark towers) in the Tower zone, so the two looks can be compared
    /// side by side and every hazard can be checked for readability. Levels 3-1 to 3-5 join this list in task 3.7.
    /// </summary>
    public static class TowerBlueprints
    {
        private const string LevelFolder = "Assets/_Project/Data/Levels/";
        private const string SandboxFolder = "Assets/_Project/Scenes/Sandbox/";
        private const string StyleSourceLevel = "Level_2-7";

        public static readonly LevelBlueprint[] All =
        {
            StyleTest(),
        };

        // Sandbox_Tower: Level_2-7's layout and objects, test level data (no save progress), a wired DesyncTest,
        // and no Memory Fragment (picking FRG_12 up here would mark it found in the real save).
        private static LevelBlueprint StyleTest()
        {
            LevelBlueprint source = null;
            foreach (LevelBlueprint blueprint in SkylineBlueprints.All)
            {
                if (blueprint.SceneName == StyleSourceLevel)
                {
                    source = blueprint;
                }
            }

            var rows = new string[source.Rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i] = source.Rows[i].Replace('M', '.');
            }

            return new LevelBlueprint
            {
                SceneName = "Sandbox_Tower",
                SceneFolder = SandboxFolder,
                Zone = LevelZone.Tower,
                AddDesyncTest = true,
                LevelDataPath = LevelFolder + "Level_Test_Sandbox.asset",
                TerminalDialoguePath = source.TerminalDialoguePath,
                ButtonSeconds = source.ButtonSeconds,
                Rows = rows,
                Links = source.Links,
                Platforms = source.Platforms,
                Lasers = source.Lasers,
                Enemies = source.Enemies,
                Props = source.Props,
            };
        }
    }
}
