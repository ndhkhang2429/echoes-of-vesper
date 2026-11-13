using EchoGame.Gameplay.Puzzle;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Graybox layouts of the Skyline levels (Khu 2, 06_Levels): Sandbox_Skyline (task 3.4, a test roof with every
    /// ground shape) and 2-1 to 2-7 (task 3.5). Lowercase letters are moving platforms, lasers and enemies,
    /// described in each level's lists (see LevelBlueprint). The rows are generated from the task 3.5 design
    /// sheet; edit a row here and run EchoGame → Level → Build Skyline Levels to rebuild (Khu 1 is not touched).
    /// </summary>
    public static class SkylineBlueprints
    {
        private const string LevelFolder = "Assets/_Project/Data/Levels/";
        private const string DialogueFolder = "Assets/_Project/Data/Dialogue/";
        private const string FragmentFolder = "Assets/_Project/Data/Fragments/";
        private const string SandboxFolder = "Assets/_Project/Scenes/Sandbox/";
        private const string Or = "Assets/_Project/Data/Settings/Logic_Or.asset";

        public static readonly LevelBlueprint[] All =
        {
            // 2-1 Rooftops: moving platforms. Ferry m runs on its own; ferry n runs only while plate P is held,
            // so an echo holds P and Wren rides. Both gaps are 13 wide: wherever a stopped ferry is, one side
            // stays more than 4 tiles away. Fragment: on the dome tower roof, 6 up, from a second echo's head.
            new LevelBlueprint
            {
                SceneName = "Level_2-1",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-1.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-01_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_06.asset",
                Platforms = new[]
                {
                    new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(10f, 0f)),
                    new PlatformSpec('n', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(10f, 0f)),
                },
                Links = new[] { new DoorLink('n', "P", Or) },
                Rows = new[]
                {
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==.....................................................M......==",
                    "==....................................................UUUU....==",
                    "==....................................................UUUU....==",
                    "==....................................................UUUU....==",
                    "==....................................................UUUU....==",
                    "==....................................................UUUU....==",
                    "==..S.......................P...KK....................UUUU..X.==",
                    "############mmm..........============nnn..........##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                },
            },
            // 2-2 Cargo Lift: the lift (m) loops up 5 while P is held. An echo riding it is a step at a new
            // height: lift top 8 + echo 2.875 + jump 3.5 = 14.4 > wall 13 (lift alone 11.5, two stacked echoes
            // on the floor 12.25). New: a turret fires along the top corridor; the low block is cover.
            new LevelBlueprint
            {
                SceneName = "Level_2-2",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-2.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-02_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_07.asset",
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(0f, 5f)) },
                Enemies = new[] { EnemySpec.Turret('y', false) },
                Links = new[] { new DoorLink('m', "P", Or) },
                Rows = new[]
                {
                    "==..............................................",
                    "==..............................................",
                    "==..............................................",
                    "==....................................=.........",
                    "==....................................=....X..y.",
                    "==.......M.......===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==P.KK.SUUUU.....===============================",
                    "##############mmm===============================",
                    "#################===============================",
                    "#################===============================",
                },
            },
            // 2-3 Light Fence: P (beside the tower) turns laser i off. Q turns laser j off and laser k ON
            // (inverted), so the echo on Q must step off at the right moment for Wren to pass both.
            // Fragment: tower roof 6 up, jumped to from the head of the echo standing on P.
            new LevelBlueprint
            {
                SceneName = "Level_2-3",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-3.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-03_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_08.asset",
                Lasers = new[] { new LaserSpec('i', false), new LaserSpec('j', false), new LaserSpec('k', true) },
                Enemies = new[] { EnemySpec.Turret('y', false) },
                Links = new[]
                {
                    new DoorLink('i', "P", Or),
                    new DoorLink('j', "Q", Or),
                    new DoorLink('k', "Q", Or),
                },
                Rows = new[]
                {
                    "==........===......==========.........................==",
                    "==........===......==========.........................==",
                    "==........===......==========.........................==",
                    "==........===......==========.........................==",
                    "==........===......==========.........................==",
                    "==........===......==========.........................==",
                    "==..M.....===......==========.........................==",
                    "==.UUUU...===......==========.........................==",
                    "==.UUUU....i........j......k..................X.....y.==",
                    "==.UUUU....i........j......k...........=================",
                    "==.UUUU....i........j......k...........=================",
                    "==.UUUU....i........j......k........====================",
                    "==SUUUUP...i.KK.Q...j......k........====================",
                    "########################################################",
                    "########################################################",
                    "########################################################",
                },
            },
            // 2-4 Decoy: a drone hovers over a 3-wide lift shaft. Riding up, Wren cannot dodge its dive; an echo
            // that rides first (a run that died here) takes the dive and the drone is gone for that run.
            // Fragment: dome roof 6 up, from a second echo that rides up after the drone is spent.
            new LevelBlueprint
            {
                SceneName = "Level_2-4",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-4.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-04_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_09.asset",
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(0f, 10f)) },
                Enemies = new[] { EnemySpec.Drone('d', new Vector2(-1f, 0f), new Vector2(1f, 0f)) },
                Rows = new[]
                {
                    "==......................................",
                    "==.............................M........",
                    "==............................UUUU......",
                    "==............................UUUU......",
                    "==...........d................UUUU......",
                    "==............................UUUU......",
                    "==............................UUUU......",
                    "==............................UUUU...X..",
                    "==.........=...=========================",
                    "==.........=...=========================",
                    "==.........=...=========================",
                    "==.........=...=========================",
                    "==.........=...=========================",
                    "==.........=...=========================",
                    "==.............=========================",
                    "==.............=========================",
                    "==.............=========================",
                    "==.S.KK........=========================",
                    "############mmm=========================",
                    "############============================",
                    "############============================",
                },
            },
            // 2-5 Patrol Route: button T sits in a 5-deep trap pit and turns laser i off for 4 s. The gate stands
            // in front of a guard cop at the end of a hall only 4 tall (no jumping its bullets): an echo walking
            // ahead takes the shot. Fragment: ledge 6 up behind the start, guarded by a drone (decoy + step).
            new LevelBlueprint
            {
                SceneName = "Level_2-5",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-5.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-05_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_10.asset",
                ButtonSeconds = 4f,
                Lasers = new[] { new LaserSpec('i', false) },
                Enemies = new[]
                {
                    EnemySpec.Cop('c', false),
                    EnemySpec.Drone('d', new Vector2(-1f, 0f), new Vector2(1f, 0f)),
                },
                Links = new[] { new DoorLink('i', "T", Or) },
                Rows = new[]
                {
                    "==....................===.......==========================",
                    "==.M..................===.......==========================",
                    "==####................===.......==========================",
                    "==....................===.......==========================",
                    "==..d..................i........................==========",
                    "==.....................i..OOOO..................==========",
                    "==.....................i..OOOO..................==========",
                    "==......KK..S..........i..OOOO................Xc==========",
                    "==============....########################################",
                    "==============....########################################",
                    "==============....########################################",
                    "==============....########################################",
                    "==============.T..########################################",
                    "==============############################################",
                    "==============############################################",
                    "==============############################################",
                },
            },
            // 2-6 Drift: P opens B (upper deck), Q opens A (tunnel), R at the tunnel's dead end opens E.
            // One echo does two jobs: it holds P, then walks into closed door A and keeps pushing; when the next
            // run's Wren stands on Q, A opens and the echo walks on to R. Without the trick it takes 3 echoes.
            new LevelBlueprint
            {
                SceneName = "Level_2-6",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-6.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-06_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_11.asset",
                Links = new[]
                {
                    new DoorLink('B', "P", Or),
                    new DoorLink('A', "Q", Or),
                    new DoorLink('E', "R", Or),
                },
                Rows = new[]
                {
                    "==................=======================.===.==",
                    "==................=======================.===.==",
                    "==................=======================.===.==",
                    "==................=======================.===.==",
                    "==....M............B......................===.==",
                    "==...UUUU..........B......................===.==",
                    "==...UUUU..........B..............Q........E..==",
                    "==...UUUU.......#########################..E..==",
                    "==...UUUU...............A...............=..E..==",
                    "==...UUUU...==..........A...............=..E..==",
                    "==SKKUUUUP..==..........A..............R=..EX.==",
                    "################################################",
                    "################################################",
                    "################################################",
                },
            },
            // 2-7 Skyline: everything at once, one echo per job. P runs the ferry (a turret fires across the gap),
            // T in the trap pit turns laser i off for 4 s, and an echo shields Wren from the guard cop in the
            // low hall. Fragment: dome roof 6 up, from an echo recorded at its foot (then Q and record the shield).
            new LevelBlueprint
            {
                SceneName = "Level_2-7",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-7.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-07_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_12.asset",
                ButtonSeconds = 4f,
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(10f, 0f)) },
                Lasers = new[] { new LaserSpec('i', false) },
                Enemies = new[]
                {
                    EnemySpec.Turret('y', true),
                    EnemySpec.Cop('c', false),
                },
                Links = new[]
                {
                    new DoorLink('m', "P", Or),
                    new DoorLink('i', "T", Or),
                },
                Rows = new[]
                {
                    "==...............................===..........==================",
                    "==...............................===..........==================",
                    "==...............................===..........==================",
                    "==...............................===..........==================",
                    "==...............................===..........==================",
                    "==...............................===..........==================",
                    "==...............................===......M...==================",
                    "==...............................===.....UUUU.==================",
                    "==................................i......UUUU.==================",
                    "==................................i......UUUU...............====",
                    "==................................i......UUUU...............====",
                    "==................................i......UUUU...............====",
                    "==.PKK.S..y.......................i......UUUU.............Xc====",
                    "############mmm..........===....================================",
                    "############.............===....================================",
                    "############.............===....================================",
                    "############.............===.T..================================",
                    "############.............=======================================",
                },
            },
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
