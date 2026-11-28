using EchoGame.Gameplay.Puzzle;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Layouts of the Chronos Tower levels (Khu 3, 06_Levels), built by EchoGame → Level → Build Tower Levels:
    /// 3-1 to 3-5 (task 3.7), 3-6 and 3-7 (task 3.7b), 3-F (task 3.8) and Sandbox_Tower (task 3.6, a copy of Level_2-7 in the Tower look). The rows are
    /// generated from the task 3.7 / 3.7b / 3.8 design sheets (design/maps.py + tools/gen_tower.py, gen_tower_b.py, gen_tower_f.py); edit a row here and rebuild.
    /// Lowercase letters are moving platforms, lasers and enemies, described in each level's lists (LevelBlueprint).
    /// </summary>
    public static class TowerBlueprints
    {
        private const string LevelFolder = "Assets/_Project/Data/Levels/";
        private const string DialogueFolder = "Assets/_Project/Data/Dialogue/";
        private const string FragmentFolder = "Assets/_Project/Data/Fragments/";
        private const string SandboxFolder = "Assets/_Project/Scenes/Sandbox/";
        private const string StyleSourceLevel = "Level_2-7";
        private const string Or = "Assets/_Project/Data/Settings/Logic_Or.asset";
        private const string And = "Assets/_Project/Data/Settings/Logic_And.asset";
        private const string Toggle = "Assets/_Project/Data/Settings/Logic_Toggle.asset";
        // Painted room names: pale cyan, half see-through, so they read as part of the cold tower wall.
        private static readonly Color SignText = new Color32(150, 225, 255, 150);
        // Wren's own handwriting, same colour as the graffiti of Khu 2 (task 3.9).
        private static readonly Color Graffiti = new Color32(120, 220, 255, 170);

        public static readonly LevelBlueprint[] All =
        {
            // 3-1 Tower Lobby: the turret fires down a 3-high tunnel every 1.5 s (no jumping inside, shots 12 apart).
            // An echo running ahead takes one shot; Wren behind it reaches the drop hole (3 from the turret) before the
            // next one. Door D below is held by plate P in the lobby; the exit room behind it is 4 high (task 4.1c gate). Fragment: tunnel roof, 5 up, from an echo's head.
            new LevelBlueprint
            {
                SceneName = "Level_3-1",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-1.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-01_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_13.asset",
                Enemies = new[] { EnemySpec.Turret('y', false, 1.5f, 1f) },
                Links = new[] { new DoorLink('D', "P", Or) },
                Props = new[]
                {
                    PropSpec.WallText("CHRONOS TOWER", 10f, 4f, 6f, 0f, SignText),
                    PropSpec.Sign("Mini", 1f, 11f),
                    PropSpec.Sign("Scroll", 23f, 3.5f),
                    PropSpec.Sign("Kanji", 44f, 12f),
                },
                Rows = new[]
                {
                    "==................................==================",
                    "==................................==================",
                    "==................................==================",
                    "==............................M...==================",
                    "==................==================================",
                    "==................==================================",
                    "==..................................================",
                    "==..................................================",
                    "==.S..K...P........................y================",
                    "===============================..===================",
                    "===============================..==========.......==",
                    "=============================.............D.......==",
                    "=============================.............D.......==",
                    "=============================.............D....X..==",
                    "====================================================",
                    "====================================================",
                },
            },
            // 3-2 Turret Hall: an 8-high wall (two stacked echoes) with a turret on top, then an egg turret at the end of
            // a 3-high tunnel. The walk above the tunnel ends at an always-on laser but is closer to the egg: an echo
            // there draws its aim while Wren runs the tunnel to the drop hole. Par 2: the top echo of the stack climbs
            // on and becomes the decoy. Fragment: shelf 8 up at the far left (a second stack).
            new LevelBlueprint
            {
                SceneName = "Level_3-2",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-2.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-02_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_14.asset",
                Lasers = new[] { new LaserSpec('i', false) },
                Enemies = new[] { EnemySpec.Turret('y', false), EnemySpec.EggTurret('g', false) },
                Props = new[]
                {
                    PropSpec.Sign("Box", 2.5f, 6.5f),
                    PropSpec.Sign("Mini", 1f, 16f),
                    PropSpec.Sign("Kanji", 17.5f, 6.5f),
                    PropSpec.WallText("FLOOR 12", 33f, 7f, 6f, 0f, SignText),
                },
                Rows = new[]
                {
                    "==...........................................i........======",
                    "==...........................................i........======",
                    "==...........................................i........======",
                    "==...........................................i........======",
                    "==...........................................i........======",
                    "==.......................=====================........======",
                    "==...................OOOO.............................======",
                    "==...................OOOO.............................======",
                    "==.M..............y..OOOO........................g....======",
                    "=====.........================================..============",
                    "=====.........================================............==",
                    "=====.........================================............==",
                    "=====.........================================............==",
                    "=====.........================================.........X..==",
                    "=====.........==============================================",
                    "=====.........==============================================",
                    "=====..K.S....==============================================",
                    "############################################################",
                    "############################################################",
                    "############################################################",
                },
            },
            // 3-3 Elevator Shaft: lift m always runs up 9. Lift n runs up 18 (6 s) only while P is held, and P sits under
            // the cruiser's lane (bombed every 4-5 s): an echo standing on the holder's head takes the bomb (about 9 s).
            // Landing B is 5 above lift n's top: an echo riding n is the step. Fragment: ledge 5 above lift m's top.
            new LevelBlueprint
            {
                SceneName = "Level_3-3",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-3.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-03_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_15.asset",
                Platforms = new[]
                {
                    new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(0f, 9f)),
                    new PlatformSpec('n', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(0f, 18f)),
                },
                Enemies = new[] { EnemySpec.Cruiser('v', false, 6f, 6f, 1f, 1f) },
                Links = new[] { new DoorLink('n', "P", Or) },
                Props = new[]
                {
                    PropSpec.WallText("SHAFT B", 18f, 7f, 6f, 0f, SignText),
                    PropSpec.Sign("Box", 28f, 6.5f),
                    PropSpec.Sign("Scroll", 1f, 27f),
                    PropSpec.Sign("Mini", 33f, 24f),
                },
                Rows = new[]
                {
                    "==..............................==",
                    "==..............................==",
                    "==..............................==",
                    "==..............................==",
                    "==............X.................==",
                    "==..........=================...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==................v.........=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==..........................=...==",
                    "==.M........................=...==",
                    "======......................=...==",
                    "==..........................=...==",
                    "==..............................==",
                    "==..............................==",
                    "==.................P............==",
                    "==.........==================nnn==",
                    "==.........=======================",
                    "==.........=======================",
                    "==.........=======================",
                    "==.........=======================",
                    "==.........=======================",
                    "==.........=======================",
                    "==.........=======================",
                    "==K.S......=======================",
                    "########mmm#######################",
                    "##################################",
                    "##################################",
                },
            },
            // 3-4 Server Room: TOGGLE. P flips door A and the inverted laser i together, so one press opens A and lights
            // the laser, a second press shuts A and turns the laser off: an echo presses twice while Wren passes.
            // R on the cop's street (5 below the tower roofs, no way back) flips door C, which stays open after the cop
            // shoots that echo. Fragment: on the street, between the last two towers.
            new LevelBlueprint
            {
                SceneName = "Level_3-4",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-4.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-04_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_16.asset",
                Lasers = new[] { new LaserSpec('i', true) },
                Enemies = new[] { EnemySpec.Cop('c', true, -5f, 15f) },
                Links = new[]
                {
                    new DoorLink('A', "P", Toggle),
                    new DoorLink('i', "P", Toggle),
                    new DoorLink('C', "R", Toggle),
                },
                Props = new[]
                {
                    PropSpec.WallText("SERVER ROOM", 11f, 5f, 6f, 0f, SignText),
                    PropSpec.Sign("Mini", 18.5f, 15.5f),
                    PropSpec.Sign("Box", 55.5f, 15.5f),
                    PropSpec.Sign("Kanji", 58f, 5f),
                },
                Rows = new[]
                {
                    "==.........===...===..................................===.....==",
                    "==.........===...===..................................===.....==",
                    "==.........===...===..................................===.....==",
                    "==.........===...===..................................===.....==",
                    "==.........===...===..................................===.....==",
                    "==..........A.....i....................................C......==",
                    "==..........A.....i....................................C......==",
                    "==..........A.....i....................................C......==",
                    "==..........A.....i....................................C......==",
                    "==.S.K..P...A.....i....................................C...X..==",
                    "========================..OOOO...OOOO...OOOO...OOOO=============",
                    "========================..OOOO...OOOO...OOOO...OOOO=============",
                    "========================..OOOO...OOOO...OOOO...OOOO=============",
                    "========================..OOOO...OOOO...OOOO...OOOO=============",
                    "========================..OOOO.c.OOOO.R.OOOO.M.OOOO=============",
                    "################################################################",
                    "################################################################",
                    "################################################################",
                },
            },
            // 3-5 Control Room: door A needs P and Q (Q on a ledge 6 up, from the head of the echo on P). R flips door B
            // (TOGGLE) in front of a 4-high corridor with a drone deep inside: an echo walks in first as a decoy, and Wren
            // must not press R again (jump over it). An egg turret guards the fragment on the shelf in the last room.
            // Task 4.5: a 3-high step at x49-50 lets Wren reach the shelf alone (no echo is left after the par route).
            new LevelBlueprint
            {
                SceneName = "Level_3-5",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-5.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-05_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_17.asset",
                Enemies = new[]
                {
                    EnemySpec.Drone('d', Vector2.zero, new Vector2(-3f, 0f)),
                    EnemySpec.EggTurret('g', false),
                },
                Links = new[]
                {
                    new DoorLink('A', "PQ", And),
                    new DoorLink('B', "R", Toggle),
                },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 16.5f, 14f),
                    PropSpec.WallText("CONTROL ROOM", 34.5f, 14f, 6f, 0f, SignText),
                    PropSpec.Sign("Scroll", 27f, 11.5f),
                    PropSpec.Sign("Box", 44.5f, 14f),
                },
                Rows = new[]
                {
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==.............===.....=======================................==",
                    "==..........Q..===.....=======================.......M...g....==",
                    "==........####.===.....=======================......#######...==",
                    "==..............A......====================B..................==",
                    "==..............A..........................B.....==...........==",
                    "==..............A...................d......B.....==...........==",
                    "==..............A..........................B..................==",
                    "==.S.K...P......A...R......................B.....==.........X.==",
                    "################################################################",
                    "################################################################",
                    "################################################################",
                },
            },
            // 3-6 Night Watch (task 3.7b): seven rooms in a row. P under the cruiser holds door A, but only the moment
            // someone passes; Q behind the start turns laser i off far ahead. One echo can press P, step off before
            // the bomb and hold Q for the rest of the run. Then the turret tunnel (shield), the ferry, the egg hall
            // (decoy on the upper walk) and, for Wren alone, tower roofs over the cop's street with a drone above.
            // Fragment: shelf 5 above the upper walk, from the head of the decoy before it walks on.
            // Task 4.5: the doorway ceiling ends 2 columns before the step (x28-29 open up to the tunnel), or Wren hits
            // her head and cannot climb the 3-high step into the tunnel.
            new LevelBlueprint
            {
                SceneName = "Level_3-6",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-6.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-06_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_18.asset",
                Platforms = new[] { new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(11f, 0f)) },
                Lasers = new[] { new LaserSpec('i', false), new LaserSpec('k', false) },
                Enemies = new[]
                {
                    EnemySpec.Cruiser('v', false, 6f, 6f, 1f, 1f),
                    EnemySpec.Turret('y', false, 1.5f, 1f),
                    EnemySpec.EggTurret('g', false),
                    EnemySpec.Cop('c', false, -1f, 8f),
                    EnemySpec.Drone('d', Vector2.zero, new Vector2(4f, 0f)),
                },
                Links = new[]
                {
                    new DoorLink('A', "P", Or),
                    new DoorLink('i', "Q", Or),
                },
                Props = new[]
                {
                    PropSpec.Sign("Mini", 1f, 12f),
                    PropSpec.Sign("Kanji", 27f, 15f),
                    PropSpec.WallText("FLOOR 88", 43f, 16f, 6f, 0f, SignText),
                    PropSpec.Sign("Scroll", 59.5f, 14f),
                    PropSpec.WallText("ARCHIVE", 95f, 5f, 6f, 0f, SignText),
                    PropSpec.Sign("Box", 137f, 4f),
                    PropSpec.Sign("Mini", 145f, 12f),
                },
                Rows = new[]
                {
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================................................................=................................==",
                    "==......................=======================================..........................M.....................=................................==",
                    "==......................=======================================..........................==.............k......=................................==",
                    "==......................=======================================.........................................k......=................................==",
                    "==......................=======================================.........................................k......=................................==",
                    "==......................=======================================.........................................k......=................................==",
                    "==................v.....=======================================.........................................k......=................................==",
                    "==......................=======================================..........................================......=................................==",
                    "==......................====..........................=========......................OOOO......................=..........d.....................==",
                    "==......................====..........................=========......................OOOO......................=................................==",
                    "==......................====.........................y=========......................OOOO...................g..=................................==",
                    "==........................A.....=================..============......................====================..=====................................==",
                    "==........................A.....=================..============......................====================...................................X...==",
                    "==........................A...=================.............i....................OOOO====================........==..OOOO....OOOO...==============",
                    "==........................A...=================.............i....................OOOO====================........==..OOOO....OOOO...==============",
                    "==.Q.S.K...........P......A...=================.............i....................OOOO====================........==..OOOO.c..OOOO...==============",
                    "#################################################################mmm...........###################################################################",
                    "#################################################################..............###################################################################",
                    "#################################################################..............###################################################################",
                },
            },
            // 3-7 The Long Stair (task 3.7b): lift m always runs past the turret. Lift n goes up 20 while P (under the
            // cruiser) is held: a holder plus an echo roof on its head last about 9 s, a holder alone about 5 s (the ride
            // is 6.7 s). Floor B is 5 above lift n's top: the echo riding n is the step, then it jumps into the alcove
            // and holds R (laser j). Wren alone: drone, cop under the tower roofs, spikes under the egg turret.
            // Fragment: on the alcove roof, 8 above lift n's top (two stacked echoes on the lift).
            new LevelBlueprint
            {
                SceneName = "Level_3-7",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-7.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-07_Terminal.asset",
                FragmentPath = FragmentFolder + "FRG_19.asset",
                Platforms = new[]
                {
                    new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(0f, 13f)),
                    new PlatformSpec('n', PlatformMode.GoToEndWhileOn, false, Vector2.zero, new Vector2(0f, 20f)),
                },
                Lasers = new[] { new LaserSpec('j', false) },
                Enemies = new[]
                {
                    EnemySpec.Turret('y', false, 2f, 1f),
                    EnemySpec.Cruiser('v', false, 6f, 6f, 1f, 1f),
                    EnemySpec.Drone('d', Vector2.zero, new Vector2(-2f, 0f)),
                    EnemySpec.Cop('c', true, -6f, 12f),
                    EnemySpec.EggTurret('g', false),
                },
                Links = new[]
                {
                    new DoorLink('n', "P", Or),
                    new DoorLink('j', "R", Or),
                },
                Props = new[]
                {
                    PropSpec.WallText("SERVICE STAIR", 18f, 1.5f, 6f, 0f, SignText),
                    PropSpec.Sign("Mini", 1f, 30f),
                    PropSpec.WallText("FLOOR 199", 17f, 15f, 6f, 0f, SignText),
                    PropSpec.Sign("Kanji", 46.5f, 22f),
                    PropSpec.Sign("Scroll", 3f, 44f),
                    PropSpec.WallText("CORE ACCESS", 40f, 50f, 6f, 0f, SignText),
                    // Task 3.9: answers the 2-1 graffiti "DON'T LET HER READ THE LETTER", on the slab under the cop's roofs.
                    PropSpec.WallText("THIS TIME, DELIVER IT - W.", 26f, 47.5f, 6f, -2f, Graffiti),
                },
                Rows = new[]
                {
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==...................................g........==",
                    "==...................................======...==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==..................................^^^.....X.==",
                    "==...........OOOO....OOOO....OOOO.==============",
                    "==...........OOOO....OOOO....OOOO.==============",
                    "==...........OOOO..c.OOOO....OOOO.==============",
                    "==......========================================",
                    "==......========================================",
                    "=====.........................................==",
                    "=====...........j.............................==",
                    "=====......d....j............M................==",
                    "========........j..........=======............==",
                    "========........j..........=======............==",
                    "========........j...............==............==",
                    "=====================...........==............==",
                    "=====================........R..==............==",
                    "==.........................=======............==",
                    "==.........................=======............==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==........v...................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==.........P..................................==",
                    "========================nnn=======............==",
                    "==================================............==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==............................................==",
                    "==....S.K...................................y.==",
                    "##################################mmm###########",
                    "################################################",
                    "################################################",
                },
            },
            // 3-F Chronos Core (task 3.8): four plates, held at once, open the core door D (AND). Each plate opens the
            // way to the next: P (next to the start) holds door A, Q (on the shelf past the ferry and over the turret's
            // line) runs lift n, R (up the lift, past the spikes) turns laser j off, W waits on the top step. Four echoes
            // stand on the four plates, and Wren walks the whole way past them into the core room (exit X).
            // No fragment. HasEnding: the builder adds the Ending object (core room west of X); it plays when Wren reaches X.
            new LevelBlueprint
            {
                SceneName = "Level_3-F",
                Zone = LevelZone.Tower,
                LevelDataPath = LevelFolder + "Level_3-F.asset",
                TerminalDialoguePath = DialogueFolder + "DLG_3-F_Terminal.asset",
                HasEnding = true,
                Platforms = new[]
                {
                    new PlatformSpec('m', PlatformMode.LoopWhileOn, true, Vector2.zero, new Vector2(9f, 0f)),
                    new PlatformSpec('n', PlatformMode.LoopWhileOn, false, Vector2.zero, new Vector2(0f, 10f)),
                },
                Lasers = new[] { new LaserSpec('j', false) },
                Enemies = new[] { EnemySpec.Turret('y', false, 2f, 1f) },
                Links = new[]
                {
                    new DoorLink('A', "P", Or),
                    new DoorLink('n', "Q", Or),
                    new DoorLink('j', "R", Or),
                    new DoorLink('D', "PQRW", And),
                },
                Props = new[]
                {
                    PropSpec.WallText("CHRONOS CORE", 32f, 21f, 6f, 0f, SignText),
                    PropSpec.WallText("FLOOR 100", 20f, 12f, 6f, 0f, SignText),
                    PropSpec.Sign("Mini", 1f, 7f),
                    PropSpec.Sign("Box", 8f, 1.5f),
                    PropSpec.Sign("Life", 43f, 16f),
                    PropSpec.Sign("Mini", 63f, 17f),
                    PropSpec.Sign("Mini", 1f, 30f),
                },
                Rows = new[]
                {
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==............................................................==",
                    "==......................=.............=.......................==",
                    "==......................=.............=.......................==",
                    "==......................=.............=.......................==",
                    "==......................=.............=.......................==",
                    "==......................=.............=.......................==",
                    "==......................=.............D.......................==",
                    "==......................=.............D.......................==",
                    "==......................=.............D.......................==",
                    "==......................=.............D.......................==",
                    "==......................=..........X..D.......................==",
                    "==......................=================.....................==",
                    "==......................=================.....................==",
                    "==........................................W...................==",
                    "==.......................................====.................==",
                    "==.......................................====....j............==",
                    "==.......................................====....j............==",
                    "==.......................................=======.j............==",
                    "==.......................................=======.j............==",
                    "==.......................................=======.j.....^^..R..==",
                    "==================================================...===========",
                    "==================================================...===========",
                    "==..............=.............................................==",
                    "==..............=.............................................==",
                    "==..............=.............................................==",
                    "==..............A.............................................==",
                    "==..............A.........................................Q...==",
                    "==..............A.......................................========",
                    "==..............A.....................==......................==",
                    "==..S.K...P.....A.....................==....................y.==",
                    "##########################mmm.........############nnn###########",
                    "##########################............##########################",
                    "##########################............##########################",
                },
            },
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
