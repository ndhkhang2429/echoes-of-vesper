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
        // Wren's own handwriting (02_Story): her echo cyan, half see-through, like paint on old brick.
        private static readonly Color Graffiti = new Color32(120, 220, 255, 170);
        // "19:47" scratches, same red as the Undercity walls of 1-4 (UndercityDecorator).
        private static readonly Color Scratch = new Color32(255, 79, 109, 120);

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
                Props = new[]
                {
                    PropSpec.Sign("Box", 6f, 2.5f),
                    PropSpec.TrafficLight(9f, 5f),
                    PropSpec.Sign("Mini", 1f, 10f),
                    PropSpec.WallText("DON'T LET HER READ\nTHE LETTER - W.", 31f, 2.5f, 6f, -3f, Graffiti),
                    PropSpec.Sign("Screen", 57f, 2.5f),
                    PropSpec.Sign("Side", 63f, 10f),
                },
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
                    "==..S.......................P...K.....................UUUU..X.==",
                    "############mmm..........============nnn..........##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                    "############.............============.............##############",
                },
            },
            // 2-2 Cargo Lift: the lift (m) loops up 5 while P is held. An echo riding it is a step at a new
            // height: lift top 8 + echo 2.875 + jump 3.5 = 14.4 > wall 13 (lift alone 11.5, two stacked echoes
            // on the floor 12.25). New: a turret in the middle of the top corridor; jump its shots, then over it.
            // A second turret on the tower roof; the fragment floats high above the lift.
            new LevelBlueprint
            {
                SceneName = "Level_2-2",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-2.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-02_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_07.asset",
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(0f, 5f)) },
                Enemies = new[] { EnemySpec.Turret('y', false), EnemySpec.Turret('z', false) },
                Links = new[] { new DoorLink('m', "P", Or) },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 1f, 10f),
                    PropSpec.Sign("Sushi", 6f, 1.5f),
                    PropSpec.Sign("Screen", 24f, 8f),
                    PropSpec.Sign("Life", 35f, 9.5f),
                    PropSpec.Sign("Bars", 43f, 4f),
                    PropSpec.TrafficLight(20.5f, 13f),
                },
                Rows = new[]
                {
                    "==..............................................",
                    "==..............................................",
                    "==.............M................................",
                    "==......................=.......................",
                    "==......................=......y............X...",
                    "==.......z.......===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==......UUUU.....===============================",
                    "==P.K..SUUUU.....===============================",
                    "##############mmm===============================",
                    "#################===============================",
                    "#################===============================",
                },
            },
            // 2-3 Light Fence: P (beside the tower) turns laser i off. Q turns laser j off and laser k ON
            // (inverted), so the echo on Q must step off at the right moment for Wren to pass both.
            // A turret on the way up to the gate. Fragment: tower roof 6 up, from the head of the echo on P.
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
                Props = new[]
                {
                    PropSpec.Sign("Kanji", 11.5f, 12f),
                    PropSpec.Sign("Screen", 24f, 12f),
                    PropSpec.TrafficLight(32f, 3f),
                    PropSpec.Sign("Life", 49f, 5f),
                    // Task 3.9: on the brick face under the exit roof.
                    PropSpec.WallText("IT IS ALWAYS\n19:47", 43f, 4.5f, 6f, 4f, Scratch),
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
                    "==.UUUU....i........j......k.................y.....X..==",
                    "==.UUUU....i........j......k...........=================",
                    "==.UUUU....i........j......k...........=================",
                    "==.UUUU....i........j......k........====================",
                    "==SUUUUP...i.K..Q...j......k........====================",
                    "########################################################",
                    "########################################################",
                    "########################################################",
                },
            },
            // 2-4 Decoy: a drone hovers over a 3-wide lift shaft. Riding up, Wren cannot dodge its dive; an echo
            // that rides first (a run that died here) takes the dive and the drone is gone for that run.
            // Fragment: dome roof 6 up, from a second echo that rides up after the drone is spent.
            // A second drone patrols over the roof walk to the gate.
            new LevelBlueprint
            {
                SceneName = "Level_2-4",
                Zone = LevelZone.Skyline,
                LevelDataPath = LevelFolder + "Level_2-4.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_2-04_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_09.asset",
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(0f, 10f)) },
                Enemies = new[] { EnemySpec.Drone('d', new Vector2(-1f, 0f), new Vector2(1f, 0f)), EnemySpec.Drone('e', Vector2.zero, new Vector2(-4f, 0f)) },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 1f, 12f),
                    PropSpec.Sign("Box", 20f, 8f),
                    PropSpec.Sign("Bars", 27f, 10.5f),
                    PropSpec.Sign("Life", 34f, 6f),
                    PropSpec.TrafficLight(24f, 13f),
                },
                Rows = new[]
                {
                    "==......................................",
                    "==.............................M........",
                    "==.......................e....UUUU......",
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
                    "==.S.K.........=========================",
                    "############mmm=========================",
                    "############============================",
                    "############============================",
                },
            },
            // 2-5 Patrol Route: button T sits in a 5-deep trap pit and turns laser i off for 4 s. Below, a cop
            // patrols the street; tower roofs and a crate (3 and 2 up) are out of its sight, so Wren hops between
            // them while it looks away. Plate Q on the crate holds door D. Fragment: ledge behind the start,
            // guarded by a drone.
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
                    EnemySpec.Cop('c', true, -6f, 8f),
                    EnemySpec.Drone('d', new Vector2(-1f, 0f), new Vector2(1f, 0f)),
                },
                Links = new[]
                {
                    new DoorLink('i', "T", Or),
                    new DoorLink('D', "Q", Or),
                },
                Props = new[]
                {
                    PropSpec.Sign("Screen", 8f, 4f),
                    PropSpec.Sign("Box", 24f, 4f),
                    PropSpec.TrafficLight(27f, 8f),
                    PropSpec.Sign("Bars", 38f, 1f),
                    // Task 3.9: Wren's handwriting on the ground face below the last towers.
                    PropSpec.WallText("KEEP WALKING - W.", 50f, 1.2f, 6f, 2f, Graffiti),
                    PropSpec.Sign("Side", 56.5f, 12f),
                },
                Rows = new[]
                {
                    "==....................===..............................===....==",
                    "==.M..................===..............................===....==",
                    "==####................===..............................===....==",
                    "==....................===..............................===....==",
                    "==..d..................i...............................===....==",
                    "==.....................i...............................===....==",
                    "==.....................i...............................===....==",
                    "==......K...S..........i...............................===....==",
                    "==============....############..........................D.....==",
                    "==============....############..........................D.....==",
                    "==============....############OOOO........OOOO.....Q....D.....==",
                    "==============....############OOOO........OOOO....==....D.....==",
                    "==============.T..############OOOO......c.OOOO....==....D..X..==",
                    "==============##################################################",
                    "==============##################################################",
                    "==============##################################################",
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
                // X sits between door E and the wall: centre the 1.75-wide gate in that 2-cell gap (task 4.1c).
                ExitOffsetX = 0.5f,
                Links = new[]
                {
                    new DoorLink('B', "P", Or),
                    new DoorLink('A', "Q", Or),
                    new DoorLink('E', "R", Or),
                },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 1f, 9f),
                    PropSpec.Sign("Sushi", 14f, 1.5f),
                    PropSpec.Sign("Life", 22f, 12f),
                    PropSpec.Sign("Screen", 30f, 12f),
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
                    "==SK.UUUUP..==..........A..............R=..EX.==",
                    "################################################",
                    "################################################",
                    "################################################",
                },
            },
            // 2-7 Last Roof (named Skyline until task 3.9): everything at once, one echo per job. P runs the ferry (a turret fires across the gap and a drone
            // patrols above it),
            // T in the trap pit turns laser i off for 4 s, and plate Q on a crate past the cop's street holds
            // door D. Fragment: dome roof 6 up, from an echo recorded at its foot (then Q and record again).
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
                    EnemySpec.Drone('e', Vector2.zero, new Vector2(-4f, 0f)),
                    EnemySpec.Cop('c', false, -10f, 3f),
                },
                Links = new[]
                {
                    new DoorLink('m', "P", Or),
                    new DoorLink('i', "T", Or),
                    new DoorLink('D', "Q", Or),
                },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 1f, 11f),
                    PropSpec.Sign("Life", 6f, 2.5f),
                    PropSpec.Sign("Side", 34.5f, 13.5f),
                    PropSpec.TrafficLight(44f, 5f),
                    PropSpec.Sign("Screen", 45f, 2.5f),
                    PropSpec.Sign("Bars", 62f, 2.5f),
                    // Task 3.9: one loop before Iris's "Loop 112" page (FRG_12).
                    PropSpec.WallText("LOOP 111.\nSTILL HERE - W.", 53.5f, 2.3f, 6f, -2f, Graffiti),
                    PropSpec.Sign("Kanji", 64.5f, 13.5f),
                },
                Rows = new[]
                {
                    "==...............................===...........................===....==",
                    "==...............................===...........................===....==",
                    "==...............................===...........................===....==",
                    "==...............................===...........................===....==",
                    "==...............................===...........................===....==",
                    "==...............................===...........................===....==",
                    "==...............................===..M........................===....==",
                    "==...............................===.UUUU......................===....==",
                    "==...............e................i..UUUU.......................D.....==",
                    "==................................i..UUUU.......................D.....==",
                    "==................................i..UUUU.......OOOO.......Q....D.....==",
                    "==................................i..UUUU.......OOOO......==....D.....==",
                    "==.PK..S..y.......................i..UUUU.......OOOO.c....==....D..X..==",
                    "############mmm..........===....========================================",
                    "############.............===....========================================",
                    "############.............===....========================================",
                    "############.............===.T..========================================",
                    "############.............===============================================",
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
