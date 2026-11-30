# 04 — Quy ước code và thư mục

> Phiên bản: v0.1.18 — 30/11/2026 (quy tắc tủ đồ không còn nhắc Chương 2). Trước đó v0.1.17 — 28/11/2026 (task 5.1: UI phóng cùng hệ số số lẻ với Stretch Fill; icon game `tex_`). Trước đó v0.1.16 — 28/11/2026 (task 4.5: sửa bố cục màn đã dựng bằng Sync Ground Tiles With Blueprint; số cân bằng sửa trong Balance Table). Trước đó v0.1.15 — 25/11/2026 (task 4.4d: `Art/Sprites/Wardrobe/Accessories`, `Data/Wardrobe/Accessories`, tên `spr_acc_`, `Accessory_`, `AccessoryAnchors_`; phụ kiện vẽ trong không gian đầu). Trước đó v0.1.14 — 24/11/2026 (task 4.4c: thư mục `Wardrobe` trong Art / Data, tên `Colours_`, `WardrobeCatalog_`, `aoc_`, id món đồ; đồ gắn id nhân vật). Trước đó v0.1.13 — 23/11/2026 (task 4.4b: đồng hồ người chơi thấy đọc từ tick; chữ đổi mỗi khung hình dùng `TMP_Text.SetText` có tham số). Trước đó v0.1.12 — 23/11/2026 (task 4.4: thêm asset ngoài thì ghi vào `LICENSES.md` và `Data/UI/Credits`). Trước đó v0.1.11 — 23/11/2026 (task 4.3: Order in Layer của đồ vật giải đố phải thấp hơn nhân vật). Trước đó v0.1.10 — 23/11/2026 (task 4.2: hiệu ứng và tham số expose của nhóm Music). Trước đó v0.1.9 — 19/11/2026 (task 4.1: biến shader toàn cục, thứ tự chạy với `CharacterMotor`, hiệu ứng chỉ là hình). Trước đó v0.1.8 — 16/11/2026 (task 3.8: bệ thứ 4 `W`, `HasEnding`, màn kết)

---

## 1. Cấu trúc thư mục

```
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Sprites/          ← sprite đã cắt, đã chỉnh import (UI/ = sprite HUD, menu; Puzzle/ = vật giải đố; Environment/ = mặt đất; Narrative/; Enemies/ = kẻ địch vẽ lại / tự vẽ)
│   │   ├── Tiles/            ← Tile, Rule Tile, Tile Palette
│   │   ├── Animations/       ← .anim và Animator Controller; Wardrobe/<Bộ>/ ← clip + override controller của bộ màu (builder tạo, 4.4c)
│   │   ├── Materials/
│   │   ├── Shaders/          ← Shader Graph (sg_) và file HLSL dùng chung cho Custom Function
│   │   └── VFX/
│   ├── Audio/
│   │   ├── Music/            
│   │   ├── SFX/
│   │   └── Mixers/
│   ├── Data/                 ← toàn bộ asset ScriptableObject
│   │   ├── Levels/           ← camera rig, level manager, exit
│   │   ├── Environment/      ← NeonLight, đồ trang trí dùng lại; Signs/ ← NeonSign_*, TrafficLight (2.17)
│   │   ├── Events/
│   │   ├── Dialogue/         ← DialogueSO (DLG_); Speakers/ ← SpeakerSO (SPK_)
│   │   ├── Fragments/        ← MemoryFragmentSO (FRG_), FragmentCatalog
│   │   ├── Audio/            ← AudioCueSO
│   │   ├── Wardrobe/         ← WardrobeCatalog_<Nhân vật>, AccessoryAnchors_<Nhân vật> (4.4d); Colours/ ← ColourSetSO (Colours_<Bộ>) (4.4c); Accessories/ ← AccessorySO (Accessory_<Tên>) (4.4d)
│   │   └── Settings/         ← PlayerMovementSO, ActivationLogicSO...
│   ├── Prefabs/
│   │   ├── Player/
│   │   ├── Narrative/        ← Terminal, MemoryFragment
│   │   ├── Echo/
│   │   ├── Puzzle/
│   │   ├── Hazards/          ← Spike, Pit
│   │   ├── Enemies/          ← Drone, Cop, EnemyBullet, Turret, TurretShot, EggTurret, PatrolCruiser, CruiserBomb (dựng bằng EchoGame → Enemies)
│   │   ├── Level/            ← camera rig, level manager, exit
│   │   └── UI/
│   ├── Scenes/
│   │   ├── Boot.unity
│   │   ├── MainMenu.unity
│   │   ├── Sandbox/          ← scene thử nghiệm, không đưa vào build
│   │   └── Levels/
│   ├── Scripts/
│   │   ├── Core/             ← EchoGame.Core.asmdef
│   │   ├── Gameplay/         ← EchoGame.Gameplay.asmdef
│   │   ├── UI/               ← EchoGame.UI.asmdef
│   │   └── Editor/           ← EchoGame.Editor.asmdef
│   ├── Settings/             ← Input Actions, Presets, Volumes (profile hậu kỳ)
│   └── Fonts/            ← mỗi font một thư mục: .ttf + license + Font Asset TMP (fnt_)
├── TextMesh Pro/          ← TMP Essential Resources (Unity tạo, commit, không sửa)
├── ThirdParty/
│   ├── WarpedCity/           ← asset gốc, KHÔNG sửa
│   ├── WarpedCity2/
│   └── LICENSES.md           ← license và credit của mọi asset ngoài
├── Tests/                    ← EchoGame.Tests.asmdef (tuỳ chọn)
└── Settings/                 ← thư mục Unity tự tạo
```

Ảnh bộ màu (4.4c) nằm ở `Art/Sprites/Wardrobe/<Bộ>/` và do menu EchoGame → Wardrobe → Build Colour Sets tạo từ khung gốc: không sửa tay, muốn đổi màu thì sửa Swaps trong asset `Colours_<Bộ>` rồi chạy lại menu.

Quy tắc: không bao giờ chỉnh sửa file trong `ThirdParty/`. Muốn chỉnh, copy sang `_Project/Art/` rồi sửa bản copy.

Phụ kiện (4.4d): PNG ở `Art/Sprites/Wardrobe/Accessories/spr_acc_<tên>.png`, vẽ theo **không gian đầu** của Wren (gốc = góc dưới trái hộp đầu ở khung idle-2, x hướng mặt, y lên; nguồn vẽ `task-4.4d/tools/items.py`). Thêm phụ kiện mới: PNG + asset `Accessory_<Tên>` (id `wren_head_<tên>` / `wren_neck_<tên>`, Offset) rồi chạy EchoGame → Wardrobe → Build Accessories; không thêm code. Khung nào phụ kiện lệch: sửa dòng đó trong `AccessoryAnchors_Wren` và bật **Locked**, đừng sửa builder.

Quy tắc tủ đồ (4.4c): mọi món đồ mang `characterId` (`wren`) và nằm trong catalog của đúng nhân vật; id món bắt đầu bằng id nhân vật. Nếu sau này có nhân vật mới thì nhân vật đó có catalog riêng, dùng chung ví token (hiện không có kế hoạch). `CosmeticSlot` lưu dạng số trong save: chỉ thêm giá trị mới ở cuối enum.

Quy tắc credits (4.4): mỗi asset ngoài mới (art, nhạc, âm thanh, font), kể cả file lẻ đặt ngoài `ThirdParty/` như nhạc `mus_*`, phải được ghi ở **3 chỗ cùng lúc**: `ThirdParty/LICENSES.md` (nguồn, license, vị trí), 05_Assets mục 1 và 8, và asset `Data/UI/Credits` (dòng người chơi thấy, tiếng Anh đơn giản, chỉ ký tự ASCII và `—` vì font Tiny5). License CC-BY bắt buộc ghi đúng câu tác giả yêu cầu.

## 2. Namespace

Theo cấu trúc thư mục: `EchoGame.<Assembly>.<Feature>`.

Ví dụ: `EchoGame.Core.Events`, `EchoGame.Gameplay.Commands`, `EchoGame.Gameplay.Echo`, `EchoGame.UI.Hud`.

Lưu ý: tránh đặt class tên `Echo` trùng với namespace. Dùng `EchoController`, `EchoManager`.

## 3. Đặt tên trong code

| Loại | Quy ước | Ví dụ |
|---|---|---|
| Class, struct, enum | PascalCase | `EchoManager` |
| Interface | `I` + PascalCase | `IResettable` |
| Class ScriptableObject | hậu tố `SO` | `LevelDataSO` |
| Method, property | PascalCase | `StartRun()`, `IsActive` |
| Field private | `_camelCase` | `_currentTick` |
| Biến cục bộ, tham số | camelCase | `echoCount` |
| Hằng số | PascalCase | `MaxEchoes` |
| Event / Action | `On` + động từ quá khứ | `OnRunEnded` |
| Bool | `is / has / can` | `_isRecording` |

## 4. Phong cách code

- Một class chính mỗi file; tên file trùng tên class.
- Dấu ngoặc nhọn xuống dòng (chuẩn C#).
- Thứ tự trong class: hằng số → field serialize → field private → property → Unity callback (`Awake`, `OnEnable`, `Start`, `FixedUpdate`, `Update`, `OnDisable`) → method public → method private.
- `[SerializeField] private` thay cho `public` field. Dùng `[Header]` và `[Tooltip]` cho Inspector gọn gàng.
- Đăng ký event trong `OnEnable`, huỷ trong `OnDisable`. Ngoại lệ: component tự bật/tắt (`enabled`) để tiết kiệm `Update` (vd. `RunEndFx`) thì đăng ký ở `Awake`, huỷ ở `OnDestroy`.
- Script có `[DefaultExecutionOrder]` dương (vd. `CharacterMotor` 100) chạy `Awake` / `OnEnable` **sau** script thường. Script thường không đọc trạng thái của chúng (Rigidbody, `Position`) trong `OnEnable`; dùng `transform` hoặc đợi `FixedUpdate` (lỗi `CharacterLandShake`, 4.1).
- Hiệu ứng juice (co giãn, bụi, rung, hậu kỳ) chỉ **nghe** event của motor / brain / level và chỉ đổi hình (con `Visual`, particle, camera, shader), không đụng collider hay Rigidbody, nên echo không lệch.
- Biến shader do C# đặt cho cả màn hình: Shader Graph Scope **Global**, tên `_PascalCase` (vd. `_RewindAmount`), C# dùng `Shader.SetGlobalFloat` với ID cache bằng `Shader.PropertyToID`; không sửa material asset lúc chạy (tránh git báo thay đổi).
- Không dùng LINQ, `new`, closure trong `FixedUpdate` / `Update`.
- Mọi thời gian gameplay người chơi thấy hoặc được chấm điểm (thời gian lượt, đồng hồ giải màn, sao) tính từ **tick** của `LevelManager` (`RunTimeLeft`, `SolveTime`), không cộng `Time.deltaTime` hay đọc `Time.time`: tạm dừng tự bị loại và kết quả không phụ thuộc FPS (4.4b).
- Chữ UI đổi thường xuyên (đồng hồ, số đếm): chỉ đặt lại khi giá trị hiển thị đổi, và dùng `TMP_Text.SetText("{0}:{1:00}", a, b)` thay vì ghép chuỗi để không cấp phát (4.4b).
- Không dùng `Find`, `FindObjectOfType`, `GetComponent` trong vòng lặp; cache ở `Awake`.
- Comment bằng tiếng Anh; method public có XML doc (`/// <summary>`).
- Không để magic number; đưa vào SO hoặc hằng số có tên.
- `[CreateAssetMenu]` dùng menu gốc `EchoGame/<Nhóm>/...`, ví dụ `EchoGame/Events/Int Event Channel`.
- Script thử nghiệm đặt ở `Scripts/Gameplay/Sandbox/` (namespace `EchoGame.Gameplay.Sandbox`), chỉ dùng trong scene Sandbox; asset thử đặt tên `EVT_Test_...`.
- Công cụ debug chạy trong game đặt ở `Scripts/UI/Diagnostics/` (namespace `EchoGame.UI.Diagnostics`; không đặt namespace `...Debug` vì sẽ che `UnityEngine.Debug`). Chúng tự gỡ khi `!Debug.isDebugBuild` và chỉ đọc, không sửa trạng thái gameplay. Phím debug nằm ở map `Dev` của `EchoInputActions` (F3 overlay, F5 tải lại scene).
- File C# sinh tự động (`Scripts/Gameplay/Input/EchoInputActions.cs`) không sửa tay; muốn đổi action hay phím thì sửa asset `_Project/Settings/EchoInputActions` (Auto-Save), Unity tự sinh lại.

Ví dụ:

```csharp
namespace EchoGame.Gameplay.Echo
{
    public class EchoManager : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private EchoController _echoPrefab;

        [Header("Broadcasting on")]
        [SerializeField] private IntEventChannelSO _echoCountChanged;

        private readonly List<EchoSlot> _slots = new List<EchoSlot>(4);

        public int Count => _slots.Count;

        /// <summary>Turns a finished run into the newest echo, replacing the oldest if full.</summary>
        public void AddEcho(Recording recording, in MotorSnapshot startState) { /* ... */ }
    }
}
```

## 5. Đặt tên asset

| Loại asset | Quy ước | Ví dụ |
|---|---|---|
| Sprite | `spr_<đối tượng>_<chi tiết>` | `spr_wren_run` |
| Animation clip | `anim_<đối tượng>_<hành động>` | `anim_Wren_Jump` |
| Animator Controller | `ac_<đối tượng>` | `ac_Wren` |
| Animator Override Controller | `aoc_<đối tượng>_<biến thể>` | `aoc_Wren_Ember` |
| Bộ màu (ColourSetSO) | `Colours_<Bộ>` (id: `<nhân vật>_colours_<bộ>`, không đổi sau khi phát hành) | `Colours_Ember`, `wren_colours_ember` |
| Catalog tủ đồ | `WardrobeCatalog_<Nhân vật>` | `WardrobeCatalog_Wren` |
| Phụ kiện (asset / sprite) | `Accessory_<Tên>` / `spr_acc_<tên>` | `Accessory_Cap` / `spr_acc_cap` |
| Vị trí đầu theo khung | `AccessoryAnchors_<Nhân vật>` | `AccessoryAnchors_Wren` |
| Sprite bộ màu | `spr_<nhân vật>_<bộ>_<tên khung gốc>` (builder đặt) | `spr_wren_ember_run-3` |
| Prefab | PascalCase | `PressurePlate.prefab` |
| Material | `mat_<tên>` | `mat_EchoGlitch`, `mat_Dust`, `mat_RunRewind` |
| Shader Graph | `sg_<tên>` | `sg_EchoGlitch`, `sg_RunRewind` |
| HLSL cho Custom Function | PascalCase, tên hàm `<Tên>_float` | `EchoSprite.hlsl` |
| Level data | `Level_<khu>-<số>` | `Level_1-03` |
| Event channel | `EVT_<tên>` | `EVT_EchoCountChanged` |
| Sprite UI | `spr_ui_<tên>`, trong `Art/Sprites/UI` | `spr_ui_echo_full` |
| Ảnh không phải sprite (icon game, Texture Type Default) | `tex_<tên>` | `tex_app_icon` (Player Settings → Default Icon, 5.1) |
| Font Asset (TextMeshPro) | `fnt_<tên font>`, cạnh file .ttf | `fnt_Silkscreen` |
| Logic tín hiệu | `Logic_<luật>` | `Logic_And` |
| Physics Material 2D | `phy_<tên>` | `phy_NoFriction` |
| Volume Profile | `vol_<khu hoặc tên>` | `vol_Undercity`, `vol_Tower`, `vol_RunEnd` |
| Audio cue | `Cue_<tên>` | `Cue_Jump` |
| Dialogue | `DLG_<màn>_<tên>` | `DLG_1-01_Intro` |
| Người nói (SpeakerSO) | `SPK_<tên>` | `SPK_ARC` |
| Memory Fragment | `FRG_<số>` (id trong asset: `frag_<số>`, không đổi sau khi phát hành) | `FRG_05` |
| Scene màn | `L<khu>-<số>_<TênNgắn>` | `L1-02_FirstPlate` |
| Audio file | `mus_` / `sfx_` + tên | `sfx_jump_01` |
| Audio Mixer | `mx_<tên>` | `mx_Main` |

## 6. Scene

- `Boot` (`Scenes/Boot.unity`) là scene số 0 trong File → Build Profiles → Scene List: object gốc `Services` (`Bootstrapper`, `SceneService`, `AudioService`, con `FadeCanvas` và `EventSystem` với `Input System UI Input Module`) sống suốt game nhờ `DontDestroyOnLoad`; khởi tạo dịch vụ rồi load *First Scene* = `MainMenu`. Scene List: `Boot` (0), `MainMenu` (1), rồi các màn. `MainMenu` dựng bằng EchoGame → UI → Build Main Menu Scene, không sửa tay. Dịch vụ toàn cục mới (Audio, Save) thêm vào object `Services` và đăng ký trong `Bootstrapper`.
- Code lấy dịch vụ bằng `ServiceLocator.TryGet` khi dịch vụ là tuỳ chọn (màn vẫn chạy khi tắt Play From Boot), `Get` khi bắt buộc.
- Mỗi màn là một scene riêng trong `Scenes/Levels`, tên `Level_<khu>-<số>` (vd. `Level_1-2`), chứa prefab `LevelRig` (`Prefabs/Level`): LevelManager, EchoManager, DebugOverlay, Main Camera, Global Light 2D, Background Light 2D, Global Volume, RunEnd Volume, ExitGate, FollowCamera (Cinemachine), LevelAudio, LevelDialogue (`LevelIntroDialogue`), Hud, DialogueBox, Journal, PauseMenu và Results (prefab lồng `Prefabs/UI`; ô Journal của PauseMenu trỏ tới Journal trong LevelRig, ô Level Manager của Results trỏ tới LevelManager trong LevelRig) và Wren (prefab lồng `Prefabs/Player/Wren`). TTrong mỗi scene chỉ chỉnh: `LevelManager.LevelData`, vị trí Wren, ExitGate và `FollowCamera` → Confiner 2D → Bounding Shape 2D = object `CameraBounds` của scene; không Apply các chỉnh này vào prefab. Điểm xuất phát là vị trí đặt Wren trong scene (`PlayerController` tự lưu lúc load qua `IResettable`).
- Địa hình: `Grid` ở (0, 0) trong scene (không nằm trong LevelRig) với 2 Tilemap:
  - `Ground`: layer `Ground`, Order in Layer −10, `TilemapCollider2D` Composite Operation = Merge, `CompositeCollider2D` Polygons, Rigidbody 2D Static. Graybox dùng `tile_graybox_block`; khi trang trí, đổi sang `tile_undercity_ground` bằng EchoGame → Tiles → Swap Tile (không tô lại, để collider giữ nguyên).
  - `Decor`: mặt tiền nhà, cửa sổ, ống…; Sorting Layer `Default`, Order −20, **không collider**.
  - Khu 2 (3.4): Ground chỉ chứa `tile_skyline_ground` (`#`, mái tím) và `tile_skyline_tower` (`=`, mái gạch đỏ), vẽ bằng builder; hai loại đặt cạnh nhau tự có viền tối. Decor của màn Skyline có cột đỡ do builder đặt (`Art/Tiles/SkylineDecor`), không vẽ tay vào chỗ đó. Tháp tròn (`O` / `U`) nằm trong object gốc `Landmarks` (Order −15, giữa Decor và Ground), **sau đường đi**: Wren đi xuyên thân tháp, chỉ mái là bệ một chiều. Mỗi màn Khu 2 có 1–2 tháp.
- Tile Palette tên `pal_<tên>`, tile tự tạo tên `tile_<tên>`, cả hai trong `Art/Tiles`. Ngoại lệ: tile do Unity sinh từ tileset gốc nằm trong thư mục con (`Art/Tiles/Undercity/`, `Art/Tiles/Skyline/`) và giữ tên sprite gốc (`tileset_N`); tile trang trí do builder tạo nằm trong `Art/Tiles/SkylineDecor/`. Palette Khu 2: `pal_Skyline` (tileset WC2 + `tile_skyline_ground` + `tile_skyline_tower`).
- Sprite sheet tự làm có nhiều sprite đặt tên `<sheet>_<loại>_<cột>_<viền>` (vd. `spr_skyline_ground_top_0_n`); tile đọc sprite theo tên, nên không đổi tên sprite trong Sprite Editor.
- Bệ, cửa và các thành phần giải đố đặt ngoài LevelRig, vị trí gõ số theo lưới (tâm ô = số nguyên + 0.5).
- Màn mới (từ 2.15) dựng bằng EchoGame → Level → Build Graybox Levels từ sơ đồ chữ trong `Scripts/Editor/Level/<Khu>Blueprints.cs` (03 mục Editor). Scene dựng ra có `Grid` với góc dưới trái sơ đồ ở ô (0, 0) và 3 object gốc: `Puzzle` (cửa `Door_<chữ>`, `PressurePlate_P`, `TimedButton_T`, `Lever_L`), `Narrative` (Terminal, MemoryFragment), `Hazards` (Spike). Chỉ trang trí (Decor, `Lights`, chữ trên tường) khi bố cục đã chốt; sau đó sửa bố cục bằng tay, không chạy lại builder. Mỗi màn có `DLG_<màn>_Intro`, `_Terminal`, `_Outro`.
- Chữ trên tường (vd. "19:47" ở 1-4): `Text - TextMeshPro` (3D) với `fnt_Silkscreen`, Sorting Layer `Default`, Order −15 (vẽ lên Decor), đặt ở gốc scene. Khu 2 (3.5): chữ viết lên mặt khối đất nên Order −9 (trước Ground −10), nằm trong `Props` (`WallText`), do builder đặt từ `PropSpec.WallText`.
- Nền parallax: prefab theo khu (`Prefabs/Level/Background_Undercity`, `Background_Skyline`), đặt trong scene mỗi màn; builder tự chọn theo `Zone`.
- Màn Khu 2 dựng bằng EchoGame → Level → **Build Skyline Levels** từ `SkylineBlueprints.cs` (menu Khu 1 không đụng tới). Scene thử Khu 2: `Scenes/Sandbox/Sandbox_Skyline` (có sẵn `DesyncTest`).
- Màn Khu 3 (3.6) dùng `Zone = LevelZone.Tower` trong `TowerBlueprints.cs`, dựng bằng EchoGame → Level → **Build Tower Levels**: cùng ký tự và tile với Khu 2, ánh sáng và `vol_Tower` do builder gán, **không chỉnh tay** đèn hay Volume trong scene (dựng lại sẽ ghi đè; muốn đổi số thì sửa hằng số trong `LevelGrayboxBuilder` / `TowerVolumeBuilder`). Cần chạy EchoGame → Art → Build Tower Volume một lần trước. Scene thử Khu 3: `Scenes/Sandbox/Sandbox_Tower` (bố cục 2-7, có `DesyncTest`), dùng để so sánh với `Level_2-7`. Màn 3-1 … 3-5 (3.7) sửa trong bản thiết kế `design/maps.py` rồi chạy `tools/gen_tower.py` (thư mục task 3.7 ngoài repo), không sửa tay `TowerBlueprints.cs` khi còn đổi bố cục. Trang trí Khu 3 chỉ dùng biển màu lạnh (Kanji, Box, Scroll, Mini) và chữ tên phòng; không đèn giao thông (trong nhà); màu ấm để dành cho 3-F.
- **Sửa bố cục sau khi màn đã qua các task khác (4.5):** sửa sơ đồ trong `<Khu>Blueprints.cs` (và `design/maps.py` của task tạo màn), mở scene màn đó, chạy EchoGame → Level → **Sync Ground Tiles With Blueprint**, kiểm tra số ô trong hộp thoại khớp số ô vừa sửa, Ctrl+S. Không chạy lại Build … Levels cho màn đã có thay đổi bằng menu (cổng, đoạn kết, graffiti) vì builder chép lại scene khuôn. Kiểm tra chỗ nhảy: Wren cao 2.875 ô, nhảy 3.5 ô, nên bậc cao 3 cần trần trống ít nhất 6.5 ô ngay trên mép bậc.
- **Số cân bằng** (max echo, par, thời gian lượt, mốc sao) sửa trong EchoGame → Level → **Balance Table**, không sửa tay từng `Level_*`; mốc sao theo luật ở 06 (lời giải gọn × 1.25).
- Sơ đồ Khu 2 (3.5): mỗi chữ thường được khai báo **đúng một lần** trong `Platforms` (vẽ 3 ô liền: nền di động `MovingPlatform_<chữ>`), `Lasers` (cột dọc: `LaserBarrier_<chữ>`) hoặc `Enemies` (một ô: `Turret_`, `Drone_`, `Cop_<chữ>`, từ 3.7 thêm `EggTurret_` (`EnemySpec.EggTurret`) và `Cruiser_<chữ>` (`EnemySpec.Cruiser`, ô vẽ là giữa thân xe) dưới gốc `Enemies`, tự gán Level Manager). `Q`, `R` là bệ thứ 2, 3; `W` là bệ thứ 4 (3.8, `PressurePlate_W`). `K` một chữ = terminal rộng 2 ô. Không vẽ gì bên trong cột tháp `O` / `U`. Hố chạm hàng đáy = rơi chết (`Pit_Bottom` trong `Hazards`). Khu 2 **sửa bố cục trong sơ đồ rồi dựng lại**, không sửa tay trong scene: đồ trang trí cũng nằm trong sơ đồ (`Props`), nên dựng lại không mất gì.
- Màn kết (3.8): `LevelBlueprint.HasEnding = true` thì builder đặt thêm object gốc `Ending` (camera, Iris, lõi, đồng hồ, mặt trời, Volume bình minh, `EndingDirector`, canvas `EndingCard`) theo vị trí cổng X; phòng chứa X phải rộng ít nhất 10 ô bên trái X (lõi ở X − 8.5) và hở trời phía trên. `LevelDataSO` của màn đó bật `Is Finale` (không có thoại cuối màn, không có màn hình kết quả). Chỉnh đoạn kết bằng số trong `EndingSceneBuilder` / Inspector `EndingDirector` rồi dựng lại; không sửa tay trong scene. Chỉ một màn kết mỗi chương.
- Đo lệch echo ở một màn thật: EchoGame → Level → **Add Desync Test To Open Level** (gắn tạm `DesyncTest` đã nối dây), đo xong xoá object đó rồi mới lưu scene.
- Đối tượng cần trở lại trạng thái đầu mỗi lượt thì implement `IResettable` (`EchoGame.Gameplay.Level`); `RestoreState()` chỉ đặt lại trạng thái, không phát command và không phát event gameplay.
- Màn mới: tạo `Level_<khu>-<số>` trong `Data/Levels` (điền `Level Id` dạng `1-02`, `Scene Name` = tên scene), thêm scene vào Scene List, rồi kéo level data vào đúng khu trong `Data/Levels/LevelCatalog` theo thứ tự chơi. Không đổi `Level Id` sau khi phát hành (save lưu theo id).
- Level data dùng trong Sandbox đặt tên `Level_Test_<tên>` (vd. `Level_Test_Sandbox`).
- Để test một màn: mở scene rồi bấm Play. `PlayFromBoot` (Editor) tự chạy Boot trước rồi load đúng scene đang mở (kể cả Sandbox). Tắt ở EchoGame → Play From Boot khi cần chạy thẳng scene.
- Scene trong `Sandbox/` không đưa vào build.

- Kẻ địch (3.2): kéo prefab `Prefabs/Enemies/Drone` hoặc `Cop` vào object gốc `Enemies` của scene (ngoài LevelRig), **gán ô `Level Manager`** (LevelManager trong LevelRig). Drone: `Points` tương đối, điểm đầu (0, 0); tuyến bay không chạm tường hay nền di động (drone đang lao mà chạm Ground là nổ). Cop: gốc ở chân, Y = mặt sàn; `Patrol Left` / `Patrol Right` nằm trên sàn liền (cop không có trọng lực). Tháp canh / Egg turret (3.3): gốc ở chân, Y = mặt sàn; hướng bằng `Starts Facing Right`; nhịp tháp canh (`Period Seconds`, `First Shot Seconds`) chỉnh trên từng tháp vì là dữ liệu bố cục màn. Patrol Cruiser (3.3b): gốc ở **giữa xe**; `Lane Left` / `Lane Right` tương đối chỗ đặt, chỗ đặt là điểm xuất phát mỗi lượt; hướng bay đầu bằng `Starts Facing Right`; nhịp (`Period Seconds`, `First Shot Seconds`) trên từng xe; làn bay và thân xe (3.75 × 1 ô) không chạm tường. Thông số chung trong `Data/Settings/Enemy_Drone`, `Enemy_Cop`, `Enemy_Turret`, `Enemy_EggTurret`, `Enemy_Cruiser`; không chỉnh từng con. Object bị tắt sẵn trong scene vẫn được `ResetRegistry` gom, nên `IResettable` mới phải bỏ qua khi chưa `Awake`.
- Memory Fragment của màn: kéo prefab `MemoryFragment` (`Prefabs/Narrative`) vào gốc scene, đặt tâm ở toạ độ `.5` (mép sprite 16 × 16 nằm đúng lưới), gán `FRG_` của màn. Mỗi màn tối đa một mảnh (02_Story 9).

**Physics layer** (Project Settings → Tags and Layers):

| Layer | Số | Dùng cho |
|---|---|---|
| `Ground` | 6 | Sàn, tường, bục mà nhân vật đứng được (`PlayerMovementSO.GroundLayers`) |
| `Player` | 7 | Wren |
| `Echo` | 8 | Mọi tiếng vọng |
| `Hazard` | 9 | Vùng nguy hiểm (gai, vực, laser) và thân kẻ địch, đạn của kẻ địch: collider trigger (+ component `Hazard`, trừ đạn). `HazardSensor` của nhân vật lọc theo layer này |
| `EchoPlatform` | 10 | Bệ trên đầu echo (`EchoPlatform`, tạo bằng code). Có trong `PlayerMovementSO.GroundLayers` |
| `CameraBounds` | 11 | Biên camera của màn (`BoxCollider2D` trigger cho `CinemachineConfiner2D`). Tắt mọi va chạm trong Physics 2D → Layer Collision Matrix |
| `Interactable` | 12 | Vùng trigger của vật bấm E được (`Lever`, `Terminal`). `CharacterInteractor` lọc theo layer này |
| `Pickup` | 13 | Vật nhặt bằng cách chạm (`MemoryFragment`). Chỉ va chạm với `Player` trong Layer Collision Matrix, nên echo không bao giờ chạm |

**Sorting Layer** (thứ tự vẽ, từ sau ra trước): `Background` (nền parallax: Far −30, Mid −20, Near −10) → `Default` (xe bay nền −27 / −23, Decor −20, Ground −10, biển neon và đèn giao thông −9, đồ vật giải đố Wren đứng chồng lên −5 … −2 (Terminal −5 / −4, cổng thoát / cần gạt / bệ / nút −3 / −2, fragment −2), tiếng vọng −1, Wren 0, kẻ địch 1, đạn 2, chữ E 20) → `Foreground` (tiền cảnh, chưa dùng). **Không để hai sprite có thể chồng lên nhau cùng Order** (cùng Sorting Layer, cùng Z): Unity tự chọn cái nào ở trước và Editor với bản build có thể chọn khác nhau (4.3: Wren bị vẽ sau cổng thoát chỉ trong bản build). Khi thêm Sorting Layer mới phải tick nó trong **Target Sorting Layers** của đúng một Global Light trong prefab LevelRig (`Global Light 2D` cho lớp gameplay, `Background Light 2D` cho lớp nền), nếu không sprite Lit ở layer đó sẽ đen.

Thành phần giải đố: cửa (`Door`) và nền di động (`MovingPlatform`, Rigidbody2D Kinematic) đặt layer `Ground` để mọi nhân vật va chạm và đứng được; rào laser (`LaserBarrier`) đặt layer `Hazard`; vùng trigger (`PressurePlate`, `TimedButton`, `ExitGate`) giữ layer như prefab gốc; `Lever` đặt layer `Interactable`.

**Thứ tự chạy `FixedUpdate`** (`[DefaultExecutionOrder]`): `LevelManager` −100 → `EchoPlatformRules` −95 → kẻ địch (`EnemyBrain`, bước luôn đạn của mình) −65 → `HazardSensor` −60 → nguồn tín hiệu (`PressurePlate`, `TimedButton`) −50 → `MovingPlatform` −40 → `PlayerController` 0 → `EchoController` 50 → `CharacterMotor` 100 → `EchoPlatform` 110 → `CommandRecorder` 1000. (Sandbox: `DesyncTestRunner` −90.) Script mới ảnh hưởng tới vật lý phải chọn chỗ trong chuỗi này. `Lever` không có `FixedUpdate`: nó đổi trong lệnh Interact của controller (0) hoặc echo (50).

Ma trận va chạm (Project Settings → Physics 2D → Layer Collision Matrix): tắt `Echo`×`Echo` (GDD 4.5) và `Echo`×`Player` (thân echo không bao giờ va Wren; echo rắn là nhờ `EchoPlatform`). `EchoPlatform` chỉ bật với `Player` và `Echo`. `Pickup` chỉ bật với `Player`. Các cặp còn lại để bật.

### Âm thanh
- Code chỉ phát `AudioCueSO` (`Data/Audio/Cue_<Tên>`), không cầm `AudioClip`. Đổi tiếng = kéo clip khác vào cue.
- Mixer `Audio/Mixers/mx_Main`: `Master` → `Music`, `SFX` (→ `Echo`), `UI`. Tham số expose: `MasterVolume`, `MusicVolume`, `SfxVolume`, `UiVolume`, và từ 4.2 `MusicCutoff` (Cutoff freq của Lowpass Simple trên Music), `MusicEchoWet` (Wetmix của Echo trên Music) (tên phải khớp với `AudioService`). Nhóm Music: Attenuation → Lowpass Simple (mặc định 22000 Hz) → Echo (Delay 450 ms, Decay 35 %, Drymix 100 %, Wetmix 0); giá trị lúc chơi do `MusicLayersSO` quyết định, không chỉnh tay trong mixer.
- Tiếng do echo tạo ra đi kênh `Echo` (-6 dB, Lowpass 2500 Hz, Echo 120 ms / decay 0.35 / wet 0.45).
- SFX: WAV mono 44.1 kHz, Load Type *Decompress On Load*, PCM. Nhạc: Load Type *Streaming*, Vorbis (nhạc tự làm để trong `Audio/Music/mus_<tên>_01.wav`, cue `Cue_Music_<Tên>` kênh Music, max voices 1).
- Tiếng menu: `Cue_UiMove` (chọn dòng), `Cue_UiConfirm` (bấm / mở menu tạm dừng), `Cue_UiBack` (quay lại / đóng), `Cue_UiLocked` (màn bị khoá), kênh `Ui`. Thanh Sound chỉnh cả bus `Sfx` và `Ui`.
- Thành phần giải đố mới: gắn `SignalAudio` vào prefab. Nhân vật mới: `CharacterAudio`. Kẻ địch: `EnemyAudio` (cue `Cue_Enemy*`, `Cue_Turret*`). Âm thanh cấp màn thêm vào `LevelAudio`.

## 7. Thiết lập import sprite

Áp dụng bằng **Preset** (lưu ở `_Project/Settings/Presets/`), gán mặc định trong Preset Manager:

| Thuộc tính | Giá trị |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Pixels Per Unit | 16 |
| Filter Mode | Point (no filter) |
| Compression | None |
| Generate Mip Maps | Tắt |

**Ngoại lệ sprite UI** (`Art/Sprites/UI`): Pixels Per Unit = **100** (bằng Reference Pixels Per Unit của Canvas), để 1 pixel sprite = 1 đơn vị Canvas = 1 pixel game; các ô khác giữ như bảng. `HudPrefabBuilder` tự đặt.

**UI và chữ:** Canvas Screen Space - Overlay + `CanvasScaler` Constant Pixel Size + `PixelCanvasScaler` (cùng hệ số với Pixel Perfect Camera; từ 5.1 là số lẻ cho kín màn hình, Fill Screen bật); mọi vị trí, kích thước UI là số nguyên pixel trên khung 384 × 216; `Raycast Target` tắt cho hình / chữ không bấm được. Font Asset pixel: Render Mode RASTER_HINTED, Sampling Point Size = lưới gốc của font (Silkscreen, Tiny5: 8), cỡ chữ dùng bội số của nó (8, 16). Silkscreen (chỉ chữ hoa) cho tiêu đề / HUD; Tiny5 cho hội thoại và chữ dài, kể cả tên người nói. Chữ trong hộp thoại tối đa 3 dòng (~180 ký tự mỗi câu). UI, hiệu ứng và mọi thứ phải chạy trong lúc tạm dừng dùng `Time.unscaledTime` / `unscaledDeltaTime`.

**Terminal:** đặt prefab `Terminal` ở gốc scene (ngoài LevelRig), gốc prefab là chân nên Y = mặt sàn; mỗi terminal gán một `DLG_`. Đoạn mở đầu màn gán ở ô *Intro Dialogue* của `LevelDataSO` (`DLG_<màn>_Intro`), đoạn cuối màn ở ô *Outro Dialogue* (`DLG_<màn>_Outro`), mỗi đoạn 2–4 câu.

Spritesheet: Sprite Mode = Multiple, cắt bằng Sprite Editor theo ô. Gom sprite theo khu vực vào **Sprite Atlas**.

Nhân vật có mỗi frame là một file (Wren, 71 × 67): Sprite Mode = Single, **Pivot = Custom ở giữa hai bàn chân** (Wren: X `0.5211`, Y `0`, tức cột pixel 37, hàng dưới cùng), để lật trái/phải không lệch và chân khớp đáy collider.

**Prefab nhân vật** (Wren, Echo): gốc chứa Rigidbody2D, BoxCollider2D (tâm collider = gốc; Wren 0.75 × 2.875), motor và các script; hình nằm ở object con `Visual` (SpriteRenderer + Animator, Position Y = −nửa chiều cao collider). `CharacterAnimator` ở gốc trỏ tới Animator và SpriteRenderer của `Visual`. Đổi collider thì chỉ dời `Visual`, không import lại sprite.

**Vật giải đố có sprite pixel** (Door, PressurePlate, TimedButton, Lever, ExitGate, Spike; từ 2.16): collider và logic ở object gốc, scale gốc dùng để đổi kích thước vùng va chạm như graybox; hình nằm ở con `Visual` (SpriteRenderer + `PixelSpriteFit`, bù scale cha để pixel không méo; vật dài như cửa dùng Draw Mode Tiled hoặc 9-slice). Renderer graybox cũ ở gốc để tắt, không xoá (script còn trỏ tới để đổi màu khi cần). Sprite tự vẽ tên `spr_<tên>` trong `Art/Sprites/Puzzle` hoặc `Art/Sprites/Environment`, import Full Rect, PPU 16, Point, không nén.

**Sprite gameplay quá to (từ 3.3b):** không thu nhỏ bằng Scale trong Unity (pixel to nhỏ lẫn lộn, lệch tông với Wren). Vẽ lại ở cỡ nhỏ hơn (vd. gộp mỗi ô 2 × 2 pixel giữ màu chiếm đa số, sửa tay chi tiết bị vỡ như chữ) và lưu thành `spr_<tên>` trong `Art/Sprites/Enemies` (vd. `spr_cruiser` từ `v-police`). Xe bay nền (2.17) chỉ trang trí nên vẫn được dùng scale.

**Đồ trang trí sống (2.17):** biển neon (`NeonSign_*`) và đèn giao thông (`TrafficLight`) đặt dưới object `Props` ở gốc scene màn, Order −9 (sau vật giải đố, echo, Wren). Biển treo sát trần hoặc gắn sát mặt tường, không lơ lửng giữa trời; cách cửa, bệ, nút, cần gạt, terminal, fragment, cổng ít nhất 1 ô; biển ngang không đặt trên đường nhảy (dễ tưởng là bệ). Toạ độ là bội số 1/16; biển rộng lẻ pixel gắn mép phải vào tường ở x = W thì gốc ở `W − (w + 1)/32`, gắn mép trái thì `W + (w − 1)/32` (w tính bằng pixel). `TrafficLight` có gốc ở chân cột: Y = mặt sàn. Thông số chạy (nhấp nháy, pha đèn, xe bay) nằm trong SO ở `Data/Settings` (`AmbientTraffic_`, `NeonFlicker_`, `TrafficLight_` + tên khu).
**Khu 2 (3.5):** builder đặt đồ trang trí từ danh sách `Props` của sơ đồ (`PropSpec.Sign("Screen", x, y)`, `TrafficLight(x, y)`, `WallText(...)`); toạ độ là tâm biển (chân cột với đèn giao thông), lấy số nguyên hoặc .5 là đúng lưới pixel (con `Visual` tự bù cạnh lẻ). Biển chỉ gắn **hẳn trên mặt khối đặc** (gạch `=`, mái `#`, tường, khối trần), không chồng lên khoảng trống Wren đi lại; đèn giao thông đứng trên sàn có ít nhất 4 ô trống phía trên. Nền `Background_Skyline` có xe bay (`Traffic`) dùng chung `AmbientTraffic_Undercity`.

**Tilemap Decor:** mặt tiền, biển, ống chỉ vẽ lên tilemap `Decor` (Order −20, không collider). Ground chỉ chứa `tile_undercity_ground`; vẽ nhầm lên Ground thì chạy EchoGame → Level → Move Facade Tiles From Ground To Decor.

**Animation:** clip `anim_<Đối tượng>_<Hành động>` và controller `ac_<đối tượng>` trong `Art/Animations/<Đối tượng>/`. Đặt **Samples** của clip trước khi thả sprite vào timeline (Unity mặc định 60). Tên state trong controller phải đúng tên `CharacterAnimator` gọi: `Idle`, `Run`, `Jump`, `Fall`, `Hurt`. Không cần transition.

## 8. Git

- `.gitignore` chuẩn cho Unity (bỏ `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/`).
- Git LFS cho: `*.png`, `*.psd`, `*.aseprite`, `*.wav`, `*.mp3`, `*.ogg`, `*.ttf`, `*.otf`.
- Unity: Version Control = Visible Meta Files, Asset Serialization = Force Text.
- Nhánh: `main` luôn chạy được; làm tính năng trên `feature/<tên>`.
- Commit message: `<loại>(<phạm vi>): <mô tả>`, ví dụ `feat(echo): add FIFO replacement`, `fix(puzzle): door not resetting`. Loại: feat, fix, refactor, art, audio, level, docs, chore (cấu hình, thiết lập project).
- Commit sau mỗi tính năng chạy được, không gom cả tuần vào một commit.
