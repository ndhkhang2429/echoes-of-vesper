# 08 — Lộ trình công việc

> Phiên bản: v0.2.18 — 28/11/2026 (task 5.1 xong: bản Release `v0.9.0` để đăng cộng đồng / itch.io; bỏ bản Development và buổi chơi thử có log; 4.6, 4.7 làm sau). Trước đó v0.2.17 — 28/11/2026 (task 4.5 xong; chơi thử với người ngoài chuyển sang 5.1). Trước đó v0.2.16 — 25/11/2026 (task 4.4d xong). Trước đó v0.2.15 — 24/11/2026 (task 4.4c xong). Trước đó v0.2.14 — 23/11/2026 (task 4.4b xong; phần thưởng sao tách thành 4.4c token + tủ đồ, 4.4d phụ kiện). Trước đó v0.2.13 — 23/11/2026 (task 4.4 xong). Trước đó v0.2.12 — 23/11/2026 (task 4.3 xong). Trước đó v0.2.11 — 23/11/2026 (task 4.2 xong). Trước đó v0.2.10 — 23/11/2026 (task 4.1c xong). Trước đó v0.2.9 — 20/11/2026 (task 4.1b xong). Trước đó v0.2.8 — 19/11/2026 (task 4.1 xong). Trước đó v0.2.7 — 17/11/2026 (task 3.10 xong, xong M3; task 3.9 xong; trước đó: task 3.8 xong; Chương 2 tách thành mốc riêng M6; thêm 4.1c cổng thoát cao hơn, 4.4b sao theo thời gian)
> Cách dùng: làm **từ trên xuống**, mỗi lần một task. Xong task nào thì đổi `[ ]` thành `[x]`, commit, rồi làm task kế tiếp.
> Mỗi task nhỏ, khoảng 1–3 buổi làm. Nếu một task kéo dài hơn, chia nhỏ ra.
> Task có dấu ⭐ là tuỳ chọn, có thể bỏ nếu thiếu thời gian (xem quy tắc cắt giảm trong 07_Progress).

---

## Quy trình cho mỗi task

1. Nói với Claude: "Bắt đầu task X.Y".
2. Làm, test trong Unity đến khi đạt mục **Xong khi**.
3. Kiểm tra Definition of Done (07_Progress mục 4).
4. Commit và push với message gợi ý.
5. Đánh dấu `[x]` trong file này, ghi một dòng vào nhật ký buổi làm việc (07_Progress).
6. Nói với Claude: "Xong task X.Y" để nhận hướng dẫn task tiếp theo.

Cuối mỗi Mốc: tải lại 07_Progress và 08_Roadmap mới nhất vào Claude Project.

---

## M0 — Chuẩn bị

- [x] **0.1 Project Unity + Git + GitHub** — cấu trúc thư mục, asmdef, package, repo private.
- [x] **0.2 Import asset** — tải Warped City và Warped City 2, import vào `Assets/ThirdParty/`, điền 05_Assets.md.
  *Xong khi:* `git lfs ls-files` liệt kê các file .png; mục ❓ trong 05_Assets đã được thay bằng thông tin thật.
  *Commit:* `art: import Warped City asset packs`
- [x] **0.3 Preset import sprite** — Point, PPU 16, không nén; gán trong Preset Manager.
  *Xong khi:* kéo một sprite mới vào, nó tự nhận đúng thông số.
  *Commit:* `chore: add sprite import preset`
- [x] **0.4 Camera pixel perfect** — Pixel Perfect Camera 320×180, PPU 16 trong `Sandbox_Movement`; dựng nền graybox bằng vài ô vuông.
  *Xong khi:* ô vuông 16×16 hiển thị sắc nét, không méo khi đổi kích thước cửa sổ Game.
  *Commit:* `chore: set up pixel perfect camera in sandbox`

## M1 — Prototype cơ chế cốt lõi (graybox, chưa cần đẹp)

- [x] **1.1 Event Channel** — `EventChannelSO<T>`, `VoidEventChannelSO`, `IntEventChannelSO`, `BoolEventChannelSO` trong Core.
  *Xong khi:* một script phát sự kiện, script khác nhận được, kết nối qua kéo thả SO.
- [x] **1.2 Input** — Input Actions (Move, Jump, Interact, EndRun, DeleteEcho, Restart, Pause) và `InputReaderSO`.
  *Xong khi:* bấm phím thì Console in đúng hành động, cả bàn phím lẫn tay cầm.
- [x] **1.3 Command** — `ICommand`, `IControllable`, các command Move / JumpPress / JumpRelease / Interact.
  *Xong khi:* biên dịch không lỗi; có thể viết EditMode test đơn giản ⭐.
- [x] **1.4 CharacterMotor** — di chuyển, nhảy, nhảy cao theo thời gian giữ phím, coyote time, jump buffer, kiểm tra chạm đất; thông số trong `PlayerMovementSO`.
  *Xong khi:* hình vuông chạy nhảy mượt; chỉnh thông số trong SO lúc đang Play thấy thay đổi ngay.
- [x] **1.5 PlayerController** — input → command → motor; state machine Idle / Run / Jump / Fall / Dead.
  *Xong khi:* điều khiển hoàn toàn qua Command, không gọi motor trực tiếp từ input.
- [x] **1.6 Ghi lại** — `CommandRecorder`, `Recording`, `TimedCommand`, chạy theo tick trong FixedUpdate.
  *Xong khi:* kết thúc lượt, Console in số command đã ghi và tick cuối.
- [x] **1.7 Phát lại** — `EchoController` phát `Recording` vào một `CharacterMotor` thứ hai.
  *Xong khi:* bấm F, một hình vuông thứ hai lặp lại chính xác đường đi vừa rồi.
- [x] **1.8 Debug overlay** — hiện tick, số command, trạng thái lượt trên màn hình.
  *Xong khi:* bật/tắt được bằng một phím; giúp kiểm tra các task sau.
- [x] **1.9 Vòng đời lượt** — `LevelManager` (state machine), `LevelDataSO`, `IResettable`, `ResetRegistry`; Wren về điểm xuất phát mỗi lượt.
  *Xong khi:* kết thúc lượt → mọi đối tượng reset → lượt mới bắt đầu cùng các echo.
- [x] **1.10 EchoManager** — nhiều echo, FIFO theo `maxEchoes`, phím Q xoá echo mới nhất, R chơi lại; dùng Object Pool + `EchoFactory`.
  *Xong khi:* với maxEchoes = 3, tạo echo thứ 4 thì echo cũ nhất biến mất.
- [x] **1.11 Tín hiệu cơ bản** — `SignalSource`, `SignalReceiver`, `ActivationLogicSO` (AND / OR / TOGGLE), `PressurePlate`, `Door`, `ExitGate`.
  *Xong khi:* echo đứng trên bệ giữ cửa mở cho người chơi đi qua và chạm cổng thoát.
- [x] **1.12 Nguy hiểm và cái chết** — gai / vực; chết = kết thúc lượt và tạo echo; echo chạm nguy hiểm thì tan biến.
  *Xong khi:* hai trường hợp đều hoạt động đúng sau reset.
- [x] **1.13 Kiểm tra desync và chốt luật** — chạy cùng một lượt 20 lần, so vị trí cuối; quyết định có cần snapshot vị trí không; thử echo rắn và không rắn.
  *Xong khi:* đã chốt hai câu hỏi mở trong GDD (echo có rắn không, có cần snapshot không) và ghi vào nhật ký quyết định.

**Kiểm tra Mốc 1:** ✅ (25/10/2026) màn 1-2 dạng graybox chơi trọn vẹn được từ đầu đến cuối.

## M2 — Vertical slice: Khu 1 hoàn chỉnh

- [x] **2.1 Animation nhân vật** — cắt spritesheet, Animator, animation chạy theo state của motor.
- [x] **2.2 Tilemap Khu 1** — Tile Palette, Rule Tile từ Warped City, background parallax 3 lớp.
*Xong khi:* màn 1-2 dùng tile thật thay graybox, va chạm không đổi, nền 3 lớp trôi parallax khi camera di chuyển.
- [x] **2.3 Camera** — Cinemachine theo người chơi, extension Pixel Perfect, confiner theo biên màn.
- [x] **2.4 Hình ảnh echo** — Shader Graph phát sáng / glitch, shader dissolve khi tan biến.
- [x] **2.5 Ánh sáng và hậu kỳ** — 2D Lights cho neon và nhân vật, Volume với bloom và vignette.
 *Xong khi:* màn 1-2 có ánh sáng môi trường tối, quầng sáng quanh Wren, neon và cổng thoát phát sáng; viền echo và neon có bloom; có vignette; chromatic aberration ngắn khi hết lượt; echo vẫn khớp 0 px.
- [x] **2.6 Giải đố Khu 1 còn lại** — `Lever` (tương tác E, echo cũng gạt được), `TimedButton`.
 *Xong khi:* bấm E cạnh cần gạt thì nó bật/tắt và cửa phản ứng; echo lặp lại E cũng gạt được ở đúng tick đó; nút hẹn giờ bật N giây sau khi được chạm (có thanh đếm giờ), hết giờ thì tắt và phải rời ra chạm lại mới bật lại; cả hai về trạng thái tắt mỗi lượt; test EditMode qua; echo vẫn khớp 0 px.
- [x] **2.7 Gizmo tín hiệu** — vẽ đường nối nguồn → bộ nhận trong Scene view.
 *Xong khi:* Scene view vẽ mũi tên từ mỗi nguồn tới bộ nhận (vàng = tắt, xanh = bật, cập nhật lúc Play); cạnh bộ nhận có nhãn luật và số nguồn đang bật (`OR 1/3`); chọn một nguồn hoặc bộ nhận thì đường của nó đậm lên, đường khác mờ đi; nối sai hiện chữ đỏ (thiếu logic, không có nguồn, ô trống, nguồn chưa nối); code gizmo nằm trong assembly Editor, không vào bản build.
- [x] **2.8 Boot và chuyển cảnh** — scene Boot, `ServiceLocator`, `SceneService` với fade; tự load Boot khi Play từ scene bất kỳ.
 *Xong khi:* bấm Play ở bất kỳ scene nào (màn hay Sandbox) thì game đi qua Boot rồi vào đúng scene đó, hiện dần từ màn đen; lượt đầu chỉ bắt đầu khi đã hiện xong; F5 (Dev) tải lại màn với fade ra/vào và chơi lại bình thường (echo lệch 0 px, Console sạch); tắt được bằng menu EchoGame → Play From Boot; Build Profiles: Boot đứng đầu, không có scene Sandbox; `ServiceLocator` có EditMode test.
- [x] **2.9 Âm thanh** — `AudioService`, `AudioCueSO`, Audio Mixer (Music / SFX / UI); SFX cơ bản; nhạc Khu 1.
 *Xong khi:* Play từ bất kỳ màn nào thì nhạc Khu 1 hiện dần và chạy liền mạch qua F5 / chuyển màn; Wren có tiếng bước chân, nhảy, tiếp đất; echo có cùng các tiếng đó, nhỏ hơn và có tiếng vang (nhóm Echo); bệ, cần gạt, nút hẹn giờ, cửa kêu khi bật / tắt; kết thúc lượt, echo xuất hiện / tan biến, chết, hoàn thành màn đều có âm thanh; reset lượt không phát tiếng thừa; mixer có Music / SFX (con: Echo) / UI với 4 tham số âm lượng được expose; echo lệch 0 px; GC Alloc 0 B khi chơi; EditMode test xanh.
- [x] **2.10 HUD** — số echo / tối đa, thanh thời gian lượt, tên màn (MVP).
 *Xong khi:* vào màn thì tên màn hiện rồi mờ dần (chỉ lần đầu, không hiện lại khi reset); số ô echo bằng Max Echoes của màn, ô sáng khi có echo, Q / R làm ô tối đúng; khi đầy thì ô echo cũ nhất nhấp nháy; thanh thời gian hết đúng lúc lượt tự kết thúc, 10 s cuối đỏ và nhấp nháy, về đầy khi lượt mới, đứng yên khi hoàn thành màn; chữ và hình HUD sắc nét ở mọi kích thước cửa sổ và nằm trong khung game; fade của Boot che HUD; debug overlay ở góc dưới trái; echo lệch 0 px; GC Alloc 0 B; EditMode test xanh.
- [x] **2.11 Terminal và hội thoại** — `DialogueSO`, hộp thoại chữ chạy, terminal ARC.
 *Xong khi:* Wren đứng cạnh terminal thì hiện phím E, đi ra thì tắt; bấm E thì hộp thoại mở, chữ chạy từng chữ có tiếng blip, mặt ARC trên terminal và trong hộp nói theo; E / Space / Enter khi đang chạy thì hiện hết dòng, bấm lại sang dòng sau, hết thì đóng; khi hộp mở cả màn đứng yên (Wren, echo, thời gian lượt); đóng xong chơi tiếp, phím vừa bấm không làm Wren nhảy hay mở lại terminal; echo lặp E ở terminal không mở hộp thoại; đoạn mở đầu Level_1-2 hiện 1 lần sau fade, không hiện lại khi R; terminal chưa đọc thì màn hình nhấp nháy; chữ sắc nét ở mọi kích thước cửa sổ; F5 lúc đang đọc không làm đứng hình; echo lệch 0 px; GC Alloc 0 B khi chữ chạy; EditMode test xanh.
- [x] **2.12 Memory Fragments** — vật phẩm, lưu lại đã nhặt (`JsonSaveService`, phần fragment), màn hình nhật ký.
 *Xong khi:* fragment trong Level_1-2 lơ lửng, lấp lánh, toả sáng; Wren chạm thì nổ hạt sáng + tiếng chuông, góc trên phải hiện thông báo tên trang rồi mờ dần; echo đi qua không nhặt; J mở nhật ký, cả màn đứng yên, danh sách mọi trang (chưa nhặt hiện `? ? ?`), W/S chọn trang, chữ nằm gọn trong trang; J / Tab / Esc đóng, phím vừa bấm không mở lại; R hoặc chết không làm fragment hiện lại; thoát Play vào lại thì fragment hiện mờ và nhật ký vẫn nhớ; xoá save (EchoGame → Save → Delete Save File) thì fragment sáng lại; chữ sắc nét ở mọi kích thước cửa sổ; echo lệch 0 px; GC Alloc 0 B khi chơi bình thường; EditMode test xanh.
- [x] **2.13 Save và menu** — mở rộng `SaveData` (màn đã qua, kỷ lục echo, cài đặt), mở khoá màn, màn hình chính, chọn màn, tạm dừng.
 *Xong khi:* Play từ Boot thì vào màn hình chính (nền thành phố trôi chậm, tên game), nút đầu là NEW GAME khi save trống, CONTINUE khi đã chơi; chuột, W/S, Enter, Esc đều dùng được, có tiếng tick / xác nhận; LEVELS hiện các màn (đã qua: CLEAR + kỷ lục echo / par + fragment; chưa mở: `? ? ?` LOCKED, không vào được); chọn màn thì vào qua fade, nhạc liền mạch; Esc trong màn mở menu tạm dừng, cả màn đứng yên; RESUME / Esc chơi tiếp, phím vừa bấm không tới Wren; JOURNAL mở nhật ký rồi quay lại menu; SETTINGS đổi âm lượng ngay, Fullscreen bật/tắt, thoát Play vào lại vẫn nhớ; MAIN MENU về màn hình chính; qua màn thì save ghi kỷ lục ít echo nhất và màn sau mở khoá; save cũ vẫn đọc được; Scene List: Boot, MainMenu, các màn; echo lệch 0 px sau khi tạm dừng; GC Alloc 0 B khi chơi; EditMode test xanh.
- [x] **2.14 Màn hình kết quả** — số echo đã dùng so với par, fragment đã nhặt.
 *Xong khi:* chạm cổng thì Wren đứng lại, echo chạy thêm khoảng 1 giây, rồi hiện thoại cuối màn (nếu có); đóng thoại thì hiện bảng LEVEL CLEAR: tên màn + khu, `ECHOES USED x / PAR y` với nhãn UNDER PAR! / ON PAR / OVER PAR, BEST (+ NEW BEST khi phá kỷ lục cũ), FRAGMENT (tên trang hoặc NOT FOUND); echo vẫn phát lại phía sau; Next Level (ẩn ở màn cuối), Replay (lượt 1, không echo, phím vừa bấm không tới Wren), Main Menu; chuột / bàn phím dùng được, có tiếng; R / Esc / J không có tác dụng sau khi chạm cổng; echo lệch 0 px sau Replay; GC Alloc 0 B khi chơi; EditMode test xanh.
- [x] **2.15 Thiết kế màn 1-1 đến 1-5** — theo quy trình trong 06_Levels: giấy → graybox → chơi thử → trang trí.
 *Xong khi:* từ Main Menu chơi liền 1-1 → 1-2 → 1-3 → 1-4 → 1-5 (Next Level nối đúng, sau 1-5 nút Next ẩn); mỗi màn giải được với đúng par và các cách lách ghi trong 06 không qua được với ít echo hơn; mỗi màn có thoại đầu, thoại cuối, một terminal và một Memory Fragment ở chỗ phải khám phá; 1-1 không dùng echo (F và Q không có tác dụng, HUD không hiện ô echo, không hết giờ lượt); cả 5 màn dùng tileset thật và nền parallax (trang trí Decor / đèn neon / chữ trên tường của 1-1, 1-3, 1-4, 1-5 dời sang cuối 2.16, quyết định 02/11/2026); echo lệch 0 px ở 1-4 và 1-5; GC Alloc 0 B khi chơi; 06_Levels điền đủ thiết kế cho 5 màn.
- [x] **2.16 Chơi thử Khu 1** — người chơi không được gợi ý; ghi lại chỗ kẹt và sửa.
 *Xong khi:* có bản build Windows chơi từ Main Menu qua hết 1-5; ít nhất 1 người (đổi từ 2 người ngày 06/11/2026, lý do ở 07) đã chơi Khu 1 mà không được gợi ý, có phiếu quan sát và file log chơi thử (thời gian, số lượt, số lần chết, R, Q mỗi màn); mọi chỗ kẹt (kẹt quá 3 phút ở một chỗ) được ghi vào 06 kèm cách sửa và đã sửa; chỗ đã sửa được chơi lại không kẹt nữa; bố cục chốt xong thì trang trí 1-1, 1-3, 1-4, 1-5 (Decor, đèn neon, chữ 19:47 ở 1-4); par và các cách lách trong 06 vẫn đúng; echo lệch 0 px (đo lại với luật mới: 07 tồn đọng #12); GC Alloc 0 B khi chơi; EditMode test xanh.
- [x] **2.17 Thế giới sống Khu 1** — xe bay (`v-red`, `v-truck`, `v-yellow`) thỉnh thoảng chạy ngang lớp nền xa theo hai chiều, tốc độ và độ cao ngẫu nhiên, nhỏ và tối dần theo độ xa; biển neon nhấp nháy; đèn giao thông đổi màu. Chỉ để nhìn (01_GDD mục 11).
 *Xong khi:* mọi màn Khu 1 và màn hình chính có xe bay ngang nền khoảng mỗi 6–15 giây, xe không bay trước lớp mặt đất và không che vật giải đố; có ít nhất 2 biển neon nhấp nháy mỗi màn; dùng pool tạo sẵn, không `Instantiate` khi chơi, GC Alloc 0 B; không ảnh hưởng echo (lệch 0 px) và chạy đúng cả khi tạm dừng (dừng theo) và khi đặt lại lượt (không reset, chạy tiếp); thông số trong ScriptableObject.

**Kiểm tra Mốc 2:** một bản build Windows chơi được Khu 1 từ menu đến hết màn 1-5, có hình ảnh, âm thanh, lưu game. Đây là bản có thể đem đi demo nếu cần.
  ✅ *Đạt 07/11/2026:* bản Release `Builds/M2_Demo` (v0.2.0), chơi từ menu đến hết 1-5, `Player.log` không có lỗi.

## M3 — Nội dung: Khu 2 và Khu 3

- [x] **3.1 MovingPlatform và LaserBarrier**
 *Xong khi:* nền di động nghe tín hiệu (AND / OR / TOGGLE) với 2 kiểu `LoopWhileOn` và `GoToEndWhileOn` + tuỳ chọn Always On; Wren và echo đứng trên được chở theo, không trượt, nhảy được khi nền chạy; rào laser bật thì giết Wren / echo tan biến, tín hiệu tắt nó (tuỳ chọn Invert), có Light 2D; đầu mỗi lượt cả hai về trạng thái đầu; prefab `MovingPlatform`, `LaserBarrier`, `LaserBarrier_Horizontal` trong `Prefabs/Puzzle`, gizmo đường đi; echo trên nền và qua laser lệch 0 px (`DesyncTestRunner`); GC Alloc 0 B; EditMode test xanh.
- [x] **3.2 Kẻ địch tuần tra** — `EnemyBrain` (state machine theo tick, `IResettable`), `TargetSelector` chọn Wren hoặc echo gần nhất. Drone (Patrol / Chase, lao vào) và Cop (đi tuần, thấy mục tiêu cùng tầng thì dừng bắn `enemy-shoot`). Đạn dùng pool, layer `Hazard`; echo trúng đạn thì tan biến.
 *Xong khi:* `EnemyBrain` (state theo tick, `IResettable`, order −65) với `TargetSelector` chọn Wren hoặc echo gần nhất có tầm nhìn; Drone tuần tra theo điểm, thấy mục tiêu thì **Windup → Dive** (lao thẳng, thay cho Chase), chạm thì nổ, đầu lượt sau hiện lại, nhấp nhô và quay mặt theo hướng bay; Cop đi tuần (hoặc đứng gác), thấy mục tiêu cùng tầng thì dừng ngắm rồi bắn `enemy-shoot`, đạn pool 4 viên, layer `Hazard`, chạm tường thì vỡ; Wren trúng thì chết, echo trúng thì tan biến; prefab `Drone`, `Cop`, `EnemyBullet` trong `Prefabs/Enemies` (dựng bằng menu `EchoGame/Enemies`); echo lệch 0 px qua 4 kịch bản; GC Alloc 0 B; EditMode test xanh (`TargetSelectorTests`).
 ✅ *Kết quả:* Drone dùng Windup/Dive thay cho Chase vì dễ đọc và né được hơn; laser chưa phá kẻ địch (07 backlog #16).
- [x] **3.3 Tháp canh và Egg turret** — tháp canh bắn theo chu kỳ (`turret`, `shot`); egg turret xoay theo mục tiêu gần nhất, bắn loạt (WC2). Tháp canh không còn ⭐ vì xuất hiện từ 2-2 (06 mục 2); egg turret ⭐.
 *Xong khi:* tháp canh đứng yên, bắn `shot` thẳng theo hướng mặt theo nhịp cố định (mặc định 2 s, chỉnh chu kỳ và phát đầu trên từng tháp để so le), nháy đỏ + kêu ù 0.4 s trước mỗi phát; egg turret thấy mục tiêu gần nhất trong tầm (không bị tường chắn) thì quay mặt, mở vỏ, nháy đỏ 0.6 s, khoá hướng rồi bắn loạt 3 viên; đạn dùng pool chung (tách từ Cop), layer `Hazard`, echo chắn được đạn, echo gần hơn kéo hướng ngắm egg turret; chạm tháp chết; đầu lượt mọi tháp và đạn về trạng thái đầu; `DesyncTestRunner` PASS 0.000 px ở 5 tình huống, GC 0 B, EditMode test xanh (`TurretRhythmTests` 6); prefab `Turret`, `TurretShot`, `EggTurret`; Docs 01, 03, 04, 05, 06, 07, 08.
 ✅ *Kết quả:* egg turret khoá hướng trước loạt bắn (không ngắm lại từng viên) để né được; đạn egg turret dùng lại `EnemyBullet`; tháp canh dùng 1 frame đầu nhìn trái.
- [x] **3.3b Patrol Cruiser** ⭐ — `v-police` bay theo làn cố định, thả đạn xuống theo nhịp khi có mục tiêu bên dưới (ra mắt 3-3).
 *Xong khi:* xe bay qua lại theo làn cố định (`Lane Left` / `Lane Right` trên từng xe), dừng 0.5 s mỗi đầu rồi quay đầu, đường bay không phụ thuộc mục tiêu; nhịp cố định (mặc định 1 s, chỉnh từng xe), đến nhịp chỉ thả bom khi có Wren / echo ngay bên dưới (lệch ≤ 1 ô, trong 12 ô, không bị tường chắn), nháy đỏ + kêu ù 0.4 s trước nhịp khi có người bên dưới; bom rơi thẳng, dùng pool chung, layer `Hazard`, trúng echo thì mất; chạm xe chết; đầu lượt xe và bom về trạng thái đầu; `DesyncTestRunner` PASS 0.000 px ở 3 tình huống, GC 0 B, EditMode test xanh (`PatrolLaneTests` 7); prefab `PatrolCruiser`, `CruiserBomb`; Docs 01, 03, 04, 05, 06, 07, 08.
 ✅ *Kết quả:* xe `v-police` vẽ lại nửa cỡ (~5 ô) và bom tự vẽ sau khi người làm thấy xe quá to, bom quá nhỏ; đèn còi đỏ / xanh; echo hứng bom ở độ cao khác chưa thử được trong Sandbox phẳng, thử ở 3-3 (07 tồn đọng #20).
- [x] **3.4 Tilemap Khu 2** — Warped City 2.
 *Xong khi:* đất Khu 2 `tile_skyline_ground` (mái tím) và `tile_skyline_tower` (mái gạch đỏ) là `LayeredGroundTile` (sprite tự cắt nửa ô, viền tối ở mép hở, hoa văn theo `x mod 4`, collider cả ô); palette `pal_Skyline`; cột đỡ và giàn chéo tự đặt trên Decor; tháp tròn `O` / `U` (2 tháp của `front.png` giữ nguyên hình) đứng sau đường đi, mái một chiều; `Background_Skyline` 3 lớp (trời, thành phố đỏ, tháp tím) không lộ mép; ánh sáng chiều `EBD7EB` 0.85 chỉ ở scene Khu 2; builder theo khu (Build Graybox Levels / Build Skyline Levels, Khu 1 không đổi) + scene thử `Sandbox_Skyline`; echo lệch 0 px trên đất mới, GC 0 B, EditMode test xanh (+15); Docs 03, 04, 05, 06, 07, 08.
 ✅ *Kết quả:* theo góp ý người làm, tòa đỏ của `front.png` thành đất `=` thay cho lớp nền gần, nền xa hạ xuống; tháp tròn thêm sau bước 3, ban đầu chặn đường nên đổi sang mái một chiều; trang trí riêng từng màn để 3.5 (07 tồn đọng #21).
- [x] **3.5 Thiết kế màn 2-1 đến 2-7** (2-6 Drift là ⭐; 2-2 và 2-5 là màn thêm 31/10/2026). Dựng bằng menu Build Skyline Levels (thêm vào `SkylineBlueprints`), mỗi màn 1–2 tháp tròn.
 *Xong khi:* 7 màn dựng từ sơ đồ (builder tự đặt nền di động, laser, tháp canh, drone, cop, bệ `Q` / `R`, vùng chết dưới hố, đồ trang trí); chơi nối tiếp từ menu 1-5 → 2-1 … 2-7; mỗi màn giải được với đúng par, các cách lách ghi ở 06 không qua; có thoại đầu / terminal / thoại cuối và Memory Fragment FRG_06 … FRG_12 (bản nháp, sửa lời ở 3.9); mỗi màn có biển neon, đèn giao thông (trừ 2-6), xe bay nền, graffiti ở 2-1; echo lệch 0 px ở 2-4, 2-6, 2-7, GC 0 B; Docs 02, 03, 04, 06, 07, 08.
 ✅ *Kết quả:* 2-6 par 2 → 1 (mẹo đi lệch, cách vụng 3 echo); sau chơi thử kẻ địch không đứng sát cửa / cổng mà tuần tra giữa đường có chỗ trú, thoại không giải thích chiêu kẻ địch; người làm thêm tháp canh ở 2-2, drone ở 2-4 và 2-7; đồ trang trí Khu 2 nằm trong sơ đồ nên dựng lại không mất. Người làm báo đo desync / GC xong, không gửi dòng log.
- [x] **3.6 Phong cách Khu 3** — cùng tileset, đổi ánh sáng và màu bằng Volume.
 *Xong khi:* builder có vùng `Tower` (menu Build Tower Levels, `TowerBlueprints`), tự gán ánh sáng và `vol_Tower` (menu Build Tower Volume); `Sandbox_Tower` (bố cục 2-7) khác hẳn `Level_2-7` mà vẫn cùng thành phố; Wren, echo, đạn, laser, kẻ địch, bệ, cửa đọc rõ; Khu 1–2 không đổi; echo lệch 0 px, GC 0 B, EditMode test xanh; Docs 03, 04, 05, 06, 07, 08.
 ✅ *Kết quả:* hướng "tháp đóng băng" (xanh chàm lạnh, ít màu), bỏ hướng vàng vì giống Khu 2 và làm Wren chìm; sau ảnh chụp đầu, nền thành phố chỉnh lạnh hơn (`6890E0` 0.8, Saturation −20). Người làm báo desync / GC / test đều pass, không gửi dòng log.
- [x] **3.7 Thiết kế màn 3-1 đến 3-5** (3-3 Elevator Shaft là ⭐; 3-2 và 3-4 là màn thêm 31/10/2026). Trước đó đổi menu chọn màn sang 18 dòng (07 tồn đọng #11).
 *Xong khi:* menu chọn màn 18 dòng có cuộn; 5 màn dựng bằng Build Tower Levels (builder thêm Egg turret `g` và Patrol Cruiser `v`), chơi nối tiếp 2-7 → 3-1 … 3-5; mỗi màn giải được với đúng par, cách lách ghi ở 06 không qua; bom 3-3 trúng tiếng vọng trên mà không trúng tiếng vọng dưới (07 #20); thoại đầu / terminal / thoại cuối và FRG_13 … FRG_17 (bản nháp, thoại không giải thích kẻ địch); trang trí sau khi chốt bố cục; echo lệch 0 px ở 3-3, 3-4, 3-5, GC 0 B, EditMode test xanh; Docs 01, 02, 03, 04, 06, 07, 08.
 ✅ *Kết quả:* 3-2 par 3 → 2, 3-3 max 3 → 4, 3-4 max / par 4 / 3 → 3 / 2; người làm chơi cả 5 màn không cần sửa bố cục; trang trí chỉ màu lạnh. Người làm muốn game dài hơn với màn khó: thêm 3.7b và 3.8b. Desync / GC / test báo ổn, không gửi dòng log.
- [x] **3.7b Màn khó 3-6 và 3-7** (thêm 14/11/2026) — hai màn dài, khó, nhiều chướng ngại, đủ cả 6 loại kẻ địch (drone, cop, tháp canh, egg turret, Patrol Cruiser, laser / thang), đặt trước 3-F làm cao trào. Không thêm cơ chế mới; vẫn theo luật đặt kẻ địch của 06. Menu chọn màn thêm 2 dòng (cuộn sẵn).
 *Xong khi:* 3-6, 3-7 dựng bằng Build Tower Levels, nằm sau 3-5 trong menu chọn màn 20 dòng; giải được với par 3, vẫn qua với 4 tiếng vọng, cách lách 2 tiếng vọng không qua; lượt khoảng 45–60 s (giới hạn 120 s); FRG_18, FRG_19 và thoại (bản nháp, không giải thích kẻ địch); trang trí màu lạnh; echo lệch 0 px, GC 0 B, EditMode test xanh; Docs 02, 03, 06, 07, 08.
 ✅ *Kết quả:* 3-6 Night Watch (146 × 24) và 3-7 The Long Stair (48 × 62), cả hai max 4 / par 3, mẹo par: một tiếng vọng làm hai việc ở hai thời điểm; nửa sau Wren đi một mình qua cop / drone / Egg turret. Lỗi builder lần đầu (chữ cop vẽ đè lên tháp `O`) sửa ngay. Người làm chơi cả hai màn không góp ý bố cục; desync / GC / test báo ổn, không gửi dòng log. Phát hiện lỗi nhật ký chỉ hiện 13 / 19 trang (07 tồn đọng #22). Người làm đề xuất cảnh quay xem trước màn: thêm task 4.1b.
- [x] **3.8 Màn kết 3-F và đoạn kết** — camera, text, bình minh 19:48.
 *Xong khi:* 3-F dựng bằng Build Tower Levels (dòng 20 menu chọn màn), max 4 / par 4, 3 tiếng vọng không qua; chạm X phát đoạn kết thay cho màn hình kết quả: camera vào phòng lõi, gặp Iris, lá thư, lõi tắt, 19:47 → 19:48, bình minh (màu ấm đầu tiên của Khu 3), thoại cuối, Wren và tiếng vọng mờ dần, `ARC: Post Office 9 — Delivered.`, THE END, E về menu; có âm thanh và nhạc kết; Iris tự làm từ sprite CC0; echo lệch 0 px, GC 0 B, EditMode test xanh; Docs 01–08.
 ✅ *Kết quả:* đoạn kết là state machine `EndingDirector` do builder dựng; Gameplay giờ tham chiếu URP (Light2D). Sau bước 2 thêm âm thanh và nhạc kết tự tổng hợp vì người làm thấy "đơn điệu"; người làm thích đoạn kết. Phát hiện ô Catalog trống trong MainMenu từ 3.7 (07 #23, đã sửa). Desync / GC / test báo xong, không gửi dòng log. Người làm chốt game chia chương: 3-F kết Chương 1, Chương 2 thành mốc riêng M6 (sau khi phát hành Chương 1).
- [x] **3.9 Viết toàn bộ text** — terminal, graffiti, 19 Memory Fragments theo 02_Story (4 mảnh mới cho màn thêm, FRG_18 / 19 cho 3-6, 3-7). Trước đó sửa nhật ký để hiện đủ 19 trang (07 tồn đọng #22).
 *Xong khi:* nhật ký (J và từ menu) xem được đủ 19 trang; toàn bộ thoại, nhật ký, chữ trên tường, tên màn đọc duyệt và khớp sự thật trong 02; graffiti của Wren có thêm ở Khu 2; không tràn chữ; EditMode test xanh; Docs 02, 06, 07, 08.
 ✅ *Kết quả:* nhật ký cuộn 13 dòng trên 19 trang (mũi tên thêm vào prefab tại chỗ). Text đã có bản nháp từ các task trước nên 3.9 là vòng đọc duyệt: sửa 3 mâu thuẫn (Iris ở 3-F, `FRG_15`, thoại 3-6), 8 sửa nhỏ, 2-7 đổi tên Last Roof; thêm graffiti ở 2-3, 2-5, 2-7, 3-7. Người làm duyệt "ổn".
- [x] **3.10 Nhạc còn lại** — Khu 2, Khu 3, menu, kết.
 *Xong khi:* Khu 2, Khu 3 (cả 3-F), menu và đoạn kết mỗi nơi có nhạc riêng; mọi bản có giấy phép bán được trên Steam, ghi ở 05 mục 1 và 8; chuyển khu crossfade mượt, lặp không khựng, âm lượng ngang Khu 1; import Streaming / Vorbis.
 ✅ *Kết quả:* Khu 2 `cyber city 2-b` (WC2), Khu 3 "Lost and Faltering" (Eric Matyas, CC-BY), menu "Observation", kết "Reunion" (Robot Meadows). Chỉ đổi dữ liệu (3 cue mới, 15 màn), không đổi code. Người làm nghe thử: ổn hết.

## M4 — Hoàn thiện

- [x] **4.1 Juice** — screen shake, particle tiếp đất, squash/stretch, hiệu ứng khi kết thúc lượt.
 *Xong khi:* Wren và tiếng vọng dài ra khi bật nhảy, bẹp xuống khi tiếp đất (chỉ phần hình, collider giữ nguyên); có bụi khi tiếp đất và khi bật nhảy (bụi tiếng vọng xanh lơ); màn hình rung nhẹ khi chết, khi tiếp đất từ rất cao và khi drone nổ gần; hết lượt có hiệu ứng "tua lại" bằng Shader Graph cùng chromatic aberration cũ; tiếng vọng lệch 0 px, GC 0 B, EditMode test xanh; Docs 01, 03, 04, 05, 07, 08.
 ✅ *Kết quả:* `CharacterSquash`, `CharacterDust`, `CharacterLandShake`, `EnemyShake`, `RunEndFx` thêm `_RewindAmount`. Particle System bụi và Shader Graph `sg_RunRewind` người làm tự dựng (học Particle System, Shader Graph) theo hướng dẫn từng module / từng node. Rung tiếp đất đo theo độ cao rơi (≥ 6 ô) vì tốc độ rơi đạt max chỉ sau ~2 ô; sửa lỗi `NullReferenceException` do đọc motor trong `OnEnable` (thứ tự chạy). Desync / GC / test báo đúng hết, không gửi dòng log.
- [x] **4.1b Cảnh quay xem trước màn** (người làm đề xuất 15/11/2026) — trước lượt đầu của một màn, camera lướt qua toàn bộ bản đồ (cổng ra, kẻ địch, bệ, cửa) rồi quay về chỗ Wren, để người chơi hình dung đường đi; bấm phím bất kỳ để bỏ qua (người làm nhắc lại 16/11/2026). Cách làm chốt khi bắt đầu task (gợi ý: một Cinemachine Camera đi theo đường do builder tạo từ sơ đồ, chỉ tự chạy lần đầu vào màn, xem lại bằng một phím).
 *Xong khi:* mọi màn có cảnh quay (màn nhỏ hơn 1 màn hình thì bỏ qua); lượt và bản ghi chỉ bắt đầu sau cảnh quay, nên tiếng vọng không lệch; bỏ qua được bằng phím; không phát lại sau khi đặt lại lượt; echo lệch 0 px, GC 0 B.
 ✅ *Kết quả:* không dùng đường do builder vẽ mà tự tính lúc load từ vật trong scene (cổng, nguồn / bộ nhận tín hiệu, kẻ địch), nên 20 màn có ngay. Camera mở ở cổng ra rồi bay ngược về Wren; dùng lại FollowCamera (đổi Follow sang `PreviewTarget`); thế giới đứng yên (time scale 0) trong lúc xem; bất kỳ phím nào bỏ qua; HUD hiện `PRESS ANY KEY TO SKIP`. Tự chạy mỗi lần vào màn, không có phím xem lại (lượt đang chạy). Phát hiện mọi scene màn có 2 `CinemachineBrain` (chép từ khuôn 1-2), thêm menu Remove Duplicate Camera Brains. Desync (có và không bỏ qua, trong 2-3), GC, test báo pass, không gửi dòng log.
- [x] **4.1c Cổng thoát cao hơn** (người làm góp ý 16/11/2026) — cổng `spr_exit` 16 × 32 thấp hơn Wren cả một cái đầu, nhìn nhỏ. Vẽ lại cổng cao khoảng 3 ô (48 px, rộng 24–32 px), chỉnh collider / `Gate Light`, dựng lại mọi màn bằng builder; kiểm tra sơ đồ nào có trần thấp ngay trên `X` (cần ≥ 3 ô trống).
 *Xong khi:* cổng cao hơn Wren rõ ràng ở cả 20 màn, không đè lên trần / khối, chạm cổng vẫn hoàn thành màn như cũ (đổi thành: bấm E trong cổng thì hoàn thành, tiếng vọng không mở / không dùng được cổng).
 ✅ *Kết quả:* cổng vẽ lại **28 × 56** (1.75 × 3.5 ô; 48 px chỉ cao hơn Wren 46 px có 2 px). Gốc cổng giữ chỗ cũ, hình / collider / đèn dời lên nên chỉ dựng lại Khu 2–3: 3-1 phòng cổng nâng lên 4 ô, 2-6 cổng dời 0.5 ô (`ExitOffsetX`). Builder tự kiểm tra 4 hàng trống quanh `X`. Trigger phủ cả lối cửa. Thêm theo yêu cầu người làm: **bấm E để vào cổng** (cửa cuốn tự mở khi Wren lại gần, chữ E, Wren đi vào giữa và mờ dần, cửa đóng; 3-F Wren ở ngoài), hình cổng trong `ExitGateStyleSO` để chương sau đổi được (cửa hang).
- [x] **4.2 Nhạc phân lớp theo số echo** ⭐ — không có stem nên mỗi tiếng vọng mở bộ lọc Lowpass và thêm tiếng dội (Echo) trên nhóm Music; `MusicLayersSO`.
- *Xong khi:* nhạc đổi mượt khi số tiếng vọng đổi (vào màn, hết lượt, Q, R, tiếng vọng biến mất); menu và đoạn kết không bị lọc; tiếng vọng không lệch; GC 0 B; EditMode test `MusicLayerTests`.
- [x] **4.3 Cài đặt** — âm lượng, toàn màn hình (đã có từ 2.13); thêm Screen Shake và VSync bật / tắt.
 *Xong khi:* trang Settings ở menu chính và menu tạm dừng có 6 dòng (Music, Sound, Fullscreen, Screen Shake, VSync, Back), W/S và chuột đi qua đủ; Screen Shake OFF thì chết / tiếp đất cao / drone nổ không rung, đổi trong menu tạm dừng có tác dụng ngay; VSync ON thì FPS bằng tần số màn hình, OFF thì tối đa 240 (thử trong Development build); cài đặt nhớ sau khi thoát; save cũ vẫn đọc được; tiếng vọng không lệch; GC 0 B; EditMode test `SettingsTests`.
 ✅ *Kết quả:* âm lượng và Fullscreen đã làm ở 2.13 nên 4.3 thêm 2 dòng (người làm chọn trên thẻ quyết định; không làm đổi phím). `ScreenShakeSetting` đặt `Gain` của Impulse Listener trên FollowCamera, nghe `EVT_SettingsChanged`; `GameSettings.ApplyVSync`; bảng F3 có FPS. Menu `Add Shake And VSync Settings` thêm dòng vào PauseMenu / MainMenu / LevelRig có sẵn (lần đầu lỗi: tìm nhầm ảnh nền tên `Back`, đã sửa). Thử bản build phát hiện Wren bị vẽ sau cổng thoát (cùng Order in Layer 0 từ 4.1c): cổng, cần gạt, bệ, nút đẩy ra sau (−3).
- [x] **4.4 Credits** — theo mục 8 của 05_Assets.
 *Xong khi:* màn hình chính có dòng CREDITS mở trang credits ghi đủ mọi nguồn ở 05_Assets mục 1 và 8 (CC-BY ghi đúng câu yêu cầu), đọc được trên 384 × 216, Esc / BACK quay về; sau THE END của 3-F credits tự mở; không ký tự lỗi trong bản build; EditMode test `CreditsTests`.
 ✅ *Kết quả:* chữ cuộn chậm (đứng 2 s, 14 px/s, lặp) trong panel 264 × 192; nội dung là dữ liệu `Data/UI/Credits`; sau THE END game về menu và mở credits trước, nhạc kết chạy tiếp (cờ `CreditsRequestSO`). Menu `Add Credits Screen` vá MainMenu và Level_3-F. `LICENSES.md` bổ sung 2 nguồn nhạc. Không có trong menu tạm dừng.
- [x] **4.4b Sao theo thời gian** (người làm đề xuất 16/11/2026; phần thưởng tách sang 4.4c, 4.4d) — giữ người chơi ở lại: mỗi màn chấm 0–3 sao theo **tổng thời gian giải** (từ lúc vào màn tới khi chạm cổng, cộng mọi lượt, kể cả lượt chết / R; không tính lúc tạm dừng, hộp thoại, nhật ký). Mỗi màn có 3 mốc thời gian trong `LevelDataSO` (3 sao ≤ mốc vàng, 2 sao ≤ mốc bạc, 1 sao ≤ mốc đồng, quá thì 0 sao nhưng vẫn qua màn). Bảng kết quả hiện sao + thời gian + kỷ lục; menu chọn màn hiện sao tốt nhất mỗi màn và tổng sao; lưu trong save. Mốc thời gian chỉnh ở 4.5 (đo lời giải của người làm × hệ số).
 *Xong khi:* mọi màn có 3 mốc, đồng hồ không lệch echo (chỉ đọc tick của `LevelManager`), sao lưu đúng và chỉ tăng, bảng kết quả / menu chọn màn hiện sao, EditMode test cho hàm chấm sao.
 ✅ *Kết quả:* đồng hồ đếm tick từ lượt 1 tới khi bấm E (`LevelManager.SolveTime`, F3 có dòng `Solve`), Replay đếm lại từ 0; save version 3 giữ riêng ít echo / nhanh nhất / nhiều sao, chỉ tốt lên. Bảng kết quả: 3 sao sáng chậm (0.7 s, cách 0.65 s), nảy to rồi co, tiếng "ting" cao dần; dòng TIME và STAR TIMES. Menu chọn màn: sao thay chữ CLEAR, `BEST TIME`, `STARS`, tổng `y/60 STARS`. Thêm theo góp ý khi thử: **thanh sao trên HUD** (góc trên phải, đồng hồ đếm lên từ 0:00, thanh vơi liên tục tới 1.7 × mốc đồng, 3 vạch có sao tắt khi bị vượt). Mốc tạm theo tỉ lệ 1 : 2 : 3.4 (vd. 1-2: 30 / 60 / 100 s). 8 test `StarRatingTests`.
- [x] **4.4c Token và tủ đồ (bộ màu)** (người làm đề xuất 23/11/2026) — mỗi sao *mới* đạt được cho 1 token (tối đa 60); mua đồ trừ token nhưng không mất sao của màn. Màn **WARDROBE** ở menu chính (dưới LEVELS): nhóm COLOURS / HEAD / NECK, Wren chạy tại chỗ mặc thử món đang chọn, BUY (giá 3–15 token) / EQUIP, mỗi nhóm mặc 1 món; Wren và tiếng vọng mặc đồ đã chọn khi chơi. Bộ màu đầu tiên: khoảng 6, tô lại 17 khung hình của Wren bằng công cụ Editor (như Iris). Đồ gắn với **id nhân vật** để Chương 2 thêm nhân vật chọn được như trang phục. Lưu trong save.
 *Xong khi:* token tính đúng (không cộng lại khi chơi lại cùng số sao), mua / mặc lưu được, Wren và echo mang bộ màu trong màn, tiếng vọng không lệch, GC 0 B, EditMode test cho ví token và mua đồ.
 ✅ *Kết quả:* token = tổng sao tốt nhất − token đã tiêu (không lưu, nên không bao giờ cộng trùng; save v4). 7 bộ màu COURIER (gốc) / EMBER 3 / MINT 4 / NEON 4 / SKY 5 / MOSS 6 / SHADOW 10 token, tô sẵn bằng menu **Build Colour Sets** (17 khung mỗi bộ + Animator Override Controller); `CharacterOutfit` trên Wren và Echo đổi controller một lần khi tạo. Dòng **WARDROBE** dưới LEVELS: token, danh sách, Wren chạy tại chỗ mặc thử, Enter mua rồi mặc, lưu ngay. Nhóm HEAD / NECK tự hiện khi 4.4d thêm món. 16 test `WardrobeTests`.
- [x] **4.4d Phụ kiện** — 6–8 phụ kiện (mũ, ăng-ten, tai nghe, khăn, kính…) vẽ sprite nhỏ, gắn lên đầu / cổ Wren theo vị trí công cụ Editor tự dò ở từng khung hình; bán trong WARDROBE (nhóm HEAD / NECK).
 *Xong khi:* phụ kiện bám đúng đầu / cổ ở mọi animation (idle, run, jump, fall, hurt), lật theo hướng, echo cũng mang; thêm phụ kiện mới chỉ cần sprite + dữ liệu.
 ✅ *Kết quả:* 8 món (HEAD: BEANIE 2, CAP 3, ANTENNA 3, HEADPHONES 4, HALO 5; NECK: SCARF 2, BANDANA 3, LED COLLAR 4 = 26 token). Menu **Build Accessories** dò đầu ở 17 khung bằng mẫu đầu idle-2 × 4 góc xoay (khung lộn ngược của jump cũng đúng), ghi `AccessoryAnchors_Wren` (sửa tay được, Locked), thêm rig `Visual/Accessories/Socket` vào prefab Wren và Echo. `CharacterOutfit` dời Socket khi đổi khung, lật bằng scale −1, chép màu / alpha của Wren; echo tan biến thì phụ kiện tan theo. WARDROBE có nhóm HEAD / NECK, xem trước đội thử, Enter tháo món đang đeo. Thêm món chỉ cần PNG + asset. 11 test `AccessoryTests`.
- [x] **4.5 Cân bằng** — par, maxEchoes, thời gian lượt, mốc sao thật (07 #24).
- *Xong khi:* mọi màn có mốc sao đo từ lời giải thật (hoặc ước lượng có ghi rõ), par / maxEchoes / thời gian lượt soát lại theo log chơi thử, lỗi bố cục tìm thấy khi chơi đã sửa, ghi vào 06 / 07.
- ✅ *Kết quả:* log chơi thử ghi thêm thời gian giải và số sao; cửa sổ **Balance Table** (một bảng 20 màn, sửa thẳng, số liệu từ log, nút Stars); menu **Sync Ground Tiles With Blueprint** sửa ô đất màn đã dựng. Người làm chơi gọn 1-1 → 3-5, mốc sao = lời giải gọn × 1.25 / × 2 / max(× 3.4, + 120 s) (bảng ở 06). Sửa: 3-6 trần chặn lối vào hầm (chưa ai qua được), 3-5 thêm bậc lên fragment, 3-2 par 2 → 3 (par 2 không làm được), 3-3 par 3 → 2. 2-4 có mẹo né drone qua với 0 tiếng vọng, giữ lại. Thời gian lượt giữ nguyên. Phần **chơi thử với người ngoài** chuyển sang 5.1.
- [ ] **4.6 Sửa lỗi và hiệu năng** — Profiler, kiểm tra cấp phát bộ nhớ trong FixedUpdate.
- [ ] **4.7 Gizmo quỹ đạo echo** ⭐

## M5 — Nộp

- [x] **5.1 Build Windows** — bản **Release** `v0.9.0` (`Builds/Release_v0.9.0`, file đăng `EchoesOfVesper_v0.9.0_Windows.zip`), icon game, hình kín màn hình (Stretch Fill).
- ✅ *Kết quả:* người làm qua được 3-6 và 3-7 (đóng tồn đọng #25); thử bằng save trống (NEW GAME, CONTINUE, cài đặt nhớ sau khi mở lại), `Player.log` sạch (chỉ `Curl error 7`), zip giải nén ra chạy được. **Không** làm bản Development và buổi chơi thử có log CSV như kế hoạch cũ: người làm cho rằng người chơi ít gửi lại log, nên lấy góp ý từ cộng đồng sau khi đăng. Chưa thử trên máy khác: người chơi đầu tiên tải về là lần thử đó. Đăng itch.io, cộng đồng, LinkedIn là việc riêng sau 5.1.
- [ ] **5.2 Video demo và ảnh chụp** — nhấn mạnh cơ chế echo và kiến trúc.
- [ ] **5.3 Báo cáo và slide** — sơ đồ kiến trúc, bảng design pattern, sơ đồ assembly, ví dụ code Command.
- [ ] **5.4 README và release** — README trên GitHub, tag `v1.0`.

## M6 — Chương 2 (sau khi Chương 1 phát hành)

Chương 1 = 20 màn hiện có (Khu 1–3, kết ở 3-F), làm trọn M3 → M5 (bản `v1.0`) trước. Chương 2 là thế giới mới (gói miễn phí **Warped: Super Grotto Escape** của Ansimuz, CC0), kẻ địch mới, cùng cơ chế tiếng vọng; khoảng 5 màn đầu, mở sau khi qua 3-F, phát hành như bản cập nhật. Thay cho task 3.8b "khu thử thách" cũ (bỏ 16/11/2026). Thứ tự và số màn chốt khi bắt đầu M6.

- [ ] **6.1 Gói asset và vùng mới** — tải gói, kiểm tra giấy phép, ghi 05; builder thêm vùng mới (tile, nền, ánh sáng, Volume) + scene thử.
- [ ] **6.2 Kẻ địch Chương 2** — 1–2 loại mới từ gói (vd. cua), theo luật kẻ địch ở 01 mục 7 và 06.
- [ ] **6.3 Cốt truyện Chương 2** — lý do câu chuyện tiếp sau 19:48 mà không đổi ý nghĩa kết Chương 1 (02); thoại, Memory Fragment nếu có.
- [ ] **6.4 Thiết kế màn Chương 2** — khoảng 5 màn, chơi thử, trang trí; `LevelCatalog` và menu chọn màn chia theo chương.
- [ ] **6.5 Nhạc, kiểm tra và phát hành bản cập nhật**

Chương sau (3, 4 …) thêm mốc M7, M8 … theo cùng mẫu, chọn gói asset khi tới (ngân sách vài USD).

