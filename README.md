<p align="center">
  <img src="Docs/Media/eov_cover.png" alt="Echoes of Vesper" width="420">
</p>

<h1 align="center">Echoes of Vesper</h1>

<p align="center">
  A time-loop puzzle platformer. Every run you finish becomes an echo that plays beside you.<br>
  <b><a href="https://ndhkhang2429.itch.io/echoes-of-vesper">Play it free on itch.io (Windows)</a></b>
</p>

---

In Vesper City, every clock says 19:47. You are Wren, the last courier of Post Office 9, with one letter to deliver to the top of Chronos Tower.

Press **F** to end your run. That run becomes an **echo**: a ghost that replays your exact moves while you play again. Echoes hold pressure plates, become steps you can stand on, and draw enemy fire. You solve every level together with your past selves.

<p align="center">
  <img src="Docs/Media/eov_first_echo.gif" alt="An echo holds the door open" width="49%">
  <img src="Docs/Media/eov_stack.gif" alt="Climbing on two stacked echoes" width="49%">
</p>

## Features

- 20 levels in three areas (Undercity, Skyline, Chronos Tower), about 2.5 to 3 hours
- Up to 4 echoes at once, all replaying in sync with the live player
- Drones, cops, turrets and patrol cars that reset with every run
- A short story told through ARC terminals and 19 journal pages
- Star ratings by solve time, tokens, 7 colour sets and 8 accessories
- Settings for audio, screen shake and VSync; automatic save

## How the echoes work

The player and every echo share the same `CharacterMotor`. The only difference is **where the commands come from**: live input for the player, a recording for an echo.

```mermaid
flowchart LR
    Input[InputReaderSO] --> PC[PlayerController]
    PC -- commands --> Motor1[CharacterMotor]
    PC -- commands --> Rec[CommandRecorder]
    Rec -- run ends --> R[(Recording<br>TimedCommand per tick)]
    R --> PB[RecordingPlayback]
    PB -- same commands, same tick --> Motor2[CharacterMotor<br>of the echo]
```

- **Command pattern.** Every input becomes a command stamped with its physics tick. Stateless commands are shared singletons, so recording allocates nothing.
- **Fixed-tick simulation.** Gameplay, recording and playback all run in `FixedUpdate`. Enemies, moving platforms and puzzles reset to their first state through `ResetRegistry` / `IResettable` at the start of each run.
- **Zero drift.** Echoes replay with no position snapshots, and a desync test in the editor confirms the replayed path matches the original (0.000 px drift).
- **Echoes are solid from above** (`EchoPlatform`), which is what makes stacking possible.

## Architecture

```mermaid
flowchart RL
    UI[EchoGame.UI] --> Gameplay[EchoGame.Gameplay] --> Core[EchoGame.Core]
```

- **One-way assemblies:** Core never references Gameplay or UI.
- **ScriptableObject event channels** connect systems (`EventChannelSO`, `VoidEventChannelSO`); local links use serialized references or C# events.
- **No singletons:** global services (`SceneService`, `JsonSaveService`) are registered in a `ServiceLocator` from the Boot scene.
- **Data in ScriptableObjects:** levels, movement tuning, dialogue, journal pages and outfits.
- **Puzzles** use `SignalSource` / `SignalReceiver` with pluggable `ActivationLogicSO` (AND, OR, Toggle).
- **No allocations in hot paths** (no `new`, LINQ or closures in `Update` / `FixedUpdate`).
- **219 EditMode tests** in `Assets/Tests`.

Design documents (in Vietnamese) live in [`Docs/`](Docs): game design, story, architecture, conventions, assets, levels, progress log and roadmap.

## Project layout

```
Assets/
  _Project/
    Scripts/   Core, Gameplay, UI, Editor (one asmdef each)
    Data/      ScriptableObject assets (levels, events, dialogue, fragments, outfits)
    Scenes/    Boot, MainMenu, 20 level scenes
    Prefabs/  Art/  Audio/  Fonts/  Settings/
  Tests/       EditMode tests
  ThirdParty/  Warped City packs and LICENSES.md
Docs/          Design documents
```

## Open the project

1. Install **Unity 6.3 LTS** (6000.3.27f1) with Windows Build Support.
2. Install [Git LFS](https://git-lfs.com), then clone: `git clone https://github.com/ndhkhang2429/echoes-of-vesper.git`
3. Open the folder in Unity Hub, open `Assets/_Project/Scenes/Boot`, and press Play.

Controls: A / D move, Space jump, E use, F end run, Q remove last echo, R restart, J journal, Esc pause.

## Built with

Unity 6.3 (URP 2D Renderer, Pixel Perfect Camera), C#, Input System, Cinemachine, 2D Tilemap Extras.

## Credits

- Design, code and levels: **Hoang Khang**
- Art: "Warped City" and "Warped City 2" by Luis Zuno (ansimuz), CC0. Extra sprites and effects made for this game.
- Music: "Lost and Faltering" by Eric Matyas, www.soundimage.org (CC BY); "Observation" and "Reunion" from "Ambient Synths" by Robot Meadows; music from "Warped City 2" by ansimuz (CC0).
- Fonts: "Silkscreen" by Jason Kottke and "Tiny5" by Gissio (SIL Open Font License 1.1).

Full licence details: [`Assets/ThirdParty/LICENSES.md`](Assets/ThirdParty/LICENSES.md).

Code © 2026 Hoang Khang. All rights reserved. Third-party assets keep their own licences.
