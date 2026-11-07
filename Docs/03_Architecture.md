# 03 — Kiến trúc kỹ thuật

> Phiên bản: v0.1.1 — 06/11/2026 (cập nhật đến task 2.16)
> Mục tiêu: code dễ mở rộng, dữ liệu tách khỏi logic, và các design pattern được dùng có lý do rõ ràng.

---

## 1. Ý tưởng trung tâm

**Một bộ code di chuyển, hai nguồn điều khiển.** Wren và tiếng vọng dùng chung `CharacterMotor`. Khác biệt duy nhất là nguồn Command:

```
Wren:       InputReaderSO ──► PlayerController ──► ICommand ──► CharacterMotor
                                    │
                                    └──► CommandRecorder ──► Recording
                                                                │
Tiếng vọng: Recording ──► EchoController ──► ICommand ──► CharacterMotor
```

Đây là phần nên trình bày đầu tiên khi bảo vệ đồ án: Command Pattern cho phép ghi, lưu và phát lại hành vi mà không cần code riêng cho tiếng vọng.

## 2. Assembly và phụ thuộc

```
EchoGame.Core      (không phụ thuộc gì trong project)
     ▲
EchoGame.Gameplay  (dùng Core)
     ▲
EchoGame.UI        (dùng Core, Gameplay)

EchoGame.Editor    (dùng tất cả, chỉ chạy trong Editor)
EchoGame.Tests     (EditMode tests, tuỳ chọn)
```

Quy tắc: Core không được biết Gameplay hay UI tồn tại. Gameplay không được tham chiếu UI. UI chỉ đọc trạng thái qua Event Channel, interface hoặc thuộc tính chỉ đọc của component Gameplay được gán bằng reference (vd. `HudPresenter` đọc `LevelManager.RunTimeLeft`); UI không bao giờ gọi hàm làm đổi trạng thái gameplay.

## 3. Các hệ thống

### Core (`EchoGame.Core`)
| Thành phần | Vai trò |
|---|---|
| `EventChannelSO<T>`, `VoidEventChannelSO`, `IntEventChannelSO`, `BoolEventChannelSO` | Kênh sự kiện dạng ScriptableObject; tạo asset qua Create → EchoGame → Events |
| `Services/ServiceLocator` | Danh bạ tĩnh dịch vụ toàn cục, khoá theo interface: `Register<T>`, `TryGet<T>`, `Get<T>` (báo lỗi nếu thiếu), `Unregister<T>` (chỉ gỡ khi đúng instance đã đăng ký). Tự xoá sạch mỗi lần Play (`SubsystemRegistration`, vì domain reload tắt). Lấy dịch vụ một lần trong Awake / Start / OnEnable rồi cache |
| `Scenes/ISceneService`, `Scenes/SceneService` | Load scene sau màn đen: tối dần → `LoadSceneAsync` (Single) → chờ 1 frame → sáng dần (0.35 s mỗi chiều, unscaled time, mỗi bước tối đa 1/30 s). `LoadScene(name hoặc đường dẫn .unity)`, `ReloadActiveScene()`, `IsTransitioning`; đang chuyển thì bỏ qua yêu cầu mới. Màn đen là `CanvasGroup` trên Canvas Overlay Sort Order 1000. Trong Editor, đường dẫn `.unity` load được cả scene không có trong build (Sandbox) |
| `Audio/IAudioService`, `Audio/AudioService` | Trên object `Services` của Boot, đăng ký trong `Bootstrapper`. `Play(cue)`, `PlayAt(cue, vị trí[, kênh])`, `PlayMusic(cue)` (đang phát đúng cue đó thì không làm gì, nên nhạc chạy liền qua F5 và các màn cùng khu), `StopMusic()`, `SetVolume` / `GetVolume(AudioBus)` (0..1 **tương đối với mức trong mixer**: 1 = mix gốc, vd. Music −3.5 dB; mức gốc đọc từ mixer lần đầu cần, không đọc trong Awake). SFX dùng pool 24 `AudioSource` tạo sẵn (không cấp phát khi phát; hết chỗ thì lấy nguồn phát lâu nhất); nhạc dùng 2 nguồn crossfade 1.5 s (unscaled). `PlayAt` pan trái / phải theo vị trí trên màn hình (tối đa 0.5) và nhỏ dần khi ra ngoài màn hình (tắt hẳn ở cách tâm 2 nửa màn hình). Dùng `System.Random` riêng, không đụng `UnityEngine.Random` của gameplay |
| `Audio/AudioCueSO`, `AudioChannel`, `AudioBus`, `AudioMath` | Cue: danh sách clip (chọn ngẫu nhiên, không lặp liền), kênh (`Sfx` / `Echo` / `Ui` / `Music`), âm lượng, cao độ, độ ngẫu nhiên, `minInterval` (bỏ lần phát quá sát nhau), `maxVoices`. `AudioBus` (Master / Music / Sfx / Ui) là núm âm lượng cho menu cài đặt; `AudioMath` đổi 0..1 ↔ dB. Tạo qua Create → EchoGame → Audio → Audio Cue |
| `Save/ISaveService`, `Save/JsonSaveService`, `Save/SaveData`, `Save/LevelRecord`, `Save/SettingsData` | Một slot lưu (mục 10). `JsonSaveService` (class C# thường, test được bằng thư mục tạm) đọc `Application.persistentDataPath/save.json` **một lần** lúc khởi tạo; `Data` (không bao giờ null), `Save()` (ghi ra `save.json.tmp` rồi `File.Replace`, giữ bản cũ `save.json.bak`; lỗi ghi thì cảnh báo, trả false), `DeleteAll()`. File hỏng / rỗng thì đọc bản `.bak`, vẫn hỏng thì bắt đầu trống; id rỗng hoặc trùng bị bỏ khi đọc, màn trùng giữ kỷ lục tốt hơn, âm lượng kẹp 0..1; file version 1 nhận cài đặt mặc định |
| `Settings/GameSettings` | Hàm tĩnh áp `SettingsData`: `ApplyVolumes` (Music → bus Music, Sound → bus Sfx và Ui qua `IAudioService.SetVolume`), `ApplyFullscreen` (bật: `FullScreenWindow` độ phân giải màn hình; tắt: cửa sổ = bội số nguyên lớn nhất của 384 × 216 cao ≤ 85% màn hình, `WindowSize` có test; chỉ đổi khi khác chế độ hiện tại; bỏ qua trong Editor) |
| `Boot/Bootstrapper` | Trên object gốc `Services` của scene Boot (`[DefaultExecutionOrder(-1000)]`): `DontDestroyOnLoad`, đăng ký `ISceneService`, `IAudioService` và `ISaveService` (tạo `JsonSaveService` ngay trong `Awake`, không cần component), trong `Start` áp cài đặt đã lưu (`GameSettings.Apply`; mixer bỏ qua `SetFloat` trong Awake), rồi load *First Scene* (`MainMenu`). Trong Editor, nếu `SessionState` có scene yêu cầu (`EditorStartSceneKey`) thì load scene đó. Boot bị load lần nữa thì tự huỷ bản mới |

### Gameplay (`EchoGame.Gameplay`)
| Thư mục | Thành phần | Vai trò |
|---|---|---|
| `Input/` | `InputReaderSO`, `EchoInputActions` (sinh tự động) | Bọc Input System, phát C# event; Gameplay không gọi Input System trực tiếp. Script dùng input gọi `EnableGameplayInput()` trong `OnEnable`. Map `Dev` (công cụ debug, F3 = `ToggleOverlay`) tách khỏi Gameplay, bật bằng `EnableDevInput()`, vẫn chạy khi input gameplay bị tắt. Map `Dialogue` (`Advance`: E / Space / Enter, tay cầm South / West) chỉ bật khi hộp thoại mở (`EnableDialogueInput()` / `DisableDialogueInput()`, event `OnAdvanceDialoguePressed`); lúc đó Gameplay tắt nên phím đọc tiếp không tới Wren. Phím đang giữ lúc map bật không tính là bấm. Gameplay có `OpenJournal` (J / Tab / RB). Map `Journal` (`PreviousEntry` W / ↑, `NextEntry` S / ↓, `CloseJournal` J / Tab / Esc / Backspace / B / RB) chỉ bật khi nhật ký mở (`EnableJournalInput()` / `DisableJournalInput()`). Map `Menu` (`Back`: Esc / Backspace / B / Start, event `OnMenuBackPressed`) bật khi một menu đang hiện (`EnableMenuInput()` / `DisableMenuInput()`); chọn dòng và bấm trong menu đi qua EventSystem (`InputSystemUIInputModule`, hành động UI mặc định) trong Boot |
| `Commands/` | `ICommand`, `MoveCommand`, `JumpPressCommand`, `JumpReleaseCommand`, `InteractCommand` | Hành động có thể ghi và phát lại |
| `Commands/` | `CommandRecorder`, `Recording`, `TimedCommand`, `ICommandSource` | Ghi command theo tick. `CommandRecorder` nằm cùng GameObject với nguồn command (`PlayerController` implement `ICommandSource`), nên Commands không phụ thuộc Player |
| `Commands/` | `RecordingPlayback` | Class C# thường, phát lại một `Recording` đã khoá theo tick (`Begin`, `Step`, `IsFinished`); test được bằng EditMode |
| `Actors/` | `CharacterMotor`, `IControllable`, `PlayerMovementSO`, `MotorSnapshot`, `HazardSensor`, `CharacterAnimator` | Vật lý di chuyển dùng chung. Motor tự tính trọng lực từ `JumpHeight` + `TimeToApex` (Rigidbody2D Gravity Scale = 0), đọc SO mỗi tick nên chỉnh lúc Play có hiệu lực ngay. `CaptureSnapshot()` / `RestoreSnapshot()` lưu và khôi phục toàn bộ trạng thái di chuyển (Memento). `HazardSensor` (dùng chung cho Wren và echo) mỗi tick hỏi thân nhân vật có chồng lên vùng layer `Hazard` không, phát `OnHazardTouched` mỗi tick còn chạm. Kiểm tra mặt đất bỏ qua collider bị `Physics2D.IgnoreCollision` với thân nhân vật; đứng trên mặt đất di chuyển (`IMovingGround`, vd. đầu echo) thì chạy theo vận tốc của nó (`GroundVelocity`). `RestoreSnapshot()` kiểm tra mặt đất ngay, nên sau reset `IsGrounded` đúng từ tick 0. `CharacterAnimator` (dùng chung cho Wren và echo) đọc motor trong `Update` và chọn animation Idle / Run / Jump / Fall / Hurt bằng `Animator.Play`, lật hình theo `FacingDirection`; chỉ hiển thị, không ảnh hưởng vật lý. Hurt do `PlayerController` bật khi vào state Dead (`SetHurt`) Event chỉ để nghe (âm thanh, hiệu ứng): `OnJumped` (tick bắt đầu nhảy, kể cả coyote), `OnLanded(fallSpeed)` (tick chạm đất sau khi ở trên không; `RestoreSnapshot` không bắn). |
| `Actors/` | `IInteractable`, `CharacterInteractor` | Tương tác (E). `CharacterMotor.Interact()` phát C# event `OnInteractPressed`; `CharacterInteractor` (trên gốc Wren và Echo) lúc đó gọi `Collider2D.Overlap` với layer `Interactable` (trigger) và gọi `Interact(this)` trên vật **gần nhất**. Chỉ truy vấn khi bấm, không tốn gì ở tick khác. Vật chỉ cho Wren dùng (terminal) tự lọc theo layer của interactor |
| `Actors/` | `CharacterAudio` | Trên Wren (kênh `Sfx`) và Echo (kênh `Echo`), `[DefaultExecutionOrder(110)]`: bước chân mỗi 0.5 s khi chạy trên mặt đất (cùng ngưỡng với `CharacterAnimator`), nhảy (`OnJumped`), tiếp đất nếu rơi nhanh hơn 3 đơn vị/s (`OnLanded`). Chỉ nghe motor, không đổi chuyển động |
| `Player/` | `PlayerController`, `PlayerState`, `PlayerStates` (Idle / Run / Jump / Fall / Dead / Finished), `PlayerStateId` | Nhận input, phát command theo tick; event `OnCommandIssued` (cho `CommandRecorder`) và `OnStateChanged` (cho animation, âm thanh); `Kill()` chuyển sang Dead (gọi khi `HazardSensor` cùng object báo chạm nguy hiểm); `Finish()` (chạm cổng thoát) chuyển sang Finished: đứng yên, bỏ qua input, không chết được nữa. Implement `IResettable`: điểm xuất phát là vị trí đặt Wren trong scene, mỗi lượt mới về lại đó ở Idle |
| `Echo/` | `EchoController` | Phát lại `Recording` vào `CharacterMotor` qua `RecordingPlayback`; `Play(recording, startState)`, `Despawn()`, `Vanish()` (chạm nguy hiểm: ẩn đến hết lượt, giữ bản ghi, lượt sau `Play()` hiện lại; `IsVanished`), event `OnPlaybackFinished(EchoController)`, `OnVanished(EchoController)`. Prefab `Prefabs/Echo/Echo.prefab` (layer `Echo`, màu `78DCFF` alpha 140). Mục Solid Top: tạo `EchoPlatform` lúc echo được tạo (pool), bật / tắt cùng echo |
| `Echo/` | `EchoPlatform`, `EchoPlatformRules` | `EchoPlatform`: bệ mỏng 2 px trên đầu echo, GameObject riêng, Rigidbody2D Kinematic, layer `EchoPlatform`, `[DefaultExecutionOrder(110)]` `MovePosition` theo echo (không bị đẩy). `EchoPlatformRules` (trên object `EchoManager`, `[DefaultExecutionOrder(-95)]`) mỗi tick bật / tắt va chạm từng cặp: chân ở trên mặt bệ thì rắn; Wren đứng lên mọi echo, echo chỉ đứng lên echo cũ hơn. `Solid Only When Grounded` (mặc định bật, 2.16): bệ chỉ rắn khi echo chủ `Motor.IsGrounded`, nên không nhảy tiếp được từ đầu một echo đang nhảy (luật áp cho cả Wren lẫn echo đứng trên) |
| `Echo/` | `EchoManager`, `EchoFactory` | `EchoManager` giữ tối đa `maxEchoes` slot (cũ nhất trước), mỗi slot gồm echo + `Recording` + `MotorSnapshot` đầu lượt **của chính lượt đó**. `AddEcho` (đầy thì thay echo cũ nhất, FIFO), `RemoveNewest` (Q), `Clear` (R), `PlayAll`; event `OnEchoCountChanged`, `OnEchoFinished`, `OnEchoVanished`, `OnEchoRemoved`(bắn ngay trước khi echo đang hiện bị thay / Q / R), kênh `EVT_EchoCountChanged`. Chỉ đổi slot khi `LevelManager` gọi, ở ranh giới tick. `EchoFactory` (class C# thường) bọc `UnityEngine.Pool.ObjectPool`, tạo sẵn `maxEchoes` echo lúc vào màn (`Prewarm`), nên không `Instantiate` khi đang chơi |
| `Echo/` | `EchoVanishEffect` | Trên object `EchoManager` (LevelRig). Khi echo tan biến (`OnEchoVanished`) hoặc bị thay / xoá (`OnEchoRemoved`), lấy một "bóng" SpriteRenderer tạo sẵn (pool 4), chép sprite, hướng, vị trí, material của echo rồi tăng `_Dissolve` 0 → 1 trong 0.4 s bằng `MaterialPropertyBlock`. Echo thật vẫn ẩn đúng tick; chỉ hiển thị, không ảnh hưởng vật lý hay echo |
| `Level/` | `LevelManager`, `LevelState`, `LevelStates`, `LevelStateId`, `RunEndReason` | Vòng đời lượt (State pattern, xem mục 7). Gọi `EchoManager.Initialize(maxEchoes)` lúc Start (bỏ qua khi màn không có echo, `LevelDataSO.UsesEchoes` = false: F bị bỏ qua, lượt không hết giờ, lượt kết thúc không thành echo), cập nhật echo khi lượt kết thúc và `PlayAll()` khi lượt bắt đầu. `RunEndReason.CreatesEcho()` cho biết lượt có thành echo không. `RunTimeLeft` (chỉ đọc): số giây còn lại của lượt tính theo tick, 0 khi không ghi; HUD đọc. Tạm dừng: nghe `EVT_DialogueToggled`, `EVT_JournalToggled` và `EVT_PauseToggled`, đếm số lớp phủ đang mở → `SetPaused(bool)` (`Time.timeScale` 0 / 1, tắt input gameplay; mục 7), `IsPaused`. Hoàn thành màn: `ISaveService.Data.RecordLevelCompleted(levelId, số echo)` và `Save()` nếu là lần đầu hoặc ít echo hơn (một lần mỗi màn, nên ghi file trong tick được); giữ kết quả cho màn kết quả: `CompletedEchoes`, `BestEchoes` (tính cả lần này), `IsNewBest` (chỉ khi phá kỷ lục cũ). `RequestRestart()`: như R, dùng cho nút Replay |
| `Level/` | `LevelDataEventChannelSO` | Kênh sự kiện mang `LevelDataSO` (`EVT_LevelCompleted`); nằm ở Gameplay vì Core không biết `LevelDataSO` |
| `Level/` | `LevelCatalogSO`, `LevelProgress` | `LevelCatalog` (`Data/Levels`): các khu (tên + danh sách `LevelDataSO`) theo thứ tự chơi; `Count`, `Get(i)`, `IndexOf`, `LevelIds`, `AreaNameOf(i)` (dựng danh sách phẳng một lần). Chỉ đưa vào màn đã có scene trong Scene List. `LevelProgress` (hàm thuần, test được): `IsUnlocked` (màn đầu, hoặc màn trước đã qua, hoặc chính nó đã qua), `ContinueIndex` (màn mở đầu tiên chưa qua, qua hết thì màn mở cuối), `HasProgress`. Màn đã mở **không lưu**, tính từ save + thứ tự catalog |
| `Level/` | `LevelDataSO` | Dữ liệu một màn: `levelId`, `displayName`, `sceneName` (tên scene để menu load), `maxEchoes` (0–4; `UsesEchoes` = `maxEchoes > 0`, 0 chỉ cho màn hướng dẫn 1-1), `par`, `maxRunDuration` (bỏ qua khi 0 echo), `music` (`AudioCueSO`; các màn cùng khu dùng chung một cue), `introDialogue` (`DialogueSO`, tuỳ chọn). Tạo qua Create → EchoGame → Level → Level Data |
| `Level/` | `LevelAudio` | Object con `LevelAudio` của LevelRig. Start: `PlayMusic(LevelData.Music)`. Nghe `EVT_RunEnded` (tua ngược), `EVT_RunStarted` (chuông khi có echo), `EVT_PlayerDied`, `EVT_LevelCompleted`, và `EchoManager.OnEchoVanished` / `OnEchoRemoved` (tan biến, tại vị trí echo). Chỉ phát âm thanh |
| `Level/` | `PlaytestLog`, `PlaytestCsv` | Chơi thử (2.16), cạnh `LevelManager` trong LevelRig, chỉ chạy ở Editor / Development build (`Debug.isDebugBuild`). Ghi sự kiện (bắt đầu / kết thúc lượt kèm lý do, chết, F, Q, R, mở thoại, nhặt fragment, hoàn thành) vào mảng tạo sẵn 512 dòng, không cấp phát trong `FixedUpdate`; ghi file khi hoàn thành màn và `OnDisable`. CSV `time,level,event,reason,run,level_s,run_s,x,y,echoes,detail` (InvariantCulture, `PlaytestCsvTests`) ở `persistentDataPath/Playtest` |
| `Level/` | `IResettable`, `ResetRegistry` | Lưu và khôi phục trạng thái màn. `ResetRegistry` là class C# thường, quét scene **một lần** lúc load (kể cả object đang tắt) nên đối tượng chỉ cần implement `IResettable`, không cần đăng ký tay |
| `Level/` | `CameraRig` | Nối sự kiện màn với camera Cinemachine: `EVT_RunStarted` → `PreviousStateIsValid = false` (camera cắt thẳng về Wren, không trôi qua màn); `EVT_PlayerDied` → `CinemachineImpulseSource.GenerateImpulse()` (rung nhẹ). Chỉ hiển thị, không ảnh hưởng vật lý hay echo |
| `Level/` | `RunEndFx` | Trên object `RunEnd Volume` (LevelRig, cần component `Volume`). Nghe `EVT_RunEnded`, đẩy `Volume.weight` theo `AnimationCurve` 1 → 0 trong 0.35 s (unscaled time) rồi tự tắt. Profile `vol_RunEnd` chỉ có Chromatic Aberration. Chỉ hiển thị, không ảnh hưởng vật lý hay echo |
| `Puzzle/` | `SignalSource`, `SignalReceiver`, `ActivationLogicSO` (+ `AndActivationLogicSO`, `OrActivationLogicSO`, `ToggleActivationLogicSO`) | Hệ thống tín hiệu (mục 8). Nguồn và bộ nhận đều implement `IResettable`. `SignalReceiver.OnActiveChanged(bool)` bắn khi bộ nhận đổi trạng thái trong lượt (không bắn khi reset) |
| `Puzzle/` | `PressurePlate`, `Lever`, `TimedButton` (+ `ButtonTimer`), `Door`, `ExitGate`, `MovingPlatform` (+ `PlatformPath`, `PlatformMode`), `LaserBarrier` | Thành phần giải đố (mục 8). Prefab trong `Prefabs/Puzzle` |
| `Puzzle/` | `SignalAudio` | Trên cùng object với một `SignalSource` hoặc `SignalReceiver`: phát *On Cue* / *Off Cue* khi tín hiệu đổi trong lượt (`OnSignalChanged` / `OnActiveChanged`). Reset không bắn event nên không có tiếng. Gắn sẵn trong prefab PressurePlate, Lever, TimedButton, Door, MovingPlatform, LaserBarrier (hai cái sau dùng tạm tiếng của cửa) |
| `Hazards/` | `Hazard` | Gai, vực: vùng trigger layer `Hazard`. Không có logic, chỉ kiểm tra thiết lập (trigger + layer) và vẽ ô đỏ trong Scene. Prefab `Prefabs/Hazards/Spike`, `Pit`. Xem mục 6 |
| `Environment/` | `PixelSpriteFit` | `[ExecuteAlways]` trên con `Visual` của vật giải đố (2.16): bù scale không đều của object cha (scale ngược `lossyScale`) để sprite pixel không bị kéo giãn; SpriteRenderer Tiled thì đặt `size` = kích thước gốc × scale cha. Chỉ ghi khi giá trị khác, không chạy logic gameplay. `OnValidate` hẹn việc này qua `EditorApplication.delayCall` (2.17), vì Unity cấm đổi `SpriteRenderer.size` ngay trong `OnValidate` |
| `Environment/` | `AmbientTrafficSO`, `TrafficSchedule`, `AmbientTraffic` | Xe bay nền (2.17). **SO** (`Data/Settings/AmbientTraffic_Undercity`): danh sách xe (sprite quay mặt sang trái + tỉ lệ), các làn độ sâu (Scale, Tint, Follow, Order in Layer, tốc độ px/s), khoảng cách 6–15 s, xe đầu 1–4 s, độ cao 35–90 % màn hình, nhún 1 px, pool 3. **TrafficSchedule**: class C# thường, đếm giờ và bốc thăm xe / làn / hướng / tốc độ / độ cao (xe liên tiếp cách nhau ≥ 15 % chiều cao), `System.Random` riêng, `deltaTime` 0 thì không sinh xe. **AmbientTraffic** (con `Traffic` của prefab `Background_Undercity`): pool SpriteRenderer tạo trong `Awake`, chỉ bật / tắt; vị trí = `LaneX + camera.x × Follow` (đặt trong `beginCameraRendering`, làm tròn pixel); xe bay sang phải thì `flipX`. Scaled time, không `IResettable`, không collider |
| `Environment/` | `NeonFlickerSO`, `FlickerPattern`, `NeonFlicker`, `SpriteFrameAnimator` | Biển neon (2.17). **SO** `NeonFlicker_Undercity`: sáng đều 2–9 s, rồi 1–4 lần chớp 0.04–0.12 s, độ sáng lúc tắt 0.3, 6 hình/s. **FlickerPattern**: bộ đếm giờ C# thường (đợt chớp luôn kết thúc ở trạng thái sáng). **NeonFlicker** (gốc prefab `NeonSign_*`): lúc tắt nhân màu sprite × 0.3 và tắt đèn `Glow` (giữ dạng `Behaviour` nên Gameplay không cần tham chiếu URP). **SpriteFrameAnimator**: chạy vòng mảng sprite theo `Time.deltaTime`, bắt đầu ở frame ngẫu nhiên; nhẹ hơn Animator + clip cho từng biển |
| `Environment/` | `TrafficLightSO`, `TrafficLightCycle` | Đèn giao thông (2.17). **SO** `TrafficLight_Undercity`: các pha (tên, màu, giây), mặc định Xanh 5 → Vàng 1.2 → Đỏ 5; `PhaseAt(t)`. **TrafficLightCycle** (gốc prefab `TrafficLight`): tô màu con `Panel` (bảng trắng `spr_traffic_panel`) và bật đúng một đèn `Glow_<pha>`; mỗi đèn bắt đầu ở một điểm khác trong chu kỳ |
| `Environment/` | `ParallaxLayer` | Lớp nền đi theo camera một phần (`Follow` X/Y: 0 = đứng yên theo thế giới, 1 = dính camera). SpriteRenderer Draw Mode = Tiled, rộng hơn màn hình; lặp ngang bằng cách nhảy lùi một bề rộng sprite. Cập nhật trong `RenderPipelineManager.beginCameraRendering` (sau mọi `LateUpdate`, kể cả Cinemachine) và làm tròn theo pixel. Chỉ hiển thị, không ảnh hưởng vật lý hay echo |
| `Enemies/` | `EnemyBrain`, các state, `TargetSelector` (M3) | AI kẻ địch: chạy theo tick trong `FixedUpdate`, implement `IResettable` (đầu mỗi lượt về đúng trạng thái đầu), `TargetSelector` chọn Wren hoặc echo gần nhất (thứ tự cố định khi bằng khoảng cách, để phát lại giống hệt). Loại: tháp canh, drone, cop, egg turret, Patrol Cruiser (01_GDD mục 7). Đạn dùng pool tạo sẵn, layer `Hazard` |
| `Narrative/` | `DialogueSO`, `DialogueLine`, `SpeakerSO`, `DialogueEventChannelSO` | Dữ liệu hội thoại. `DialogueSO`: `id` + mảng `DialogueLine` (người nói + câu, tối đa ~180 ký tự / 3 dòng, cảnh báo trong `OnValidate`). `SpeakerSO`: tên, màu tên, frame chân dung (tuỳ chọn), số chữ / giây, cue tiếng blip, blip mỗi N chữ. Kênh `EVT_DialogueRequested` mang `DialogueSO` (nằm ở Gameplay vì Core không biết `DialogueSO`) |
| `Narrative/` | `TerminalTrigger` | Terminal ARC (`IInteractable`, layer `Interactable`, prefab `Prefabs/Narrative/Terminal`). `Interact` chỉ nhận interactor thuộc `Reader Layers` (Player) nên echo lặp E không mở hộp thoại; phát `EVT_DialogueRequested`. Phần hiển thị dùng unscaled time: màn hình mặt ARC nhấp nháy khi chưa đọc, đổi frame khi đang nói (đến khi `EVT_DialogueToggled` = false), phím E hiện khi Wren trong vùng (`OnTriggerEnter2D/Exit2D`, không thuộc logic tick). Không reset theo lượt |
| `Narrative/` | `LevelIntroDialogue` | Object con `LevelDialogue` của LevelRig: lần đầu `EVT_RunStarted` thì phát `LevelData.IntroDialogue` (nếu có). Không lặp lại khi R. Đoạn cuối màn (`LevelData.OutroDialogue`) do `ResultsPresenter` phát |
| `Narrative/` | `MemoryFragmentSO`, `MemoryFragmentCatalogSO`, `FragmentEventChannelSO` | Một trang nhật ký Iris: `id` (lưu trong save, vd. `frag_02`), `number`, `title`, `levelId` (màn tìm thấy, vd. `1-02`), `body` (cảnh báo > 480 ký tự). `FragmentCatalog` (`Data/Fragments`) liệt kê mọi trang theo thứ tự nhật ký. Kênh `EVT_FragmentCollected` mang `MemoryFragmentSO` (ở Gameplay vì Core không biết SO này) |
| `Narrative/` | `MemoryFragment` | Vật phẩm nhặt (prefab `Prefabs/Narrative/MemoryFragment`, layer `Pickup` chỉ va chạm `Player`). `OnTriggerEnter2D` lọc thêm `Collected By` (Player) nên echo không nhặt. Nhặt: `ISaveService.Data.AddFragment(id)` + `Save()` ngay, phát `EVT_FragmentCollected`, cue `Cue_FragmentCollect` tại chỗ, tắt sprite / Light 2D / hạt `Motes`, chạy hạt `Burst`. `Start`: đã có trong save thì hiện mờ (alpha 0.3), tắt trigger. Nhấp nhô theo pixel nguyên và đổi frame lấp lánh bằng scaled time (đứng yên khi tạm dừng). Không thuộc logic tick, không `IResettable`, không có collider rắn nên không thể làm lệch echo |

### UI (`EchoGame.UI`)
HUD, menu, hộp thoại, màn hình kết quả, nhật ký. Dùng **MVP** cho các màn phức tạp (Presenter lắng nghe Event Channel, View chỉ hiển thị).

| Thư mục | Thành phần | Vai trò |
|---|---|---|
| `Hud/` | `HudPresenter`, `HudView`, `HudMath` | HUD trong màn (MVP), prefab `Prefabs/UI/Hud` lồng trong LevelRig. **Presenter** nghe `EVT_RunStarted`, `EVT_RunEnded`, `EVT_EchoCountChanged`, `EVT_LevelCompleted`, đọc `LevelManager` (`LevelData`, `RunTimeLeft`, trong `LateUpdate`) rồi gọi View; không sửa gameplay nên không gây lệch echo. **View**: góc trên trái `MaxEchoes` ô kim cương (sáng = có echo, tối = trống; khi đầy, ô 0 = echo cũ nhất nhấp nháy vì lượt này sẽ thay nó); giữa phía trên thanh thời gian 122 px (độ dài theo pixel nguyên, đỏ + nhấp nháy khi ≤ 10 s, đứng yên khi hoàn thành màn); tên màn (`DisplayName`) hiện ở lượt đầu tiên sau fade, giữ 2 s, mờ 1 s, không hiện lại khi reset. Màn 0 echo (`UsesEchoes` = false): không ô nào, ẩn thanh thời gian (`SetTimeBarVisible(false)`), không nhấp nháy ô. Dòng nhắc phím `KeyHint` góc dưới phải (`F END RUN   Q UNDO ECHO   R RESTART`, Silkscreen cỡ 8) ẩn khi 0 echo (`SetKeyHintVisible`, 2.16). Chỉ đổi Graphic khi hình thay đổi; nhấp nháy / mờ dùng unscaled time. `HudMath`: hàm thuần cho EditMode test |
| `Dialogue/` | `DialoguePresenter`, `DialogueView`, `DialogueMath` | Hộp thoại (MVP), prefab `Prefabs/UI/DialogueBox` (Canvas Overlay Sort Order 20) lồng trong LevelRig. **Presenter** nghe `EVT_DialogueRequested` (đang mở thì bỏ qua yêu cầu mới), phát `EVT_DialogueToggled` true khi mở và false **một frame sau** khi đóng (phím vừa đóng hộp đã xử lý xong, không lọt sang gameplay), bật/tắt map `Dialogue`, chạy chữ bằng unscaled time: dừng sau dấu câu cuối từ (`DialogueMath.DelayAfter`), blip mỗi N chữ cái qua `IAudioService`, chân dung đổi frame khi đang chạy. Bấm khi đang chạy = hiện hết dòng; bấm khi xong = dòng sau / đóng. **View**: tên + chân dung + thân chữ (TMP `maxVisibleCharacters`, xếp chữ một lần mỗi dòng, không tạo chuỗi khi chạy) + dấu ▼ nhấp nháy; cảnh báo nếu câu xuống quá 3 dòng |
| `Journal/` | `JournalPresenter`, `JournalView`, `JournalMath` | Nhật ký Iris (MVP), prefab `Prefabs/UI/Journal` (Canvas Overlay Sort Order 30) lồng trong LevelRig. **Presenter**: J mở (`Open()` public cho menu 2.13), phát `EVT_JournalToggled` true khi mở và false **một frame sau** khi đóng (như hộp thoại), bật/tắt map `Journal`; dựng chữ 13 dòng một lần mỗi lần mở (không mỗi frame), mở sẵn ở trang vừa nhặt; đọc trang đã nhặt từ `ISaveService` (không có Boot thì nhớ theo `EVT_FragmentCollected` trong lần chơi). Nghe `EVT_FragmentCollected` → thông báo góc trên phải giữ 3 s, mờ 0.5 s (unscaled). **View**: nền tối mờ cả màn, khung 296 × 176, cột trái danh sách + dấu `>`, cột phải tiêu đề / `LEVEL 1-2` / nội dung (cảnh báo nếu tràn), số trang `1/5`; thông báo 120 × 26 góc trên phải (tránh thanh thời gian HUD). `JournalMath`: chọn vòng, `1-02` → `1-2`, độ mờ thông báo (EditMode test) |
| `Menu/` | `MenuRow`, `MenuScreen`, `MenuMath`, `MenuBackdrop` | Khung menu dùng chung. `MenuRow` (trên mỗi `Button` / `Slider`): dấu `>` + màu khi được chọn, rê chuột = chọn, tiếng tick khi chọn (`Cue_UiMove`) và xác nhận khi bấm (`Cue_UiConfirm`, trừ dòng bị mờ); đặt tên `MenuRow` vì `MenuItem` trùng attribute của UnityEditor. `MenuScreen` (CanvasGroup): `Show(row)` (chọn row, hoặc dòng chọn lần trước, hoặc dòng đầu, không kêu), `Hide()` (bỏ chọn nếu dòng chọn thuộc trang, để W/S lúc chơi không đụng menu ẩn), `Lock()`, `KeepSelection()` (gọi mỗi frame: chọn lại khi click ra chỗ trống). `MenuMath`: nấc âm lượng 0–10, `70%`, chữ kỷ lục (EditMode test). `MenuBackdrop`: trượt các lớp nền ngang theo pixel nguyên, lặp theo bề rộng ô (unscaled) |
| `Menu/` | `SettingsMenu` | Trang cài đặt (dùng ở cả menu chính và tạm dừng): 2 `Slider` 0–10 (Music, Sound), nút Fullscreen (`ON` / `OFF`), Back. Đổi là áp ngay (`GameSettings`), mỗi nấc kêu tick ở âm lượng mới; ghi file khi đóng (hoặc `OnDisable`). Không có Boot thì giữ trong lần chơi. Event `Closed` |
| `Menu/` | `PauseMenuPresenter` | Prefab `Prefabs/UI/PauseMenu` (Canvas Overlay Sort Order 25) lồng trong LevelRig. Esc (`OnPausePressed`, chỉ khi input gameplay bật) mở: phát `EVT_PauseToggled` true, bật map `Menu`, nền tối, trang `PAUSED` (Resume, Journal, Settings, Main Menu). `Back` lùi một trang, ở trang đầu thì đóng; đóng phát false **một frame sau** (như nhật ký). Journal: tắt map `Menu`, ẩn menu, `JournalPresenter.Open()`; nghe `EVT_JournalToggled` false thì hiện lại. Main Menu: `ISceneService.LoadScene("MainMenu")`, vẫn dừng sau màn đen (`LevelManager.OnDisable` trả timeScale) |
| `Menu/` | `MenuTraffic` | Xe bay ở màn hình chính (2.17): cùng `AmbientTrafficSO` và `TrafficSchedule` với màn chơi, nhưng là pool UI `Image` trong `MainMenu/Frame/Backdrop/Traffic` (ngay sau lớp `Far`), đơn vị pixel game, unscaled time như `MenuBackdrop`. Không dùng Follow và Order in Layer của làn |
| `Menu/` | `ControlsMenu` | Trang `CONTROLS` (2.16) dùng ở menu chính và tạm dừng: bảng 8 dòng phím + tác dụng, nút BACK; `Open()`, `Close()`, `IsOpen`, event `Closed`. Esc / Backspace đóng (presenter xử lý). Presenter giữ `_controlsButton` và `_controls` (tuỳ chọn, null thì ẩn dòng) |
| `Results/` | `ResultsPresenter`, `ResultsView`, `ResultsInfo`, `ResultsMath` | Màn hình kết quả (MVP), prefab `Prefabs/UI/Results` (Canvas Overlay Sort Order 24) lồng trong LevelRig. **Presenter** nghe `EVT_LevelCompleted` → chờ 1.2 s (unscaled) → nếu màn có `OutroDialogue` thì phát `EVT_DialogueRequested` và chờ `EVT_DialogueToggled` false → gọi View. **Không tạm dừng**: echo vẫn phát lại sau lớp tối (Completed đã tắt input gameplay). Đọc `LevelManager.CompletedEchoes / BestEchoes / IsNewBest`, `LevelCatalogSO` (tên khu, màn kế: `ResultsMath.NextLevelIndex`), `FragmentCatalog` theo `levelId` + `ISaveService.HasFragment`. Next Level / Main Menu: `ISceneService.LoadScene` rồi khoá bảng; Replay: ẩn bảng, **một frame sau** gọi `LevelManager.RequestRestart()` (phím vừa bấm không tới Wren). **View**: chỉ hiển thị; ẩn Next Level ở màn cuối và dồn dòng, nối lại điều hướng lên / xuống bằng code. `ResultsMath`: so với par, định dạng chữ, màn kế (EditMode test) |
| `Menu/` | `MainMenuPresenter`, `LevelSelectMenu` | Scene `MainMenu`. **MainMenuPresenter**: tắt input gameplay, bật map `Menu`, `PlayMusic` nhạc Khu 1; nút đầu `NEW GAME` / `CONTINUE` (`LevelProgress.HasProgress`) vào `ContinueIndex`; Levels, Journal (Journal prefab trong scene), Settings, Quit (Editor: thoát Play). Load màn bằng `ISceneService.LoadScene(LevelDataSO.SceneName)` rồi khoá menu. **LevelSelectMenu**: 14 dòng (dòng thừa ẩn), điền chữ một lần mỗi lần mở; dòng mở `1-2 FIRST ECHO` + `CLEAR`, dòng khoá `1-3 ? ? ?` + `LOCKED` (mờ, chọn thì `Cue_UiLocked`); điều hướng lên / xuống đặt bằng code để bỏ dòng ẩn; bên phải: khu, tên, `BEST 1 ECHO  PAR 1`, Memory Fragment của màn (tra `FragmentCatalog` theo `levelId`), gợi ý. Event `LevelChosen`, `Closed` |
| `Common/` | `PixelCanvasScaler` | Trên Canvas Overlay (cần `CanvasScaler` Constant Pixel Size): đặt `scaleFactor` = hệ số nguyên giống Pixel Perfect Camera (`min(W / 384, H / 216)`, ≥ 1), nên 1 đơn vị Canvas = 1 pixel game. UI đặt trong object con `Frame` 384 × 216 ở giữa để nằm trong windowbox. Dùng lại cho menu (2.13) |
| `Diagnostics/` | `DebugOverlay` | Khung chữ IMGUI góc dưới trái (để không che HUD) (chỉ bản Editor / Development build): trạng thái lượt, tick, số command, state của Wren, tick của echo. F3 bật/tắt. Chỉ đọc dữ liệu gameplay nên không gây lệch echo |

### Editor (`EchoGame.Editor`)
| Thư mục | Thành phần | Vai trò |
|---|---|---|
| `Tiles/` | `TileSwapWindow` | Menu EchoGame → Tiles → Swap Tile: thay mọi ô của một tile bằng tile khác trên một Tilemap (có Undo). Dùng để chuyển màn từ graybox sang tile thật mà không phải tô lại |
| `Puzzle/` | `SignalLinkGizmos` | `[DrawGizmo]` cho `SignalReceiver` và `SignalSource`: mũi tên nguồn → bộ nhận (vàng = tắt, xanh = bật, cập nhật lúc Play), nhãn `OR 1/3` trên bộ nhận; chọn nguồn/bộ nhận thì đường của nó đậm, đường khác mờ; chữ đỏ khi nối sai (`NO LOGIC`, `NO SOURCES`, `EMPTY SLOT`, `NOT LINKED`). Không vẽ trong Prefab Mode |
| `UI/` | `HudPrefabBuilder` | Menu EchoGame → UI → Build HUD Prefab: dựng `Prefabs/UI/Hud.prefab` (Canvas Overlay Sort Order 10, dưới màn fade 1000 của Boot; `PixelCanvasScaler`; ô echo, thanh thời gian, tên màn có bóng 1 px; màn 0 echo ẩn thanh thời gian bằng `HudView.SetTimeBarVisible`), chỉnh import sprite UI (PPU 100, Point, None), ép atlas font sang Point, nối mọi reference trừ `LevelManager`. Chạy lại = dựng lại từ đầu (mất chỉnh tay và override trong LevelRig) |
| `UI/` | `DialogueBoxPrefabBuilder` | Menu EchoGame → UI → Build Dialogue Box Prefab: dựng `Prefabs/UI/DialogueBox.prefab` (khung 368 × 50 ở đáy, cách 8 px; ô chân dung 25 × 22; tên + 3 dòng chữ Tiny5 cỡ 8, cách dòng 10 px; dấu ▼), nối mọi reference. Chạy lại = dựng lại từ đầu |
| `UI/` | `JournalPrefabBuilder` | Menu EchoGame → UI → Build Journal Prefab: dựng `Prefabs/UI/Journal.prefab` (Book: Dim + Panel 296 × 176, 13 dòng, trang, footer; NoticeFrame: thông báo), font Tiny5, nối mọi reference. Chạy lại = dựng lại từ đầu |
| `Narrative/` | `MemoryFragmentPrefabBuilder` | Menu EchoGame → Narrative → Build Memory Fragment Prefab: dựng `Prefabs/Narrative/MemoryFragment.prefab` (gốc ở tâm; `Visual` sprite 16 × 16 Unlit Order −2, frame lặp 0,0,0,0,0,1,2,3 ở 8 fps; `Glow` Light 2D Point tím `E8A0FF` 0.9, bán kính 0.2 / 2, chỉ Sorting Layer Default (thêm bằng tên kiểu vì Editor không tham chiếu URP); `Motes` hạt 1 px bay lên; `Burst` 16 tia 2 px; trigger tròn bán kính 0.6 layer `Pickup`), nối mọi reference trừ Fragment. Cần layer `Pickup` |
| `Save/` | `SaveMenu` | Menu EchoGame → Save → Open Save Folder / Delete Save File (xoá cả fragment, màn đã qua, kỷ lục, cài đặt; đang Play thì xoá cả save game đang giữ) |
| `UI/` | `MenuBuildKit` | Phần dựng dùng chung cho 2 builder menu: canvas pixel (`PixelCanvasScaler` + `GraphicRaycaster`), khung panel viền xanh `78DCFF`, dòng menu (vùng bấm trong suốt + `>` + chữ Tiny5 cỡ 8, `Button` không transition + `MenuRow`), thanh trượt 62 × 8 (trong 60 px = 10 nấc × 6 px), trang cài đặt 200 × 100, nối điều hướng lên / xuống |
| `UI/` | `PauseMenuPrefabBuilder` | Menu EchoGame → UI → Build Pause Menu Prefab: dựng `Prefabs/UI/PauseMenu.prefab` (Backdrop tối, `Main` 112 × 96 có dòng CONTROLS từ 2.16, `Settings`, `Controls`), nối mọi reference trừ Journal (gán trong LevelRig). Chạy lại = dựng lại từ đầu |
| `UI/` | `ResultsPrefabBuilder` | Menu EchoGame → UI → Build Results Prefab: dựng `Prefabs/UI/Results.prefab` (Backdrop tối, panel 184 × 120: header `LEVEL CLEAR`, tên màn / khu, 3 dòng số liệu, 3 nút), nối mọi asset; rồi tự lồng vào LevelRig (nếu chưa có) và gán LevelManager. Chạy lại = dựng lại prefab, bản lồng trong LevelRig tự cập nhật |
| `UI/` | `MainMenuSceneBuilder` | Menu EchoGame → UI → Build Main Menu Scene: dựng `Scenes/MainMenu.unity` (Main Camera + AudioListener; canvas Sort Order 10 với khung 384 × 216 có `RectMask2D`; nền trời + 3 lớp Warped City dạng Tiled 1:1 (`pixelsPerUnitMultiplier` 6.25) trượt 2 / 5 / 10 px/s; ECHOES Silkscreen 32, OF VESPER 16, tagline; trang tiêu đề, `LevelSelect` 296 × 184, `Settings`; prefab Journal), nối mọi reference, đưa scene vào Scene List ngay sau Boot. Chạy lại = dựng lại từ đầu |
| `Narrative/` | `TerminalPrefabBuilder` | Menu EchoGame → Narrative → Build Terminal Prefab: dựng `Prefabs/Narrative/Terminal.prefab` (gốc ở chân; `control-box-1` Order −5, màn hình `monitor-face` Unlit Order −4 cách 2 px phía trên, phím E `spr_prompt_e` Order 20; mép sprite đặt đúng pixel nguyên; trigger 2 × 2 ô layer `Interactable`), nối mọi reference trừ Dialogue |
| `Level/` | `LevelGrayboxBuilder`, `LevelBlueprint`, `UndercityBlueprints` | Menu EchoGame → Level → Build Graybox Levels: dựng scene màn từ sơ đồ chữ (`LevelBlueprint.Rows`, mỗi ký tự một ô: `#` nền, `S` Wren, `X` cổng, `K` terminal, `M` Memory Fragment, `P` bệ, `T` nút hẹn giờ, `L` cần gạt, `^` gai, `A`–`H` cửa, cột cùng chữ = một cửa) + bảng nối cửa (`DoorLink`: cửa ← nguồn, logic). Copy `Level_1-2` làm khuôn (LevelRig, Grid, nền, CameraBounds, ánh sáng), xoá tile và vật của 1-2, vẽ `tile_undercity_ground` (tính lại collider trước khi lưu), đặt prefab vào gốc `Puzzle` / `Narrative` / `Hazards`, gán thoại terminal, fragment, LevelData, vị trí Wren / cổng / camera / nền, CameraBounds = khung sơ đồ (góc dưới trái ở (0, 0)), rồi xếp Scene List theo `LevelCatalog`. Chạy lại = dựng lại từ đầu (mất trang trí); 1-2 không có sơ đồ nên không bị đụng |
| `UI/` | `ControlsScreenBuilder` | Menu EchoGame → UI → Add Controls Screen (2.16): **vá** prefab `PauseMenu` và scene `MainMenu` có sẵn (thêm dòng CONTROLS + trang Controls 248 × 148, nối reference) thay vì dựng lại, để giữ override trong LevelRig (vd. `_journal`). Chạy lại không thêm trùng |
| `UI/` | `HudPrefabBuilder` (Add Key Hint) | Menu EchoGame → UI → Add Key Hint To HUD (2.16): thêm `KeyHint` vào prefab Hud có sẵn |
| `Puzzle/` | `PuzzleSpriteInstaller` | Menu EchoGame → Art → Apply Puzzle Sprites (2.16): thêm con `Visual` (sprite pixel + `PixelSpriteFit`) cho Door, PressurePlate, TimedButton, Lever (Base + Stick → `_handleRenderer`), ExitGate, Spike, tắt renderer graybox cũ. Sửa prefab bằng `LoadPrefabContents` / `SaveAsPrefabAsset` nên giữ fileID |
| `Puzzle/` | `PuzzleMechanismBuilder` | Menu EchoGame → Puzzle → Build Moving Platform Prefab và Build Laser Barrier Prefabs (3.1): dựng `MovingPlatform`, `LaserBarrier`, `LaserBarrier_Horizontal` từ code (sprite, collider, layer, Logic_Or, `SignalAudio` chép cue từ Door, `Glow` = bản sao đỏ của `NeonLight`). Chạy lại thì dựng lại prefab, giữ GUID và override trong scene |
| `Level/` | `UndercityDecorator` | Menu EchoGame → Level → Add Undercity Lights And Wall Text (2.16): đặt `NeonLight` vào object `Lights` của 1-1, 1-3, 1-4, 1-5 và 3 chữ `WallText_1947` (TextMeshPro 3D, Order −15) ở 1-4; `Lights` đã có con thì bỏ qua. Không chạy Build Graybox Levels sau đó (xoá `Lights`) |
| `Level/` | `AmbientTrafficInstaller` | Menu EchoGame → Level → Install Flying Traffic (2.17): tạo `AmbientTraffic_Undercity` nếu chưa có (không ghi đè), thêm con `Traffic` (AmbientTraffic, vật liệu copy từ lớp nền) vào `Background_Undercity`, thêm `Traffic` (MenuTraffic) vào nền MainMenu; chạy lại thì bỏ qua cái đã có và điền ô Config nếu trống. Mở scene làm Unity dỡ asset vừa tạo, nên nạp lại asset sau `OpenScene`. `MainMenuSceneBuilder` cũng gọi nó, dựng lại menu vẫn có xe |
| `Level/` | `NeonPropsBuilder` | Menu EchoGame → Level → Build Neon Sign And Traffic Light Prefabs (2.17): tạo `NeonFlicker_Undercity`, `TrafficLight_Undercity` nếu chưa có; dựng 11 `Prefabs/Environment/Signs/NeonSign_*` (gốc NeonFlicker; con `Visual` = SpriteRenderer Unlit + SpriteFrameAnimator, lệch nửa pixel nếu cạnh lẻ; con `Glow` = bản copy đã unpack của `NeonLight`, đổi màu và bán kính qua `SerializedObject`) và `TrafficLight` (cột `spr_traffic_light` gốc ở chân, `Panel` Unlit, 3 đèn `Glow_*`). Order −9. Chạy lại = dựng lại prefab tại chỗ, bản trong scene cập nhật theo |
| `Level/` | `DecorTileMover` | Menu EchoGame → Level → Move Facade Tiles From Ground To Decor (2.16): trong mọi scene màn, ô trên Ground không phải `tile_undercity_ground` được chuyển sang Decor (hết rắn), dựng lại collider, lưu scene |
| `Boot/` | `PlayFromBoot` | `[InitializeOnLoad]`: đặt `EditorSceneManager.playModeStartScene` = Boot, nên Play ở scene nào cũng qua Boot. Lúc bấm Play: hỏi lưu scene chưa lưu (Cancel = không vào Play), ghi đường dẫn scene đang mở vào `SessionState` cho `Bootstrapper`. Bật/tắt ở EchoGame → Play From Boot (lưu trong EditorPrefs, mặc định bật) |

## 4. Bảng design pattern

| Pattern | Dùng ở đâu | Vì sao |
|---|---|---|
| **Command** | Input của Wren và tiếng vọng | Ghi, lưu, phát lại hành động; tách "ý định" khỏi "thực thi" |
| **Memento** | `IResettable` khi đặt lại màn; `MotorSnapshot` cho trạng thái đầu lượt của echo | Mỗi đối tượng tự lưu và khôi phục trạng thái, LevelManager không cần biết chi tiết |
| **Observer** (Event Channel SO) | Giao tiếp giữa các hệ thống | Giảm phụ thuộc trực tiếp; kéo thả trong Inspector |
| **State** | `PlayerController`, `LevelManager`, `EnemyBrain` | Hành vi rõ ràng theo trạng thái, tránh if-else lồng nhau |
| **Strategy** | `ActivationLogicSO` (AND / OR / TOGGLE), mỗi luật một lớp con và một asset dùng chung | Đổi logic kích hoạt bằng cách kéo asset khác, không sửa code bộ nhận |
| **Object Pool** | Tiếng vọng, đạn, hiệu ứng | Tránh Instantiate / Destroy liên tục |
| **Factory** | `EchoFactory` | Gom logic tạo và cấu hình tiếng vọng vào một chỗ |
| **Animation theo motor** | `CharacterAnimator` gọi `Animator.Play(state)` khi trạng thái hiển thị đổi; Animator Controller chỉ chứa clip, không có transition | Echo không có `PlayerController` nhưng có motor, nên một script dùng cho cả hai; pixel art đổi frame tức thì, không trộn |
| **Service Locator** | Audio, Save, Scene | Truy cập dịch vụ toàn cục mà không dùng Singleton |
| **Object Pool** | `AmbientTraffic` / `MenuTraffic` (3 xe tạo sẵn, 2.17) | Xe bay xuất hiện liên tục suốt màn: tạo một lần khi load, sau đó chỉ bật / tắt, GC 0 B |
| **Object Pool** | `AudioService` (24 `AudioSource`), `EchoFactory` | Phát âm thanh và tạo echo không cấp phát bộ nhớ khi chơi, giới hạn số tiếng cùng lúc |
| **MVP** | UI (HUD, hộp thoại, nhật ký; menu: presenter + `MenuScreen` / `MenuRow` là view) | Tách hiển thị khỏi logic |


## 5. Interface cốt lõi (phác thảo)

```csharp
// EchoGame.Gameplay.Commands
public interface ICommand
{
    void Execute(IControllable target);
}

public readonly struct TimedCommand
{
    public readonly int Tick;
    public readonly ICommand Command;
    public TimedCommand(int tick, ICommand command) { Tick = tick; Command = command; }
}

// EchoGame.Gameplay.Actors
public interface IControllable
{
    void SetMoveInput(float x);
    void PressJump();
    void ReleaseJump();
    void Interact();
}

// EchoGame.Gameplay.Level
public interface IResettable
{
    void CaptureState();   // gọi một lần khi màn load
    void RestoreState();   // gọi mỗi khi bắt đầu lượt mới
}

// EchoGame.Core.Events
public abstract class EventChannelSO<T> : ScriptableObject
{
    public event System.Action<T> OnRaised;
    public void Raise(T value) => OnRaised?.Invoke(value);
}
```

## 6. Ghi và phát lại

- Mọi thứ chạy theo **tick** trong `FixedUpdate` (mặc định 50 tick/giây).
- `PlayerController` mỗi tick đọc input, chỉ tạo command khi input **thay đổi** (trục di chuyển đổi giá trị, nhấn / nhả nhảy, tương tác). Cách này giảm dung lượng bản ghi. Event từ `InputReaderSO` chỉ bật cờ chờ; command chỉ được phát trong `FixedUpdate`, nên mỗi command thuộc đúng một tick. Mọi command đi qua `Issue()`, thực thi trên motor rồi phát `OnCommandIssued`.
- `CommandRecorder` lưu `TimedCommand` vào `Recording` (bọc `List` cấp phát sẵn `maxRunDuration / fixedDeltaTime` phần tử khi gọi `BeginRecording`) để không cấp phát trong lúc chơi. `EndRecording()` trả về `Recording` đã khoá (chỉ đọc), có `Count`, indexer, `LastTick`, `TickCount`.
- **Quy ước tick:** `CommandRecorder` có `[DefaultExecutionOrder(1000)]` (chạy sau motor) và tăng tick ở **cuối** mỗi bước vật lý. Command mang Tick N được motor dùng ở bước N. Command sinh trong callback va chạm nhận tick kế tiếp, đúng bước motor xử lý nó. Chết vì nguy hiểm thì không qua callback (xem dưới) nên command Stop mang đúng tick đang chạy. `LastTick` không nhỏ hơn tick của command cuối.
- `EchoController` có `[DefaultExecutionOrder(50)]` (chạy **trước** motor), mỗi `FixedUpdate` gọi `RecordingPlayback.Step()`: thực thi mọi command có `Tick` bằng tick hiện tại theo đúng thứ tự ghi, rồi mới tăng tick — cùng quy ước với recorder để không lệch 1 tick.
- **Trạng thái đầu lượt:** lúc bắt đầu lượt lưu `MotorSnapshot` của Wren; `EchoController.Play()` khôi phục snapshot đó vào motor của echo rồi phát từ tick 0 ở bước vật lý kế tiếp. Nhờ vậy echo đúng cả khi lượt bắt đầu lúc Wren đang di chuyển hoặc đang giữ phím (khi đó bản ghi không có MoveCommand đầu tiên).
- **Hết input:** sau `LastTick`, echo tự phát `MoveCommand.Stop` + `JumpReleaseCommand` và đứng yên tại chỗ (GDD 4.4), báo `OnPlaybackFinished`.
- **Nguy hiểm (task 1.12):** `HazardSensor` có `[DefaultExecutionOrder(-60)]` (sau `LevelManager`, trước `PressurePlate` và motor), mỗi tick gọi `Collider2D.Overlap` trên thân nhân vật với layer `Hazard` (không dùng `OnTriggerEnter2D`, vì reset dịch chuyển tức thời và để cùng vị trí luôn cho cùng kết quả). Wren: `Kill()`, command Stop mang tick N và motor dừng ngay tick N. Echo: `Vanish()` trước khi phát tick N, nên echo của lượt chết tan biến đúng tick và vị trí Wren chết (Sandbox: cùng tick, lệch 0.000 px); echo tan biến không còn đè bệ áp lực ngay tick đó.
- Thân echo (layer `Echo`) không va chạm với `Echo` và `Player`. Echo rắn từ phía trên nhờ `EchoPlatform` (task 1.13, xem mục 4 `Echo/`): bệ Kinematic không bị đẩy nên Wren đứng lên không làm echo lệch; echo chỉ đứng lên bệ của echo cũ hơn, giống hệt những gì Wren gặp ở lượt đó. `EchoPlatformRules` chạy ở −95 (sau reset, trước motor tìm mặt đất) và dùng vị trí đầu tick, nên cùng vị trí luôn cho cùng quyết định.
- `CharacterMotor` có `[DefaultExecutionOrder(100)]`: chạy `FixedUpdate` sau controller, nên command phát ra ở tick nào được áp dụng ngay tick đó. Command chỉ lưu ý định (hướng, giữ/nhả nhảy); motor xử lý di chuyển trong `FixedUpdate`. Coyote time và jump buffer đếm theo tick (jump buffer tối thiểu 1 tick).
- Command là đối tượng bất biến. `MoveCommand` chỉ có 3 instance cache (`Left` / `Stop` / `Right`), tạo qua `MoveCommand.FromAxis(x)` (làm tròn theo DeadZone 0.5); `JumpPressCommand`, `JumpReleaseCommand`, `InteractCommand` dùng `Instance` chung. Nhờ vậy không cấp phát khi ghi.

### Rủi ro lệch đồng bộ (desync)
Vật lý 2D của Unity không đảm bảo tất định tuyệt đối khi có nhiều va chạm. Biện pháp:
1. Mọi lượt bắt đầu từ cùng trạng thái (nhờ `IResettable`) và cùng thứ tự khởi tạo.
2. `Rigidbody2D` dùng interpolate chỉ cho hiển thị; logic dựa trên vị trí vật lý.
3. ~~Dự phòng: snapshot vị trí mỗi 10 tick~~ — **không dùng** (task 1.13). `DesyncTestRunner` (Sandbox) phát lại cùng một echo 20 lần và so với đường đi gốc của Wren ở **từng tick**: lệch 0.000 px (lượt 621 tick có bệ + cửa, lượt chết vì gai, lượt Wren đứng lên echo). Echo chỉ sống trong một lần chơi màn trên cùng máy nên không cần tất định giữa các máy. Kéo echo về đường cũ còn trái GDD 4.4 (echo bị chặn phải đi lệch).
4. Chạy lại `DesyncTestRunner` (component → ⋮ → Start Desync Test) sau mỗi thay đổi về motor, va chạm hay thứ tự chạy.
5. Âm thanh và hiệu ứng không bao giờ ảnh hưởng gameplay: các script này chỉ nghe event, và `AudioService` dùng `System.Random` riêng. Nếu sau này gameplay dùng `UnityEngine.Random`, đừng gọi nó từ code âm thanh hoặc hiệu ứng.

## 7. Vòng đời màn chơi (`LevelManager`)

```
Loading ──► Ready ──► Running ──► EndingRun ──► Resetting ──► Running ...
                         │                                       
                         └──► Completed (Wren chạm cổng thoát) ──Replay──► Resetting
Paused: lớp phủ (không phải state), bật khi hộp thoại, nhật ký hoặc menu tạm dừng mở
```

- **Loading:** trong `Start`, `ResetRegistry` quét scene và gọi `CaptureState()` trên mọi `IResettable`.
- **Ready → Running:** lượt đầu bắt đầu ở bước vật lý đầu tiên, hoặc khi màn đã sáng hẳn nếu vừa chuyển cảnh (`ISceneService.IsTransitioning`; không có Boot thì không chờ). Trong lúc chờ, Ready tắt input gameplay nên Wren không đi trước tick 0. `Running` bắt đầu ghi, chụp `MotorSnapshot` của Wren, gọi `EchoManager.PlayAll()` (mọi echo phát lại từ tick 0), phát `EVT_RunStarted`.
- **EndingRun:** lượt đã xong nhưng vẫn ghi tiếp trong lúc chờ. Chết: chờ `_deathResetDelay` (0.5 s, tối thiểu 1 tick vì command Stop lúc chết mang tick kế tiếp). Bấm F, Q, R hoặc hết `maxRunDuration`: không chờ. Q và R vào được từ Running lẫn EndingRun (ghi đè lý do chết); F chỉ từ Running.
- **Resetting:** dừng ghi, phát C# event `OnRunEnded(reason, recording)`, rồi cập nhật echo theo lý do: F / chết / hết giờ → `AddEcho` (FIFO); Q (`DeleteEchoPressed`) → `RemoveNewest`, bỏ lượt; R (`RestartPressed`) → `Clear`, bỏ lượt, `RunNumber` về 0. Sau đó phát `EVT_RunEnded`, gọi `RestoreState()` trên mọi `IResettable` (Wren về điểm xuất phát), rồi vào Running ngay trong cùng bước. R không tải lại scene.
- **Ranh giới tick:** `LevelManager` có `[DefaultExecutionOrder(-100)]`, chạy **đầu tiên** mỗi bước vật lý và nối nhiều chuyển trạng thái trong một bước. Vì vậy `LastTick` của bản ghi là bước cuối đã mô phỏng xong, và tick 0 của lượt mới là cùng một bước cho Wren và mọi echo. Thử trong Sandbox: echo dừng lệch 0.000 px cả khi bấm F lẫn khi chết.
- **Completed:** `ExitGate` gọi `RequestComplete()` (chỉ có tác dụng khi đang Running, nên Wren đã chết trượt vào cổng không tính). `CompleteLevel()` dừng ghi, phát `OnRunEnded(LevelCompleted, recording)` (lượt thắng không thành echo), chuyển Wren sang Finished, in log và phát `EVT_LevelCompleted`. Echo vẫn phát lại tiếp. Completed **tắt input gameplay** khi vào (R, F, Q, Esc, J không làm gì; đóng hộp thoại cuối màn cũng không bật lại) và bật lại khi rời. Chỉ nút Replay của màn hình kết quả thoát Completed, qua `RequestRestart()` (giống R: xoá hết echo, về Run 1, không tải lại scene); Next Level / Main Menu thì tải scene khác.
- **Paused** (`SetPaused`, nghe `EVT_DialogueToggled`, `EVT_JournalToggled` và `EVT_PauseToggled`; đếm số lớp phủ đang mở, chỉ chạy tiếp khi đã đóng hết): `Time.timeScale = 0` nên `FixedUpdate` không chạy, không có tick nào: bản ghi, thời gian lượt và mọi echo cùng dừng ở một tick rồi chạy tiếp từ tick sau, nên không thể lệch echo. Tick đang chạy lúc mở hộp (vd. tick Wren bấm E) vẫn chạy hết. Input gameplay tắt trong lúc dừng; khi tiếp tục thì bật lại, trừ khi đang Loading / Ready. Rời màn lúc đang dừng (F5) thì `OnDisable` trả `timeScale` về 1. UI, terminal, HUD, âm thanh dùng unscaled time nên vẫn chạy. Menu tạm dừng dùng chung cơ chế này: mở nhật ký từ menu thì đếm 2 lớp, đóng nhật ký vẫn dừng; Esc chỉ mở menu khi input gameplay bật (không mở khi hộp thoại / nhật ký đang mở hoặc lúc màn đang hiện dần).

## 8. Hệ thống tín hiệu

- `SignalSource` (lớp trừu tượng; bệ áp lực, cần gạt, nút hẹn giờ) có `IsActive` và C# event `OnSignalChanged(bool)`, chỉ phát khi giá trị thật sự đổi. Lớp con gọi `SetActive()` và vẽ lại hình qua `ApplyState()`. Mọi nguồn bắt đầu mỗi lượt ở trạng thái **tắt**.
- `SignalReceiver` (lớp trừu tượng; cửa, nền di động, laser) có mảng `SignalSource` và một `ActivationLogicSO`. Mỗi khi một nguồn đổi, bộ nhận đếm số nguồn đang bật và hỏi logic ngay trong cùng tick, rồi gọi `ApplyState()` nếu kết quả đổi. Trạng thái đầu màn lấy từ `EvaluateStart()` lúc `CaptureState`. Hook `protected virtual OnRunStart()` chạy trong `CaptureState` và `RestoreState`, ngay trước `ApplyState`, cho lớp con khôi phục trạng thái riêng (3.1: nền di động về điểm đầu).
- `ActivationLogicSO.Evaluate(activeCount, sourceCount, turnedOn, wasActive)`: AND = mọi nguồn bật (không có nguồn thì tắt); OR = ít nhất một nguồn bật; TOGGLE = đảo trạng thái mỗi khi một nguồn **bật lên**, nguồn tắt không đổi gì, bắt đầu ở tắt. Asset dùng chung (`Logic_And`, `Logic_Or`, `Logic_Toggle` trong `Data/Settings`) nên SO không được lưu dữ liệu riêng của bộ nhận.
- **Reset:** nguồn và bộ nhận tự khôi phục qua `IResettable` mà **không phát event**, nên thứ tự khôi phục không quan trọng.
- **Tất định cho echo:** `PressurePlate` (`[DefaultExecutionOrder(-50)]`) mỗi tick tự kiểm tra vùng trigger bằng `Collider2D.Overlap` (lọc layer `Player` + `Echo`, list cấp phát sẵn), không đếm `OnTriggerEnter/Exit` (reset dịch chuyển tức thời nên không có callback Exit). Nó chạy sau `LevelManager` (-100), trước controller (0), echo (50) và motor (100), nên đọc vị trí cuối bước vật lý trước và cửa đổi trước khi mọi nhân vật di chuyển. Cùng vị trí thì cùng kết quả, mọi lượt.
- `Lever` (`SignalSource` + `IInteractable`): đảo bật/tắt mỗi lần được Interact; không có `FixedUpdate`. Việc đảo xảy ra trong lệnh Interact (Wren ở 0, echo ở 50), vẫn trước mọi motor (100), nên cửa đổi trước khi ai di chuyển; echo lặp E ở cùng tick, cùng vị trí thì gạt cùng cần gạt. Wren và echo cùng bấm trong một tick thì cần gạt đảo hai lần (về như cũ).
- `TimedButton` (`[DefaultExecutionOrder(-50)]`, Overlap mỗi tick như `PressurePlate`): luật đếm nằm trong `ButtonTimer` (C# thuần, có EditMode test). Bấm = tick đầu có người chạm khi nút đang tắt; bật đúng `DurationTicks` = `round(_activeDuration / fixedDeltaTime)` tick; chạm thêm không cộng giờ; hết giờ phải hết người chạm rồi chạm lại mới bật. Thanh `TimerBar` co theo `Remaining01`.
- `Door`: mở = tắt collider rắn (layer `Ground`) và làm mờ sprite (alpha × `_openAlpha`); bản graybox, chưa có animation trượt.
- `MovingPlatform` (`SignalReceiver` + `IMovingGround`, `[DefaultExecutionOrder(-40)]`): Rigidbody2D Kinematic trên layer `Ground`, kích thước = scale gốc, con `Visual` có `PixelSpriteFit`. Vị trí do `PlatformPath` (C# thuần, có EditMode test) tính: mỗi tick đi đúng `speed × fixedDeltaTime` về điểm dừng kế tiếp, chờ `round(waitSeconds / fixedDeltaTime)` tick (chỉ kiểu `LoopWhileOn`), không đọc thời gian. `FixedUpdate` lấy vị trí mới, đặt `Velocity = Δ / fixedDeltaTime` rồi `MovePosition`. Chạy sau nguồn tín hiệu (−50) nên bệ vừa đổi thì nền phản ứng cùng tick; trước motor (100) nên người đứng trên đọc đúng vận tốc của tick này và đi cùng nền trong cùng bước vật lý (motor đã chở theo `IMovingGround` từ 1.13, không cần sửa). `GoToEndWhileOn` đổi tín hiệu giữa đường thì quay đầu tại chỗ. `_alwaysOn` bỏ qua tín hiệu. Reset (`OnRunStart`): dịch chuyển tức thời về điểm đầu (cả `transform` và `Rigidbody2D.position`), vận tốc 0. Điểm dừng lưu tương đối so với chỗ đặt nền; gizmo vẽ đường đi và khung ở mỗi điểm.
- `LaserBarrier` (`SignalReceiver`): gốc là vùng nguy hiểm (BoxCollider2D trigger dày 4 px, layer `Hazard`, component `Hazard`), nên `HazardSensor` của Wren / echo tìm thấy như gai. Laser bật = `!IsActive` (hoặc `IsActive` khi `_invert`); tắt = tắt collider, ẩn `Beam` và tắt `Glow` (Light2D giữ dạng `Behaviour`). `HazardSensor` (−60) kiểm tra mỗi tick một lần nên cùng lượt thì gặp laser ở cùng tick. `Beam` nhấp nháy alpha trong `Update` (chỉ hình ảnh). Dài theo scale gốc; prefab ngang riêng thay vì xoay (`PixelSpriteFit` không hỗ trợ xoay). `Glow` được scale ngược trong `Awake` để đèn tròn.
- `ExitGate`: trigger, lọc layer bằng `LayerMask` (chỉ `Player`) trong `OnTriggerEnter2D`, không `GetComponent`.
- Liên kết trong cùng scene dùng tham chiếu serialize (kéo thả), không qua Event Channel toàn cục.
- Gizmo tín hiệu nằm ở Editor (`SignalLinkGizmos`), không trong gameplay. `SignalReceiver` chỉ mở cho nó đọc `SourceCount`, `GetSource(i)` và `Logic` (không trả mảng, không cấp phát).

## 9. Danh sách Event Channel

| Kênh | Kiểu | Phát bởi | Nghe bởi |
|---|---|---|---|
| `EVT_RunStarted` | void | LevelManager | HUD, LevelAudio, CameraRig (đã tạo) |
| `EVT_RunEnded` | void | LevelManager | HUD, LevelAudio, RunEndFx (đã tạo) |
| `EVT_EchoCountChanged` | int | EchoManager | HUD, Audio (nhạc phân lớp) (đã tạo) |
| `EVT_PlayerDied` | void | PlayerController | LevelManager, CameraRig, LevelAudio (đã tạo) |
| `EVT_LevelCompleted` | LevelDataSO | LevelManager (đã lưu kỷ lục trước khi phát) | HUD, ResultsPresenter, LevelAudio (đã tạo) |
| `EVT_FragmentCollected` | MemoryFragmentSO | MemoryFragment (đã tự lưu trước khi phát) | JournalPresenter (thông báo) (đã tạo) |
| `EVT_JournalToggled` | bool | JournalPresenter | LevelManager (tạm dừng) (đã tạo) |
| `EVT_DialogueRequested` | DialogueSO | TerminalTrigger, LevelIntroDialogue, ResultsPresenter (thoại cuối màn) | DialoguePresenter (đã tạo) |
| `EVT_DialogueToggled` | bool | DialoguePresenter | LevelManager (tạm dừng), TerminalTrigger, ResultsPresenter (đã tạo) |
| `EVT_PauseToggled` | bool | PauseMenuPresenter | LevelManager (tạm dừng) (đã tạo) |

Bổ sung khi phát sinh.

## 10. Dữ liệu lưu

```csharp
[System.Serializable]
public class SaveData
{
    public const int CurrentVersion = 2;                // 2: thêm LevelRecords, Settings (2.13)
    public int Version = CurrentVersion;
    public List<string> CollectedFragmentIds = new();   // task 2.12
    public List<LevelRecord> LevelRecords = new();       // { LevelId, BestEchoes }, một dòng mỗi màn đã qua
    public SettingsData Settings = new();                // MusicVolume, SfxVolume (0..1), Fullscreen
    public bool HasFragment(string id);
    public bool AddFragment(string id);                  // false nếu đã có
    public bool IsLevelCompleted(string levelId);
    public bool TryGetBestEchoes(string levelId, out int best);
    public bool RecordLevelCompleted(string levelId, int echoCount); // true lần đầu hoặc khi ít echo hơn
}
```

- File `save.json` (JSON đọc được bằng Notepad, `JsonUtility`) ở `Application.persistentDataPath` (Windows: `%USERPROFILE%\AppData\LocalLow\<Company>\<Product>`). Ghi an toàn: file tạm → `File.Replace`, bản trước là `save.json.bak`.
- Đổi ý nghĩa một trường thì tăng `CurrentVersion` và chuyển save cũ lúc đọc. Trường mới thêm vào thì save cũ vẫn đọc được (giá trị mặc định).
- Fragment lưu ngay khi nhặt (GDD 9); màn đã qua và kỷ lục lưu khi Wren chạm cổng (`LevelManager`); cài đặt lưu khi đóng trang cài đặt.
- Màn đã mở **không lưu**: tính bằng `LevelProgress` từ `LevelRecords` + thứ tự `LevelCatalog`, nên thêm màn mới vào giữa không làm hỏng save.

Dùng `id` dạng chuỗi trong mỗi SO (không dùng tên asset) để đổi tên file không làm hỏng save.

## 11. Camera và hiển thị

- Pixel Perfect Camera trên Main Camera: độ phân giải tham chiếu **384 × 216**, PPU 16, Grid Snapping = Upscale Render Texture, Crop Frame = Windowbox. Phóng ×5 kín 1920 × 1080, ×6 ở 2560 × 1440, ×3 ở 1280 × 720 / Steam Deck (viền mỏng). Một màn hình = 24 × 13.5 tile.
- Main Camera có `CinemachineBrain` (mặc định). Camera ảo `FollowCamera` (con của `LevelRig`): Tracking Target = Wren, Priority 10, Lens Orthographic Size **6.75** (= 216 / 2 / 16, phải đặt tay: Confiner tính biên theo lens lúc khởi động).
  - Position Composer: Damping X 0.3 / Y 0.5, Screen Position (0, 0.1) (Y dương = thấp hơn giữa màn), Dead Zone 0.08 × 0.2, không Lookahead (dễ rung với Pixel Perfect).
  - Extension: `CinemachinePixelPerfect`, `CinemachineConfiner2D` (Damping 0, Slowing Distance 1; Bounding Shape gán trong từng scene), `CinemachineImpulseListener`.
  - `CinemachineImpulseSource` (Bump, Uniform, 0.2 s, Default Velocity (0.1, −0.2)) + `CameraRig`.
- Mỗi scene có object `CameraBounds` (layer `CameraBounds`, `BoxCollider2D` Is Trigger) ôm mép ngoài toàn bộ tile của màn.
- Shader echo `sg_EchoGlitch` (Sprite Unlit, `Art/Shaders`): toàn bộ logic trong `EchoSprite.hlsl`, gọi qua Custom Function node `EchoSprite`. Tint xanh lơ giữ sáng tối của sprite, alpha 0.6, viền 1 px (HDR, để bloom), sọc ngang 4 px trôi, dải 3 px thỉnh thoảng giật 1 px, dissolve theo noise từng pixel của sprite (`_Dissolve` 0–1). Unlit nên không bị 2D Light làm tối. Viền cần sprite Mesh Type = Full Rect (đã đặt cho mọi sprite trong `SPRITES/player`). Material dùng `_MainTex_TexelSize` nên 2D SRP Batcher bỏ qua material này (cảnh báo vàng trong Console, chấp nhận được với ≤ 4 echo).
- Hậu kỳ: Main Camera bật Post Processing (HDR theo URP asset). `Global Volume` (LevelRig, Priority 0) dùng profile theo khu `vol_Undercity` (`_Project/Settings/Volumes`): Bloom Threshold 1, Intensity 1.2, Scatter 0.5; Vignette 0.3, Smoothness 0.45; không Tonemapping. `RunEnd Volume` (Priority 1, Weight 0, `vol_RunEnd`) do `RunEndFx` điều khiển.
- Ánh sáng 2D (Renderer2D: Light Render Texture Scale 1): `Global Light 2D` (Default + Foreground, 8C88B8, 0.7; 0.55 → 0.7 ở 2.16 vì chơi thử thấy tối), `Background Light 2D` (Background, trắng, 0.8), cả hai trong LevelRig. Spot Light 2D: `Aura Light` trên Wren (FFC890, 0.7, bán kính 0.5/4), `Glow Light` trên Echo (78DCFF, 0.5, 0.25/2.5, tắt theo echo), `Gate Light` trên ExitGate (6BFFB0, 1.3). Đèn neon dùng prefab `NeonLight` (`Prefabs/Environment`): đèn cho biển trên ảnh nền là con của lớp nền trong `Background_Undercity` (target Background, 1.8); đèn cho Decor đặt trong object `Lights` của scene (target Default). Muốn neon toả bloom thì Intensity > 1.
- Thế giới sống (2.17): xe bay ở Sorting Layer `Default`, Order −27 (làn Far) và −23 (làn Near), tức trước mọi lớp nền (layer `Background`) nhưng sau Decor (−20), mặt đất (−10) và mọi vật gameplay. Biển neon và đèn giao thông Order −9 (−8 cho bảng đèn): trước mặt đất, sau vật giải đố, terminal, fragment (≥ −5), echo (−1), Wren (0). Biển và bảng đèn dùng `Sprite-Unlit-Default` nên luôn sáng; cột đèn và xe dùng vật liệu Lit như nền. Biển và đèn đặt trong object `Props` ở gốc mỗi scene màn.
## 12. Kiểm thử và công cụ

- **EditMode test (tuỳ chọn):** ghi một chuỗi command rồi phát lại, kiểm tra thứ tự và tick; `ResetRegistry`; luật AND / OR / TOGGLE (`ActivationLogicTests`); `ServiceLocator` (`ServiceLocatorTests`); đổi dB và chọn clip không lặp (`AudioTests`); hệ số phóng UI, độ dài thanh, nhấp nháy, mờ tên màn (`HudTests`); nhịp dừng sau dấu câu của chữ chạy (`DialogueTests`); lưu / tải, file hỏng đọc bản backup, id trùng (`SaveTests`, thư mục tạm); kỷ lục ít echo nhất, mở khoá màn, Continue, đọc save v1, file sửa tay, kích thước cửa sổ (`ProgressTests`); nấc âm lượng, chữ % và kỷ lục (`MenuTests`); chọn trang vòng, định dạng tên màn, độ mờ thông báo (`JournalTests`); so với par, chữ số echo, màn kế tiếp (`ResultsTests`); dòng CSV chơi thử, dấu phẩy và số thập phân (`PlaytestCsvTests`). Tổng 98 test (2.16).
- **Debug overlay** (`UI/Diagnostics/DebugOverlay`, góc dưới trái, phím F3; F5 tải lại scene qua `ISceneService`, cần Boot): hiển thị trạng thái lượt, tick hiện tại, số command đã ghi, state của Wren và danh sách echo từ `EchoManager` (`Echoes: 2/3`, mỗi echo một dòng `tick N` hoặc `done`, dòng 1 là echo cũ nhất). Echo phát lại đúng thì tick của echo bằng tick của lượt mới. Gán `LevelManager` thì dòng đầu hiện số lượt và state (`Run 3: Running`).
- **`EchoDriftProbe`** (Sandbox): in tóm tắt mỗi lượt (lý do, giữ hay bỏ), số echo mỗi khi đổi, và khoảng cách (px) giữa điểm echo **mới nhất** dừng và điểm Wren lúc lượt đó kết thúc.
- **Gizmo:** vẽ quỹ đạo đã ghi của từng tiếng vọng trong Scene view.
