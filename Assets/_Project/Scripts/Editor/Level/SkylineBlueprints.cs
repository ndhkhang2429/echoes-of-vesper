namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Graybox layouts of the Skyline levels (Khu 2). Task 3.4 adds only Sandbox_Skyline, a test roof that shows
    /// every shape the two Skyline ground tiles draw; task 3.5 adds 2-1 to 2-7 here.
    /// Edit a row and run EchoGame → Level → Build Skyline Levels to rebuild (Khu 1 levels are not touched).
    /// </summary>
    public static class SkylineBlueprints
    {
        private const string LevelFolder = "Assets/_Project/Data/Levels/";
        private const string SandboxFolder = "Assets/_Project/Scenes/Sandbox/";

        public static readonly LevelBlueprint[] All =
        {
            // Sandbox_Skyline: '#' purple slabs and '=' red brick towers side by side. Thick slab floor, a 1-wide
            // pillar, a 1-thick ledge over a brick roof (gets a braced support pillar), a 2-thick bridge, a brick
            // step up, a 3-thick floating slab you can walk under (3 free rows) or reach from the step or from an echo, then
            // two landmark towers ('O' cylinder, 'U' domed roof) in a shallow pit: Wren walks through them on the pit
            // floor and jumps up onto their one-way roofs (cylinder 3 above the pit floor, dome 3 above the cylinder),
            // brick towers as walls on both sides.
            new LevelBlueprint
            {
                SceneName = "Sandbox_Skyline",
                SceneFolder = SandboxFolder,
                Zone = LevelZone.Skyline,
                AddDesyncTest = true,
                LevelDataPath = LevelFolder + "Level_Test_Sandbox.asset",
                Rows = new[]
                {
                    "........................................................................",
                    "........................................................................",
                    "........................................................................",
                    "........................................................................",
                    "==....................................................................==",
                    "==....................................................................==",
                    "==....................................................................==",
                    "==....................................................................==",
                    "==............................................#####...................==",
                    "==............................................#####...................==",
                    "==.......#....................................#####...........UUUU.X..==",
                    "==.......#............................======..................UUUU======",
                    "==..S....#......####..................======..................UUUU======",
                    "==############........========########======............OOOO..UUUU======",
                    "==############........========########======##########..OOOO..UUUU======",
                    "==############........========........======##########..OOOO..UUUU======",
                    "==############==============================##########==================",
                    "==############==============================##########==================",
                },
            },
        };
    }
}
