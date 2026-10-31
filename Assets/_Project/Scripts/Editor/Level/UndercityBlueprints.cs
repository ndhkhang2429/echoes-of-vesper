namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Graybox layouts of the Undercity levels (06_Levels, task 2.15). 1-2 is not here: it was built
    /// by hand at the M1 checkpoint and is the template the other scenes are copied from.
    /// Edit a row and run EchoGame → Level → Build Graybox Levels to rebuild.
    /// </summary>
    public static class UndercityBlueprints
    {
        private const string LevelFolder = "Assets/_Project/Data/Levels/";
        private const string DialogueFolder = "Assets/_Project/Data/Dialogue/";
        private const string FragmentFolder = "Assets/_Project/Data/Fragments/";
        private const string Or = "Assets/_Project/Data/Settings/Logic_Or.asset";
        private const string And = "Assets/_Project/Data/Settings/Logic_And.asset";

        public static readonly LevelBlueprint[] All =
        {
            // 1-1 Post Office 9: no echoes. Step, spike pit, a 3-tile ledge that needs a held jump.
            new LevelBlueprint
            {
                SceneName = "Level_1-1",
                LevelDataPath = LevelFolder + "Level_1-1.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_1-01_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_01.asset",
                Rows = new[]
                {
                    "####################################################",
                    "####################################################",
                    "##................................................##",
                    "##................................................##",
                    "##.........................M......................##",
                    "##................................................##",
                    "##........................###.....................##",
                    "##................................................##",
                    "##................................................##",
                    "##............................########............##",
                    "##............................########............##",
                    "##............................########............##",
                    "##............######....##############............##",
                    "##..S...K.....######....##############..........X.##",
                    "####################^^^^############################",
                    "####################################################",
                },
            },
            // 1-3 Stepping Stone: a 5-tile wall, climbed from the echo's head.
            // Fragment: only reachable from an echo standing on the crate.
            new LevelBlueprint
            {
                SceneName = "Level_1-3",
                LevelDataPath = LevelFolder + "Level_1-3.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_1-03_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_03.asset",
                Rows = new[]
                {
                    "########################################",
                    "########################################",
                    "##....................................##",
                    "##....................................##",
                    "##....................................##",
                    "##...M................................##",
                    "##....................................##",
                    "##########............................##",
                    "##................................X...##",
                    "##....................##################",
                    "##....................##################",
                    "##....................##################",
                    "##..........###.......##################",
                    "##.S..K.....###.......##################",
                    "########################################",
                    "########################################",
                },
            },
            // 1-4 Two Hands: the lever opens A; the plate at the foot of the 8-tile ledge opens B. The ledge needs
            // two stacked echoes, so the first echo must pull the lever, then stand on the plate under the second.
            new LevelBlueprint
            {
                SceneName = "Level_1-4",
                LevelDataPath = LevelFolder + "Level_1-4.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_1-04_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_04.asset",
                Rows = new[]
                {
                    "##################################################",
                    "##################################################",
                    "##................##....................#.......##",
                    "##................##....................#.......##",
                    "##................##....................B.......##",
                    "##................##........M...........B.......##",
                    "##................##....................B.......##",
                    "##................##........##..........B....X..##",
                    "##................##..............################",
                    "##................##..............################",
                    "##................##..............################",
                    "##................##..............################",
                    "##................A...............################",
                    "##................A...............################",
                    "##................A...............################",
                    "##......S..K..L...A..............P################",
                    "##################################################",
                    "##################################################",
                },
                Links = new[]
                {
                    new DoorLink('A', "L", Or),
                    new DoorLink('B', "P", Or),
                },
            },
            // 1-5 Countdown: one button press (3 s) must open D and C; C also needs the plate in the pit.
            new LevelBlueprint
            {
                SceneName = "Level_1-5",
                LevelDataPath = LevelFolder + "Level_1-5.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_1-05_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_05.asset",
                ButtonSeconds = 3f,
                Rows = new[]
                {
                    "##########################################################",
                    "##########################################################",
                    "##............................##..............##........##",
                    "##............................##..............##........##",
                    "##M...........................##..............##........##",
                    "##............................##..............##........##",
                    "####..........................##..............##........##",
                    "##............................##..............##........##",
                    "##............................D...............C.........##",
                    "##...T........................D...............C.........##",
                    "#######.......................D...............C.........##",
                    "#######...S..K................D...............C......X..##",
                    "####################....################...###############",
                    "####################....################...###############",
                    "####################....################...###############",
                    "####################^^^^################.P.###############",
                    "##########################################################",
                },
                Links = new[]
                {
                    new DoorLink('D', "T", Or),
                    new DoorLink('C', "TP", And),
                },
            },
        };
    }
}
