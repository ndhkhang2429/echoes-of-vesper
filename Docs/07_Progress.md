# 07 — Tiến độ và nhật ký quyết định

> Cập nhật sau mỗi buổi làm việc lớn. Đây là file thay đổi thường xuyên nhất.
> Lần cập nhật gần nhất: 30/11/2026 (huỷ các chương sau)

---

## 1. Thông tin đồ án

| Mục | Nội dung |
|---|---|
| Hạn nộp | Tự làm nên không có hạn |
| Yêu cầu bắt buộc | Game phải đủ ổn để publish lên steam |
| Hình thức nộp | [CẦN BỔ SUNG] (build, source, video demo...) |
| Thời gian làm mỗi tuần (ước tính) | Làm khi nào rảnh, có thể >= 10 tiếng |

## 2. Trạng thái hiện tại

**Giai đoạn:** Nộp (M5); M4 còn 4.6, 4.7

**Đã xong**
- Chốt ý tưởng: Echoes of Vesper, 2D puzzle platformer
- Chốt asset: Warped City + Warped City 2 (CC0, miễn phí)
- Chốt công nghệ: Unity 6.3 LTS, URP 2D
- Chốt ngôn ngữ trong game: tiếng Anh; tên game tạm: Echoes of Vesper
- Soạn bản nháp tài liệu 01–07
- Tạo project Unity 6.3 LTS (Universal 2D): cấu trúc thư mục, 4 asmdef, Cinemachine, Active Input Handling = Input System
- Git + LFS, repo GitHub private `echoes-of-vesper`, nhánh `main`
- Task 0.1–0.4 (asset, preset, Pixel Perfect) và 1.1 Event Channel, 1.2 Input, 1.3 Command, 1.4 CharacterMotor, 1.5 PlayerController, 1.6 Ghi lại, 1.7 Phát lại, 1.8 Debug overlay, 1.9 Vòng đời lượt, 1.10 EchoManager, 1.11 Tín hiệu cơ bản, 1.12 Nguy hiểm và cái chết, 1.13 Kiểm tra desync và chốt luật
- Kiểm tra Mốc 1: màn 1-2 "First Echo" graybox chơi trọn vẹn (25/10/2026)
- Task 2.1 Animation nhân vật (26/10/2026)
- Task 2.2 Tilemap Khu 1 (26/10/2026)
- Task 2.3 Camera (27/10/2026)
- Task 2.4 Hình ảnh echo (27/10/2026)
- Task 2.5 Ánh sáng và hậu kỳ (27/10/2026)
- Task 2.6 Giải đố Khu 1 còn lại (29/10/2026)
- Task 2.7 Gizmo tín hiệu (29/10/2026)
- Task 2.8 Boot và chuyển cảnh (29/10/2026)
- Task 2.9 Âm thanh (29/10/2026)
- Task 2.10 HUD (30/10/2026)
- Task 2.11 Terminal và hội thoại (30/10/2026)
- Task 2.12 Memory Fragments (30/10/2026)
- Task 2.13 Save và menu (30/10/2026)
- Task 2.14 Màn hình kết quả (31/10/2026)
- Task 2.15 Thiết kế màn 1-1 đến 1-5 (31/10/2026)
- Task 2.16 Chơi thử Khu 1 (06/11/2026)
- Task 2.17 Thế giới sống Khu 1 (07/11/2026)
- Kiểm tra Mốc 2: bản build Windows Release Khu 1 chơi trọn vẹn từ menu đến 1-5 (07/11/2026)
- Task 3.1 MovingPlatform và LaserBarrier (07/11/2026)
- Task 3.2 Kẻ địch tuần tra: Drone, Cop (07/11/2026)
- Task 3.3 Tháp canh và Egg turret (08/11/2026)
- Task 3.3b Patrol Cruiser (10/11/2026)
- Task 3.4 Tilemap Khu 2 (10/11/2026)
- Task 3.5 Thiết kế màn 2-1 đến 2-7 (13/11/2026)
- Task 3.6 Phong cách Khu 3 (14/11/2026)
- Task 3.7 Thiết kế màn 3-1 đến 3-5 (14/11/2026)
- Task 3.7b Màn khó 3-6 và 3-7 (15/11/2026)
- Task 3.8 Màn kết 3-F và đoạn kết (16/11/2026): Chương 1 chơi được từ đầu tới THE END
- Task 3.9 Viết toàn bộ text (17/11/2026): nhật ký cuộn đủ 19 trang, đọc duyệt toàn bộ text, 4 graffiti mới
- Task 3.10 Nhạc còn lại (17/11/2026): Khu 2, Khu 3, menu và đoạn kết có nhạc riêng
- Task 4.1 Juice (19/11/2026): co giãn, bụi, rung tiếp đất / drone nổ, hiệu ứng tua lại khi hết lượt
- Task 4.1b Cảnh quay xem trước màn (20/11/2026): camera lướt từ cổng ra về Wren trước lượt 1, bỏ qua bằng phím bất kỳ
- Task 4.1c Cổng thoát cao hơn (23/11/2026): cổng 28 × 56 px, cao hơn Wren ở cả 20 màn; cổng tự mở khi Wren lại gần, bấm E thì Wren đi vào
- Task 4.2 Nhạc phân lớp theo số echo ⭐ (23/11/2026): nhạc đục khi đi một mình, mở dần và có tiếng dội theo số tiếng vọng đang hiện
- Task 4.3 Cài đặt (23/11/2026): thêm Screen Shake và VSync bật / tắt vào trang Settings (âm lượng, Fullscreen có từ 2.13)
- Task 4.4 Credits (23/11/2026): dòng CREDITS ở màn hình chính, chữ cuộn chậm ghi nguồn mọi asset; credits tự mở sau THE END
- Task 4.4b Sao theo thời gian (23/11/2026): mỗi màn 0–3 sao theo thời gian giải; thanh sao trên HUD, sao + tiếng "ting" ở bảng kết quả, sao và tổng sao ở menu chọn màn
- Task 4.4c Token và tủ đồ (24/11/2026): mỗi sao mới thành 1 token; màn WARDROBE ở menu chính mua và mặc 7 bộ màu của Wren, Wren và tiếng vọng mặc bộ đã chọn trong màn
- Task 4.5 Cân bằng (28/11/2026): mốc sao thật cho 20 màn, cửa sổ Balance Table, sửa 3-6 / 3-5, par 3-2 và 3-3
- Task 4.4d Phụ kiện (25/11/2026): 8 phụ kiện HEAD / NECK bán trong WARDROBE, bám đầu / cổ ở mọi động tác, lật theo hướng, tiếng vọng cũng đeo
- Task 5.1 Build Windows (28/11/2026): bản Release `v0.9.0` (đủ 20 màn) để đăng cộng đồng / itch.io, icon game, hình kín màn hình mọi độ phân giải; người làm qua được 3-6 và 3-7

**Đang làm**
Bản `v0.9.0` (game đầy đủ, 20 màn) sẵn sàng đăng; game kết thúc ở phạm vi này, không làm chương sau (30/11/2026). Kế tiếp: đăng itch.io / cộng đồng / LinkedIn (việc riêng), rồi sửa theo góp ý; M4 còn 4.6 Sửa lỗi và hiệu năng, 4.7 ⭐; M5 còn 5.2 video, 5.3 báo cáo, 5.4 README và `v1.0`.

**Tiếp theo** (danh sách đầy đủ theo thứ tự ở 08_Roadmap.md)
1. Đăng bản `v0.9.0`, gom góp ý người chơi; 4.6 sửa lỗi và hiệu năng (gộp lỗi người chơi báo), 4.7 gizmo quỹ đạo ⭐; 5.2–5.4 rồi phát hành `v1.0`, mốc cuối của đồ án.

## 3. Các mốc

Ngày cụ thể **[CẦN BỔ SUNG]** sau khi biết hạn nộp. Tỉ lệ gợi ý theo tổng thời gian.

| Mốc | Nội dung | Tỉ lệ thời gian | Trạng thái |
|---|---|---|---|
| M0 — Chuẩn bị | Tài liệu, project, asset, Git | 5% | Xong |
| M1 — Prototype | Graybox: di chuyển, ghi/phát lại, FIFO, reset màn, bệ áp lực + cửa. Kiểm tra desync | 15% | Xong |
| M2 — Vertical slice | Khu 1 hoàn chỉnh (5 màn) với art, ánh sáng, âm thanh, UI cơ bản, save | 30% | Xong (07/11/2026) |
| M3 — Nội dung | Khu 2 và Khu 3, kẻ địch (tháp canh, drone, cop, egg turret, Patrol Cruiser), toàn bộ cốt truyện | 30% | ✅ Xong (17/11/2026) |
| M4 — Hoàn thiện | Juice, cân bằng độ khó, sửa lỗi, menu đầy đủ, credits | 15% | Đang làm (4.1 xong 19/11/2026, 4.1b xong 20/11/2026, 4.1c xong 23/11/2026, 4.2, 4.3 và 4.4 xong 23/11/2026) |
| M5 — Nộp | Build, video demo, báo cáo, slide | 5% | Đang làm (5.1 xong 28/11/2026: bản Release `v0.9.0`) |

**Quy tắc cắt giảm:** nếu chậm hơn kế hoạch sau M2, cắt theo thứ tự: màn 2-4 → màn 3-2 → nhạc phân lớp → Patrol Cruiser → egg turret. Không cắt màn kết.

## 4. Definition of Done

Một tính năng chỉ được coi là xong khi:
- [ ] Chạy đúng trong một màn test, không lỗi hay cảnh báo trong Console
- [ ] Thông số cấu hình qua ScriptableObject, không hardcode
- [ ] Đúng quy ước trong 04_Conventions.md (namespace, đặt tên, thư mục)
- [ ] Có phản hồi hình ảnh hoặc âm thanh (với tính năng người chơi thấy được)
- [ ] Hoạt động đúng khi đặt lại màn (reset) và khi có tiếng vọng
- [ ] Đã commit với message rõ ràng

## 5. Nhật ký quyết định

Ghi theo định dạng: ngày — quyết định — lý do.

| Ngày | Quyết định | Lý do |
|---|---|---|
| 30/11/2026 | **Không làm thêm chương; game kết thúc ở 20 màn (kết 3-F).** Huỷ M6 (Chương 2, gói Warped: Super Grotto Escape) và M7, M8 …; bỏ cả khu thử thách. Thay các quyết định "game chia chương" (16/11/2026) và "Chương 2 tách thành M6" (16/11/2026). Text công khai (itch.io) không ghi "Chapter 1"; trong game không có chữ "Chapter" (chỉ comment code ở `ExitGateStyleSO`, `WardrobeCatalogSO`, giữ nguyên vì vô hại) | Người làm quyết: không đủ asset để làm thế giới mới tốt; kết thúc game như phạm vi và deadline ban đầu |
| 28/11/2026 | **5.1 chỉ build bản Release**, không làm bản Development và buổi chơi thử có log CSV; đăng cho cộng đồng chơi thử, sửa theo góp ý | Người làm quyết: người chơi ngoài ít khi gửi lại file log. Bản Release giống bản người chơi nhận (không overlay F3, không `PlaytestLog`) |
| 28/11/2026 | Bản đăng là **`0.9.0`** (Player Settings → Version), không phải `1.0`; tag `v1.0` vẫn để cho 5.4 | Claude chọn: đây là bản đầu cho người lạ chơi, sẽ còn sửa theo góp ý; `1.0` cho bản đã qua góp ý, có README / video |
| 28/11/2026 | Làm 5.1 **trước** 4.6 / 4.7 | Người làm coi Chương 1 đã xong và muốn đăng ngay; lỗi người chơi báo gộp vào 4.6 |
| 28/11/2026 | Trước khi đăng, người làm tự qua **3-6 và 3-7** trong bản build (theo lời giải par ở 06) | Hai màn chưa ai qua kể từ khi dựng; kẹt ngay trước màn kết là lỗi người chơi thấy rõ nhất. Đã qua, đóng tồn đọng #25 |
| 28/11/2026 | **Icon game** `tex_app_icon` (Player Settings → Default Icon): đồng hồ neon 19:48, Wren chạy cỡ lớn, 2 tiếng vọng phía sau, ghép từ asset có sẵn | Người làm thấy mẫu đầu (Wren đứng + 1 tiếng vọng) đơn giản quá; chọn mẫu B (đồng hồ) trong 2 mẫu vì gắn cốt truyện, nhìn nhỏ vẫn nhận ra |
| 28/11/2026 | **Pixel Perfect Crop Frame: Windowbox → Stretch Fill**; `PixelCanvasScaler` thêm `Fill Screen` (mặc định bật) phóng UI cùng hệ số số lẻ | Màn 27 inch 2560 × 1440 của người làm chỉ phóng ×6 (2304 × 1296) nên có viền đen quanh hình; giờ ×6.67 kín màn hình, laptop 1366 × 768 cũng hết viền dày. Đổi lại pixel to nhỏ lệch nhau 1 điểm ảnh ở hệ số lẻ, RetroAA làm mềm; 1920 × 1080 vẫn đúng ×5. Quay lại kiểu cũ: Crop Frame Windowbox + tắt Fill Screen |
| 28/11/2026 | Xoá thư mục `*_BurstDebugInformation_DoNotShip` trước khi nén bản build | Chỉ để gỡ lỗi Burst, Unity ghi rõ không gửi cho người chơi |
| 28/11/2026 | **Luật mốc sao (4.5):** vàng = lời giải gọn nhanh nhất × 1.25 (gọn = các lượt từ lần R cuối), bạc = 2 × vàng, đồng = 3.4 × vàng nhưng **ít nhất vàng + 120 s**, làm tròn lên 5 s | Claude quyết. Vàng chừa chỗ cho một lỗi nhỏ của người đã biết lời giải; đo từ lần R cuối vì đồng hồ sao cộng cả các lần thử trước đó. Sàn + 120 s để người mới phải nghĩ vẫn có 1 sao ở màn ngắn (3.4 × 20 s chỉ hơn 1 phút) |
| 28/11/2026 | Mốc sao đo từ **lượt chơi gọn của người làm** 25/11/2026 (1-1 → 3-5); 3-6, 3-7 ước lượng 100 s (125 / 250 / 425), 3-F từ log cũ 111.6 s; 2-4 theo lời giải par 30 s | Người làm thấy hai màn cuối quá dài để chơi lại; buổi chơi thử 5.1 sẽ chỉnh lại |
| 28/11/2026 | **3-2 par 2 → 3**; **3-3 par 3 → 2** | 3-2: tiếng vọng trên đầu một tiếng vọng chỉ với tới 6.4 ô < tường 8 ô, lời giải par 2 không làm được (save cũ chưa từng qua 3-2). 3-3: người làm qua với 2 tiếng vọng, par = số ít nhất đã biết |
| 28/11/2026 | **2-4: giữ mẹo né drone** (đứng thang, né đúng lúc drone lao, drone đâm tường; qua với 0 tiếng vọng); par vẫn 1 | Người làm tìm ra khi chơi; cần kỹ năng và căn thời gian, là phần thưởng cho người chơi giỏi; lời giải mồi nhử vẫn là cách dễ |
| 28/11/2026 | **3-6:** trần sau cửa A lùi về cột 27 (cột 28–29 trống); **3-5:** bậc cao 3 ô ở cột 49–50 trước kệ fragment | 3-6: trần thấp 5 ô sát bậc 3 ô làm Wren (2.875 ô) cụng đầu, không vào được hầm, màn không qua được. 3-5: đi lời giải par thì hết tiếng vọng làm bậc lên kệ cao 6 ô, trứng vẫn canh fragment |
| 28/11/2026 | Sửa ô đất màn đã dựng bằng menu mới **Sync Ground Tiles With Blueprint**, không chạy lại Build Tower Levels | Builder chép lại scene khuôn, mất cổng 4.1c, đoạn kết 3.8, graffiti 3.9 |
| 28/11/2026 | **Chơi thử với người ngoài chuyển từ 4.5 sang 5.1** (thử bản build trên máy khác) | Claude đề xuất: 5.1 vốn phải chạy bản build trên máy khác, gộp lại thì một buổi vừa kiểm tra máy lạ vừa có số liệu người mới; 4.5 chốt bằng số liệu người làm |
| 28/11/2026 | Thời gian lượt (60 / 120 / 90 s) và max echo **giữ nguyên** | Lượt dài nhất của người làm ở mọi màn còn cách giới hạn xa; không màn nào hết giờ |
| 24/11/2026 | **Token = tổng sao tốt nhất − token đã tiêu**, không lưu số token; save **version 4** thêm `Wardrobe` (`SpentTokens`, `OwnedItemIds`, `Equipped` theo nhân vật + nhóm) | Sao tốt nhất chỉ tăng nên mỗi sao trả đúng một lần, chơi lại không thể cộng trùng; save cũ có sẵn sao thì có token ngay, không cần chuyển đổi; tiêu token không đụng tới sao của màn |
| 24/11/2026 | **7 bộ màu** COURIER (gốc, miễn phí), EMBER 3, MINT 4, NEON 4, SKY 5, MOSS 6, SHADOW 10 (tổng 32 / 60 token); chỉ đổi 7 màu (áo ×2, tóc ×2, quần / tất, viền giày, mắt kính) | Claude chọn theo quy tắc "làm gì tốt nhất cho game"; giữ da / viền / kính để Wren vẫn là Wren; 28 token còn lại cho phụ kiện 4.4d nên đủ 60 sao thì mua được hết. Người làm xem ảnh xem trước và thử trong màn |
| 24/11/2026 | **Bộ màu tô sẵn trong Editor + Animator Override Controller** (`ColourSetBuilder`, chép `.meta` của khung gốc), `CharacterOutfit` đổi controller một lần trong `Awake` trên Wren và Echo; không dùng shader đổi màu | Không tốn gì mỗi frame, GC 0 B, không chạm motor / tick nên không lệch echo; người làm muốn tự làm Shader Graph nên không giao shader làm sẵn; thêm bộ mới chỉ cần asset + chạy menu |
| 24/11/2026 | Tiếng vọng mặc **cùng bộ màu** với Wren nhưng vẫn qua `sg_EchoGlitch` (nhuộm xanh lơ), nên chỉ khác độ sáng tối | Echo phải luôn dễ nhận ra là echo; đúng ý "echo cũng mặc" trong 08 |
| 25/11/2026 | **Phụ kiện = sprite nhỏ trong "không gian đầu" + vị trí đầu dò sẵn mỗi khung** (`HeadFinder`: mẫu đầu idle-2 gồm màu tóc + kính, thử mọi vị trí × 4 góc 90°; lưu `AccessoryAnchors_Wren`, sửa tay + Locked được); runtime một Socket dời / xoay khi khung đổi, lật cả cụm bằng scale x −1 | Claude chọn: một sprite vừa cả 17 khung và 7 bộ màu, không vẽ lại từng khung; khung nhảy lộn ngược cần xoay theo đầu (dò ra 270° và 180°); xoay đúng 90° không vỡ pixel; chỉ là hình, không chạm motor / tick nên không lệch echo, không cấp phát mỗi frame |
| 25/11/2026 | **8 phụ kiện**: HEAD BEANIE 2, CAP 3, ANTENNA 3, HEADPHONES 4, HALO 5; NECK SCARF 2, BANDANA 3, LED COLLAR 4 (26 token; tổng tủ đồ 58 / 60) | Claude chọn theo quy tắc "làm gì tốt nhất cho game", hợp phong cách cyberpunk; giá rẻ hơn bộ màu vì nhỏ; 60 sao mua được hết. Người làm xem ảnh xem trước rồi thử trong màn |
| 25/11/2026 | Phụ kiện **tháo được** (Enter trên món đang đeo), bộ màu thì không; phụ kiện chép màu / alpha / material của Wren nên echo cũng xanh lơ; bóng tan biến của echo mang phụ kiện | Đội mũ phải là lựa chọn; một bộ màu luôn phải có; echo phải giống Wren và vẫn dễ nhận ra; mũ không được "rơi" trước khi echo tan |
| 24/11/2026 | **WARDROBE:** dòng dưới LEVELS (NEW GAME, LEVELS dời lên 1 dòng), mặc thử ngay món đang chọn kể cả chưa mua, Enter mua rồi mặc luôn, tiếng mua = `Cue_StarGet3`; nhóm HEAD / NECK chỉ hiện khi catalog có món (4.4d), không có tab trống | Thử trước khi mua giúp chọn dễ; danh sách menu chính 8 dòng vẫn không chạm dòng gợi ý; dùng lại tiếng "ting" nối sao với phần thưởng |
| 23/11/2026 | **4.4b đồng hồ giải màn đếm tick** trong `LevelManager` (từ `BeginRun` đầu tiên tới `CompleteLevel`), không cộng thời gian khung hình; Replay từ bảng kết quả đưa về 0, R giữa màn thì không | Tạm dừng / thoại / nhật ký / cảnh xem trước đặt time scale 0 nên tự bị loại; chính xác, không phụ thuộc FPS, không đụng echo. Replay là lần thử mới, R là một phần của lần giải |
| 23/11/2026 | **Save version 3:** `LevelRecord` thêm `BestTime`, `BestStars`; ít echo / nhanh nhất / nhiều sao giữ **riêng**, chỉ tốt lên; màn qua trước 4.4b có 0 sao, chưa có thời gian (không tính là "NEW BEST" lần đầu) | Người chơi có thể giải ít echo nhưng chậm, hoặc nhanh nhưng nhiều echo; không bắt chọn một. `JsonUtility` để 0 cho ô thiếu nên không cần chuyển đổi |
| 23/11/2026 | **Tỉ lệ mốc sao vàng : bạc : đồng = 1 : 2 : 3.4**; mốc tạm = mốc vàng theo par (1-2: 30 / 60 / 100 s), mốc thật ở 4.5 (đo lời giải người làm → vàng, còn lại theo tỉ lệ) | Người làm thấy mốc cũ (1 : 1.6 : 2.5) dễ quá và vẽ tỉ lệ mong muốn `|-----------*------*----*----|` |
| 23/11/2026 | **Thanh sao trên HUD** (góc trên phải, mọi màn): đồng hồ đếm lên từ `0:00`, thanh vơi liên tục tới **1.7 × mốc đồng** (phần trái là vùng 0 sao), 3 vạch có sao vàng, vượt vạch thì sao nhấp nháy rồi tắt + tiếng bíp; màu thanh vàng / bạc / đồng / xám | Người làm muốn canh được số sao trong lúc chơi (kiểu thanh thời gian game Pikachu, màu cơ bản, không cầu vồng). Bản đầu đếm ngược từng đoạn và cạn đúng mốc đồng: người làm hiểu nhầm là luôn được ít nhất 1 sao, nên đổi |
| 23/11/2026 | **Bảng kết quả:** sao sáng **chậm** (chờ 0.7 s, cách 0.65 s), nảy gấp 2 rồi co lại, tiếng "ting" chuông tự tổng hợp cao dần (Mi6 / Son#6 / Si6) có tiếng trầm bên dưới | Người làm thấy bản đầu (0.3 s, không tiếng) nhanh và nhẹ quá, muốn có "độ nặng" kích thích người chơi |
| 23/11/2026 | **Phần thưởng sao = token + tủ đồ:** mỗi sao mới = 1 token, mua bộ màu và phụ kiện trong màn WARDROBE; **không** vẽ lại trang phục (17 khung hình mỗi bộ). Tách thành **4.4c** (token, tủ đồ, bộ màu) và **4.4d** (phụ kiện); thay cho gợi ý cũ (huy hiệu PAR, trang nhật ký phụ, thành tựu Steam) | Người làm muốn sao thành tiền để mua đồ trang trí, nhiều phụ kiện để chọn. Tô màu làm tự động được như Iris; phụ kiện vẽ sprite nhỏ, vị trí đầu do công cụ tự dò |
| 23/11/2026 | Đồ trong tủ gắn với **id nhân vật**; token dùng chung cả game. Ý tưởng cho M6: nhân vật mới chọn được như trang phục, mỗi nhân vật có bộ phụ kiện riêng (muốn sưu tầm hết). Nhân vật chính Chương 2 vẫn chốt ở 6.3 (Claude nghiêng về giữ Wren) | Người làm muốn Chương 2 có thể có nhân vật mới mà đồ đã mua không phí; làm Chương 1 xong trước |
| 23/11/2026 | **4.4 Credits:** chữ **cuộn chậm** kiểu credits phim (đứng 2 s, 14 px/s, lặp lại) trong panel ở màn hình chính, dòng CREDITS ngay trên QUIT; **không** có trong menu tạm dừng. Sau THE END game về MainMenu và mở credits trước (cờ `CreditsRequestSO`), nhạc kết Reunion chạy tiếp, đóng credits mới đổi sang nhạc menu | Người làm cho phép tự chọn ("làm gì tốt nhất cho game"). Cuộn tự động không cần thêm phím; credits sau đoạn kết là kết thúc quen thuộc của game hoàn chỉnh; menu tạm dừng đã đủ dòng |
| 23/11/2026 | Nội dung credits là **dữ liệu** (`Data/UI/Credits`, `CreditsSO`), không viết cứng trong code; tên người làm ghi "Hoang Khang" không dấu | Quy tắc dữ liệu nằm trong SO (03); thêm nguồn asset ở Chương 2 chỉ cần sửa Inspector. Font Tiny5 chỉ có ASCII |
| 23/11/2026 | Cờ "mở credits" giữa 2 scene là một ScriptableObject runtime dùng một lần (`Request()` / `Consume()`), không lưu vào save, không thêm tham số cho `ISceneService` | Không cần Singleton hay biến static; chỉ 2 bên dùng, cờ tự xoá khi đọc |
| 23/11/2026 | **4.3 Cài đặt:** roadmap ghi "âm lượng, toàn màn hình" nhưng đã làm ở 2.13, nên 4.3 thêm **Screen Shake** và **VSync** bật / tắt (mặc định bật); không làm đổi phím | Người làm chọn trên thẻ quyết định. Tắt rung là tuỳ chọn trợ năng cần sau 4.1; VSync chống xé hình. Đổi phím tốn 2–3 buổi trong khi game dùng ít phím |
| 23/11/2026 | Tắt rung bằng **`Gain` của `CinemachineImpulseListener`** (component `ScreenShakeSetting` trên FollowCamera), báo thay đổi qua event channel mới `EVT_SettingsChanged` | Một chỗ cho cả 3 nguồn rung (chết, tiếp đất, drone), không nguồn nào phải đọc cài đặt; event channel đúng quy tắc giao tiếp giữa hệ thống (UI → Gameplay) |
| 23/11/2026 | VSync tắt = `vSyncCount 0` + giới hạn **240 FPS**; không áp trong Editor | Logic chạy theo tick nên FPS chỉ đổi độ mượt; không giới hạn thì menu chạy hàng nghìn FPS làm nóng GPU. Đổi `QualitySettings` lúc Play trong Editor bị ghi vào ProjectSettings, nên chỉ thử trong Development build (bảng F3 thêm dòng FPS). Máy người làm: OFF = 240, ON = 1400–1500 vì NVIDIA Control Panel đặt Vertical sync **Off** (driver ghi đè `vSyncCount`); máy để mặc định "Use the 3D application setting" sẽ ra đúng tần số màn hình. Không thêm giới hạn khi ON vì Unity bỏ qua `targetFrameRate` khi `vSyncCount` > 0 |
| 23/11/2026 | Cổng thoát, cần gạt, bệ, nút hẹn giờ: Order in Layer **trừ 3** (cổng −3, chữ E giữ 20); quy tắc "không để hai sprite chồng nhau cùng Order" ghi ở 04 | Trong bản build Wren bị vẽ sau cổng (cùng Order 0, Unity tự chọn và Editor / build chọn khác); đồ vật giải đố ở sau tiếng vọng (−1) và Wren (0) như Terminal |
| 23/11/2026 | `SettingsData` thêm `ScreenShake`, `VSync` **không tăng Version** | `JsonUtility` chỉ ghi đè ô có trong file, save cũ thiếu ô thì giữ mặc định (có test) |
| 23/11/2026 | Hai dòng mới thêm bằng menu **nâng cấp** (`Add Shake And VSync Settings`), không dựng lại PauseMenu / MainMenu | Giữ màn CONTROLS và các tham chiếu gán tay, giống cách 2.16 thêm CONTROLS |
| 23/11/2026 | **4.2 Nhạc phân lớp:** các bản nhạc là bản trộn sẵn, không có stem, nên mỗi "lớp" là hiệu ứng trên nhóm Music: **Lowpass Simple** (đi một mình đục, càng nhiều tiếng vọng càng sáng) + **Echo** (tiếng dội, đúng nghĩa tiếng vọng). Bảng theo **số tiếng vọng tuyệt đối** 0 / 1 / 2 / 3+ (không chia theo `maxEchoes`), chỉ đếm tiếng vọng đang hiện (biến mất thì tụt lớp tới lượt sau); ngoài màn, sau khi qua cổng và đoạn kết không đổi | Claude quyết (người làm để "làm sao cho game tốt nhất"); không cần thêm asset, không phải tự làm nhạc khớp nhịp với bản của người khác. Đếm tuyệt đối nên "mỗi tiếng vọng thêm một lớp" giống nhau ở mọi màn |
| 23/11/2026 | Số nhạc phân lớp: cutoff **1200 / 3000 / 7000 / 22000 Hz**, vang **0 / 0.3 / 0.4 / 0.5**, trượt 0.8 s (unscaled, cutoff theo quãng tám). Mixer do người làm tự thêm và expose (`MusicCutoff`, `MusicEchoWet`) | Bộ số đầu (5500 Hz, vang 0.12) người làm nghe không ra khác biệt; bộ mạnh hơn nghe "ổn". Tự làm mixer để quen Audio Mixer |
| 20/11/2026 | **4.1b:** đường bay cảnh quay **tự tính lúc load** từ vật trong scene (`ExitGate`, `SignalSource`, `SignalReceiver`, `EnemyBrain`; không tính Memory Fragment), không do builder vẽ | 20 màn có ngay, dựng lại màn hay sửa tay vẫn đúng, không thêm dữ liệu từng màn. Fragment là thứ để tự tìm |
| 20/11/2026 | Cảnh quay **mở ở cổng ra rồi bay ngược về Wren** (giữ 1 s ở cổng, 0.5 s ở Wren, lướt 1.5–7 s) | Người chơi thấy đích trước; kết thúc đúng chỗ bắt đầu chơi nên không có cú camera nhảy về Wren. Claude quyết (người làm để "làm sao cho game tốt nhất") |
| 20/11/2026 | Dùng lại **FollowCamera** (đổi `Follow` sang Transform ẩn `PreviewTarget`), không thêm camera thứ hai | Giữ Confiner / Pixel Perfect / damping; không phải đổi Brain Default Blend 2 s mà đoạn kết 3-F đang dùng |
| 20/11/2026 | Trong lúc xem trước **thế giới đứng yên** (time scale 0; camera và Brain dùng unscaled time; nhạc vẫn chạy) | Kẻ địch không thể bắn Wren trong mấy giây chờ, nền không chạy; không có bước vật lý nên lượt 1 vẫn bắt đầu ở tick 0, echo không thể lệch. Người chơi thấy màn đúng trạng thái đầu lượt |
| 20/11/2026 | Cảnh quay **tự chạy mỗi lần tải màn** (menu, Next Level), không chạy lại khi R / chết / Replay; **không có phím xem lại**; bỏ qua bằng **bất kỳ phím, nút chuột, nút tay cầm** (`InputSystem.onAnyButtonPress` bọc trong `InputReaderSO`); HUD hiện `PRESS ANY KEY TO SKIP` | Xem lại giữa lượt phải dừng lượt, phức tạp hơn giá trị; bỏ qua chỉ một phím nên chạy lại mỗi lần vào màn không phiền. **Đề xuất** cho sau: dòng VIEW LEVEL trong menu tạm dừng (chạy cảnh quay lúc đang dừng) |
| 20/11/2026 | Xoá `CinemachineBrain` thừa trong mọi scene màn (menu Remove Duplicate Camera Brains) | Phát hiện ở 4.1b: scene khuôn 1-2 có Brain thêm ở scene cạnh Brain của prefab, builder chép sang mọi màn; ô Brain trỏ sai. `LevelPreview` cũng tự lấy Brain từ `Camera.main` và đặt cho mọi Brain trên camera |
| 23/11/2026 | **4.1c: cổng thoát 28 × 56 px** (1.75 × 3.5 ô), không phải 48 px như roadmap ghi | Thân Wren cao 46 px nên cổng 48 px chỉ cao hơn 2 px, nhìn không khác; 56 px cao hơn khoảng 1/5, giữ dáng 1:2 của cổng cũ; 3-2 chỉ có 4 hàng trống nên không lên 64 px |
| 23/11/2026 | Gốc `ExitGate` giữ ở chỗ cũ (1 ô trên sàn), dời hình / collider / đèn lên 0.75; trigger phủ cả lối cửa (1 × 3.5) | 20 scene không phải sửa vị trí, Khu 1 và màn mẫu 1-2 không phải dựng lại; nhảy vào phần trên của cổng cũng tính là chạm cổng, đúng với hình người chơi thấy |
| 23/11/2026 | **Bấm E để vào cổng** (người làm yêu cầu, gộp vào 4.1c): cổng tự mở khi Wren lại gần (không mở cho tiếng vọng), chữ E khi đứng trong cổng, bấm E thì qua màn; Wren tự đi vào giữa, mờ dần, cửa đóng, rồi mới tới thoại cuối / kết quả. 3-F: cửa mở nhưng Wren ở ngoài | Người làm muốn giống các game khác, nhìn sinh động hơn; lượt kết thúc đúng tick bấm E và đoạn đi vào chạy sau khi dừng ghi, nên luật echo không đổi; 3-F cần Wren cho đoạn kết |
| 23/11/2026 | Hình cổng tách thành **`ExitGateStyleSO`** (frame đóng → mở, thời gian, khoảng cách mở, có đưa Wren vào không); Chương 1 dùng `ExitGateStyle_Vesper` (cửa cuốn 5 frame) | Chương sau (vd. cửa hang ở Super Grotto Escape) chỉ cần asset mới, không sửa code |
| 23/11/2026 | 3-1: phòng cổng sau cửa D cao 3 → 4 ô; 2-6: cổng dời 0.5 ô (`ExitOffsetX`) vào giữa cửa E và tường; builder báo lỗi khi cổng đè lên ô không trống | Hai chỗ duy nhất cổng mới đè lên khối / cửa; kiểm tra tự động để màn sau (Chương 2) không mắc lại |
| 19/11/2026 | **4.1 Juice:** co giãn (`CharacterSquash`) và bụi (`CharacterDust`) dùng chung cho Wren và tiếng vọng; rung chỉ cho Wren tiếp đất và drone nổ, không cho tiếng vọng | Tiếng vọng có cùng phản hồi hình ảnh nên dễ đọc là "Wren cũ"; tiếng vọng tiếp đất mà rung thì mỗi lượt phát lại màn hình rung liên tục |
| 19/11/2026 | Rung tiếp đất đo theo **độ cao rơi** (≥ 6 ô, mạnh nhất ở 14 ô), không theo tốc độ rơi | Với `PlayerMovement` hiện tại, rơi ~2 ô đã đạt max 18 đơn vị/s, nên mọi cú nhảy chạm đất cùng tốc độ. Co giãn / bụi vẫn theo tốc độ (gần như lần nào cũng mức mạnh nhất), người làm thấy đẹp nên giữ |
| 19/11/2026 | Hiệu ứng hết lượt thêm **`sg_RunRewind`** (Fullscreen Shader Graph qua Full Screen Pass trên Renderer2D, trước hậu kỳ), điều khiển bằng biến toàn cục `_RewindAmount` từ `RunEndFx` | GDD 11 chỉ có chromatic aberration, nhìn như viền màu; cần cảm giác "thời gian cuộn lại". Biến toàn cục (Scope Global) nên không sửa material lúc chạy |
| 19/11/2026 | Particle System và Shader Graph của 4.1 **người làm tự dựng**, Claude giải thích từng module / node và soát ảnh chụp | Người làm muốn học Particle System và Shader Graph (17/11/2026) |
| 19/11/2026 | Bụi `Dust` đặt y −1.6 (thấp hơn chân 1 px) thay cho −1.4375 | Người làm thử, thấy đẹp hơn |
| 22/10/2026 | Chọn Echoes of Vesper thay vì Người Gác Đèn | Người Gác Đèn cần asset từ nhiều nguồn, khó đồng bộ; Echoes of Vesper có bộ kit hoàn chỉnh và cơ chế bản sao giảm nhu cầu asset |
| 22/10/2026 | Làm 2D pixel art, không làm 3D | Asset Warped City đồng bộ; asset nước 3D tìm được chỉ chạy Built-in pipeline |
| 22/10/2026 | Dùng bản miễn phí Warped City, chưa mua addon | Bản miễn phí đủ cho game giải đố |
| 22/10/2026 | Không trộn Kenney Pixel Platformer | Khác kích thước tile (18x18) và phong cách |
| 22/10/2026 | Unity 6.3 LTS, template Universal 2D | 6.0 LTS hết hỗ trợ tháng 10/2026; 6.3 LTS hỗ trợ đến 12/2027 |
| 22/10/2026 | Nhân vật chính là cô gái (Wren) thay vì robot | Khớp với nhân vật có sẵn trong asset |
| 22/10/2026 | Toàn bộ text trong game bằng tiếng Anh; đổi tên game, nhân vật, địa danh, tên màn sang tiếng Anh | Hợp với bối cảnh cyberpunk tương lai của asset; font pixel tiếng Anh dễ tìm |
| 23/10/2026 | Dùng asset Input Actions riêng `EchoInputActions` (map Gameplay) + Generate C# Class; xoá `InputSystem_Actions` mẫu, không dùng Project-wide Actions | Tránh 2 bộ action cùng bật; class sinh tự động giúp sai tên action báo lỗi lúc biên dịch |
| 23/10/2026 | Script dùng input phải gọi `InputReaderSO.EnableGameplayInput()` trong `OnEnable` | Project tắt Domain Reload nên `OnEnable` của SO không chạy lại khi bấm Play, action bị tắt |
| 24/10/2026 | `MoveCommand` làm tròn trục di chuyển về −1 / 0 / 1 (DeadZone 0.5); chỉ có 3 instance dùng lại; command không trạng thái dùng một `Instance` chung | Không cấp phát khi chơi, bản ghi gọn, giảm rủi ro lệch đồng bộ echo; đổi lại tay cầm không có "đi chậm" |
| 24/10/2026 | `CharacterMotor` tự áp trọng lực (Gravity Scale = 0), tính từ độ cao nhảy và thời gian lên đỉnh; nhả nhảy sớm thì tăng trọng lực (×3), rơi ×1.8 | Chỉnh nhảy theo đơn vị ô dễ hiểu; nhảy cao theo thời gian giữ phím mượt hơn cắt vận tốc |
| 24/10/2026 | Motor chạy `DefaultExecutionOrder(100)`; coyote time và jump buffer đếm theo tick | Command của tick nào áp dụng đúng tick đó, giảm rủi ro lệch đồng bộ echo |
| 24/10/2026 | Thông số di chuyển mặc định: chạy 7, nhảy 3.5 ô / 0.4s, coyote 0.1s, buffer 0.1s | Đã thử trong Sandbox, cảm giác mượt; chỉnh lại khi có art và level thật |
| 24/10/2026 | Nhân vật dùng Physics Material 2D `phy_NoFriction` (ma sát 0); sàn ở layer `Ground` | Không dính tường khi nhảy áp sát; motor chỉ coi layer Ground là đất |
| 24/10/2026 | `PlayerController`: event input chỉ bật cờ chờ; command chỉ phát trong `FixedUpdate` và chỉ khi input thay đổi; giữ đúng thứ tự nhấn/nhả nhảy trong cùng một tick | Mỗi command thuộc đúng một tick để ghi/phát lại không lệch; bản ghi gọn |
| 24/10/2026 | State pattern cho Wren: mỗi state (Idle / Run / Jump / Fall / Dead) là một class tự quyết định chuyển trạng thái, tạo một lần trong `Awake`; state suy ra từ vận tốc và `IsGrounded` của motor | Không có if-else lồng nhau, không cấp phát; rơi khỏi mép là Fall, chỉ cất cánh thật mới là Jump |
| 24/10/2026 | Dead bỏ qua input, dừng nhân vật bằng command (Stop + JumpRelease) và phát `EVT_PlayerDied` một lần | Việc dừng cũng nằm trong bản ghi; hồi sinh làm ở task 1.9 cùng `IResettable` |
| 24/10/2026 | Thêm `ICommandSource` (event `OnCommandIssued`); `PlayerController` implement, `CommandRecorder` tìm qua `GetComponent` trên cùng GameObject | Commands không phụ thuộc Player; dễ test, dễ đổi nguồn command |
| 24/10/2026 | `CommandRecorder` chạy `DefaultExecutionOrder(1000)`, tăng tick ở cuối bước vật lý; Tick N = motor dùng ở bước N; command từ va chạm nhận tick kế tiếp. `EchoController` phải chạy trước motor và dùng cùng quy ước | Command lúc chết được phát lại đúng bước motor xử lý, tránh echo lệch 1 tick |
| 24/10/2026 | `Recording` cấp phát sẵn một lần khi bắt đầu lượt, khoá khi `Finish`; `maxRunDuration` tạm để ở `RecordingTestDriver` (Sandbox) đến task 1.9 | Không cấp phát khi chơi; bản ghi của echo không bị sửa ngoài ý muốn |
| 24/10/2026 | Logic phát lại tách thành `RecordingPlayback` (class C# thường); `EchoController` (`DefaultExecutionOrder(50)`) chỉ gọi `Step()` mỗi FixedUpdate | Test được quy ước tick bằng EditMode; echo chạy trước motor như PlayerController |
| 24/10/2026 | Echo bắt đầu từ `MotorSnapshot` (vị trí, vận tốc, input đang giữ, coyote, jump buffer, hướng) chụp lúc bắt đầu lượt | Bản ghi chỉ lưu thay đổi input, nên echo phải có cùng trạng thái đầu; task 1.9 dùng lại cho `IResettable` |
| 24/10/2026 | Hết input thì echo phát Stop + JumpRelease và đứng yên (trượt giảm tốc tự nhiên), không đóng băng vật lý | Đúng GDD 4.4, vẫn rơi xuống nếu lượt kết thúc giữa không trung |
| 24/10/2026 | Thêm layer `Player` (7), `Echo` (8); tắt va chạm Echo×Echo và tạm tắt Echo×Player | GDD 4.5: echo không va chạm nhau; echo rắn với Wren để task 1.13 thử |
| 24/10/2026 | Debug overlay vẽ bằng IMGUI (`OnGUI`), đặt ở `UI/Diagnostics`, tự gỡ trong bản release; chữ chỉ dựng lại khi giá trị đổi | Không cần Canvas / TextMeshPro, chữ nét dù Pixel Perfect phóng to; chỉ là công cụ dev nên chấp nhận cấp phát nhỏ khi giá trị đổi |
| 24/10/2026 | Thêm action map `Dev` (F3 = `ToggleOverlay`) tách khỏi Gameplay; `InputReaderSO.EnableDevInput()` | Phím debug vẫn dùng được khi input gameplay bị khoá (Wren chết, menu); F3 không trùng phím tắt Editor |
| 24/10/2026 | `LevelManager` chạy đầu tiên mỗi bước vật lý (`DefaultExecutionOrder(-100)`); kết thúc lượt, reset và bắt đầu lượt mới cùng xảy ra ở ranh giới tick, trước Wren / echo / motor | Tick 0 của lượt mới trùng nhau cho Wren và echo; vị trí cuối lượt đọc đúng bước cuối đã mô phỏng (sửa lỗi #3) |
| 24/10/2026 | Chết: chờ 0.5 s (`_deathResetDelay` trên `LevelManager`, tối thiểu 1 tick) rồi mới reset, vẫn ghi trong lúc chờ; F và hết giờ reset ngay tick kế tiếp | Có thời gian cho hiệu ứng chết; command Stop lúc chết mang tick kế tiếp nên phải ghi được tick đó |
| 24/10/2026 | `ResetRegistry` là class C# thường, quét scene một lần lúc load (kể cả object tắt); không dùng đăng ký tay hay runtime set SO | Đối tượng chỉ cần implement `IResettable`; object bị tắt giữa lượt vẫn được reset; test được bằng EditMode |
| 24/10/2026 | Điểm xuất phát = vị trí đặt Wren trong scene (PlayerController implement `IResettable`), không có object spawn point riêng | Ít thao tác Editor; GDD không có checkpoint |
| 24/10/2026 | `LevelManager` tạm giữ một echo phát lại lượt gần nhất; `RecordingTestDriver` thay bằng `EchoDriftProbe` (Sandbox) | Đủ để kiểm tra vòng đời lượt; nhiều echo làm ở task 1.10 |
| 24/10/2026 | Q = xoá echo mới nhất **và bỏ lượt đang chơi**, bắt đầu lượt mới; Q khi chưa có echo không làm gì. R = xoá hết echo, bỏ lượt, đếm lại từ Run 1 (reset bằng `ResetRegistry`, không tải lại scene). Q / R dùng được cả lúc Wren đang chết (lượt chết không thành echo) | Lượt hiện tại được chơi khi echo đó còn tồn tại, giữ lại sẽ tạo echo đi lệch khó hiểu; Q thành "undo lần thử trước". Đã cập nhật GDD 4.3 |
| 24/10/2026 | `EchoManager` giữ slot dạng `List` (cũ nhất ở đầu, tối đa 4 nên `RemoveAt(0)` rẻ); mỗi slot lưu `MotorSnapshot` đầu lượt của chính lượt đó. `EchoFactory` bọc `UnityEngine.Pool.ObjectPool`, tạo sẵn `maxEchoes` echo lúc vào màn | Không `Instantiate` / `Destroy` khi đang chơi; echo cũ vẫn đúng nếu sau này các lượt bắt đầu từ trạng thái khác nhau |
| 24/10/2026 | Prefab Echo màu xanh lơ `78DCFF`, alpha 140 (tạm, trước khi có shader echo) | Phân biệt Wren và nhiều echo chồng lên nhau; khớp GDD phần hình ảnh (echo phát sáng xanh lơ)(thay bằng shader ở task 2.4)|
| 24/10/2026 | Tín hiệu: `SignalSource` / `SignalReceiver` là lớp trừu tượng, nối bằng tham chiếu serialize + C# event; bộ nhận tính lại ngay trong tick nguồn đổi. `ActivationLogicSO` là Strategy, mỗi luật một lớp con (AND / OR / TOGGLE), asset dùng chung không lưu dữ liệu | Không cần Event Channel toàn cục cho liên kết trong scene; đổi luật bằng kéo thả; test được bằng EditMode |
| 24/10/2026 | `PressurePlate` tự kiểm tra vùng trigger mỗi tick (`Collider2D.Overlap`, `DefaultExecutionOrder(-50)`), không đếm `OnTriggerEnter/Exit` | Reset dịch chuyển tức thời không có callback Exit nên bộ đếm dễ kẹt; cùng vị trí luôn cho cùng kết quả nên echo không lệch |
| 24/10/2026 | Mọi nguồn bắt đầu lượt ở trạng thái tắt; reset nguồn và bộ nhận không phát event. TOGGLE đổi trạng thái khi một nguồn bật lên, bắt đầu ở tắt | Trạng thái đầu lượt giống hệt nhau, không phụ thuộc thứ tự khôi phục |
| 24/10/2026 | Cửa graybox: mở = tắt collider (layer `Ground`) + làm mờ sprite; chưa có animation trượt | Đủ cho prototype; animation làm cùng art Khu 1 |
| 24/10/2026 | Chạm cổng thoát: `LevelManager` vào state `Completed` (chỉ từ Running), dừng ghi, lượt thắng không thành echo, Wren sang state `Finished`, echo vẫn phát lại, phát `EVT_LevelCompleted` (kiểu `LevelDataSO`). Tạm thời R chơi lại từ Completed | Đúng GDD 4.6; Wren chết trượt vào cổng không tính; màn hình kết quả làm ở M2 |
| 25/10/2026 | Nguy hiểm: layer `Hazard` (9) + vùng trigger có component `Hazard`. Nhân vật tự phát hiện bằng `HazardSensor` dùng chung (Wren và echo), hỏi `Collider2D.Overlap` mỗi tick ở `DefaultExecutionOrder(-60)`, không dùng `OnTriggerEnter2D` | Mỗi nhân vật một truy vấn thay vì mỗi gai một truy vấn (gai bằng Tilemap sau này không cần code thêm); tất định sau reset; chết trong `FixedUpdate` nên command Stop mang đúng tick |
| 25/10/2026 | Echo chạm nguy hiểm: ẩn GameObject đến hết lượt, giữ bản ghi, lượt sau hiện lại từ tick 0 (GDD 4.5). Echo của lượt chết tan biến đúng tick Wren chết | Echo tan biến thì không còn đè bệ; hiệu ứng tan biến làm cùng #5 |
| 25/10/2026 | Gai graybox: collider 0.75 × 0.75 so với sprite (dễ tính với người chơi); vực = vùng `Hazard` rộng dưới khe, không có sprite | Tránh chết oan khi chạm mép; vực vẽ ô đỏ trong Scene nhờ gizmo |
| 25/10/2026 | **Không dùng snapshot vị trí** để chống lệch echo (chốt câu hỏi mở GDD). Giữ `DesyncTestRunner` trong Sandbox làm bài test hồi quy | Phát lại 20 lần, so từng tick với đường đi gốc của Wren: lệch 0.000 px (lượt 621 tick có bệ + cửa, lượt chết vì gai, lượt đứng trên echo). Kéo echo về đường cũ trái GDD 4.4 |
| 25/10/2026 | **Echo rắn từ phía trên** (chốt câu hỏi mở GDD 4.5): bệ Kinematic `EchoPlatform` trên đầu echo (layer 10), Wren đáp được khi chân ở trên mặt bệ, xuyên qua từ hai bên và từ dưới; Wren không đẩy được echo; echo đang di chuyển chở Wren theo | Mở ra dạng câu đố "bậc thang" (màn 1-3) mà echo vẫn tất định; xuyên ngang để echo không chặn đường hay kẹp Wren |
| 25/10/2026 | Echo chỉ đứng lên echo **cũ hơn** nó, không đứng lên chính nó hay echo mới hơn | Đúng những echo đã có khi Wren chơi lượt đó, nên echo lặp lại chính xác cả khi Wren từng đứng trên echo khác. Echo cũ bị thay (FIFO) thì echo sau có thể đi lệch, đúng GDD 4.4 |
| 25/10/2026 | Prefab `LevelRig` chứa luôn Wren (prefab lồng) cùng LevelManager, EchoManager, DebugOverlay, Main Camera, Global Light 2D, ExitGate | Mọi tham chiếu giữa chúng nằm trong prefab; màn mới chỉ kéo LevelRig vào, gán LevelData, dời Wren và cổng thoát |
| 25/10/2026 | Địa hình graybox vẽ bằng Tilemap (`pal_GrayBox`, `tile_graybox_block`), `TilemapCollider2D` Merge + `CompositeCollider2D` Polygons, layer `Ground`. Lưới (Grid) luôn ở (0, 0) | Vẽ màn nhanh, collider liền một khối nên không vướng khe giữa các ô; cùng quy trình với Rule Tile ở task 2.2 |
| 25/10/2026 | `RunEndReason.DebugReplay` + `LevelManager.RequestDebugReplay()`: bỏ lượt, giữ nguyên echo (chỉ dùng cho công cụ dev) | Cần phát lại cùng echo nhiều lần để test desync |
| 26/10/2026 | Collider Wren và echo khớp thân sprite: 0.75 × 2.875 ô (trước là 1 × 1 graybox); giữ độ nhảy 3.5 ô. Wren trong scene đặt ở Y = mặt sàn + 1.4375 | Sprite Warped City cao ≈3 ô; collider 1 ô làm đầu xuyên trần và lọt khe 1 ô. Màn 1-2 vẫn chơi được (cửa cao 4 ô) |
| 26/10/2026 | Sprite Wren: Single, pivot ở giữa hai bàn chân (0.5211, 0); hình ở object con `Visual` dời xuống nửa collider | Lật hình không lệch, chân khớp đáy collider; đổi collider không phải import lại sprite |
| 26/10/2026 | Animation điều khiển bằng code theo motor (`CharacterAnimator`, `Animator.Play`, không transition), dùng chung cho Wren và echo; Hurt khi Wren ở state Dead; chạy/đứng tính theo vận tốc so với mặt đất | Echo không có `PlayerController`; pixel art đổi frame gọn; đứng yên trên echo đang chạy vẫn là Idle |
| 26/10/2026 | `RestoreSnapshot()` kiểm tra mặt đất ngay sau khi dịch chuyển (sửa #4) | Wren không còn ở Fall 1 tick sau reset; motor vẫn tính lại ở tick kế nên phát lại không đổi (desync test PASS) |
| 26/10/2026 | Bỏ `PlayerStateDebugView` khỏi `TestMotor` (Sandbox) | Animation đã thể hiện state; SpriteRenderer không còn ở gốc |
| 26/10/2026 | Mặt đất Khu 1 là Rule Tile `tile_undercity_ground`: ruột `tileset_2`, mặt trên `tileset_13` khi phía trên trống; collider Grid | Tileset Warped City không có bộ tile mặt đất; hai ô này nối liền và có viền sáng dễ đọc |
| 26/10/2026 | Mặt tiền nhà vẽ trên Tilemap `Decor` riêng, không collider | Trang trí không được ảnh hưởng va chạm và câu đố |
| 26/10/2026 | Chuyển graybox sang tile thật bằng `TileSwapWindow` (thay tile tại chỗ), không tô lại | Giữ nguyên bố cục và collider đã chơi thử |
| 26/10/2026 | `ParallaxLayer` cập nhật trong `beginCameraRendering`, làm tròn pixel; 2 lớp nền gần làm tối | Không trễ 1 khung so với Cinemachine, không rung; nền không lẫn với mặt đất |
| 27/10/2026 | Độ phân giải Pixel Perfect đổi 320 × 180 → 384 × 216 (chốt mục [CẦN QUYẾT ĐỊNH] của 03) | Wren 46 px chỉ còn 21 % chiều cao màn; thấy 24 × 13.5 tile để tính đường echo; vẫn ×5 ở 1080p, ×3 ở Steam Deck. 480 × 270 chỉ ×2 trên Deck (viền dày) và nền Warped City không đủ cao |
| 27/10/2026 | Camera: `FollowCamera` (Cinemachine) trong LevelRig, Confiner 2D theo object `CameraBounds` của từng scene (layer riêng, không va chạm); Lens đặt tay 6.75 | Biên khác nhau mỗi màn; lens sai làm Confiner ghim camera vào tâm |
| 27/10/2026 | `CameraRig`: cắt camera về Wren khi lượt bắt đầu, rung Impulse 0.2 s khi chết | Không trôi qua cả màn sau reset; rung khi chết theo GDD |
| 27/10/2026 | Level_1-2 thêm hành lang 12 ô bên trái (Wren xuất phát ở x = −19.5) và 2 hàng đất dưới; màn 33 × 14 tile | Phòng cũ 21 × 12 nhỏ hơn 1 màn hình ở 384 × 216; câu đố giữ nguyên |
| 27/10/2026 | Shader echo là Sprite **Unlit**, viền màu HDR | Echo là "ánh sáng": không bị 2D Light (task 2.5) làm tối; bloom làm viền toả sáng |
| 27/10/2026 | Logic shader echo trong `EchoSprite.hlsl` (Custom Function), graph chỉ nối property | Ít node nối tay, dễ đọc và diff trên Git |
| 27/10/2026 | Dissolve bằng noise hash theo từng pixel sprite, không dùng noise texture | Tan theo ô pixel hợp pixel art, không cần asset mới |
| 27/10/2026 | Echo vẫn ẩn ngay đúng tick; `EchoVanishEffect` cho một "bóng" chỉ để nhìn tan biến tại chỗ | Gameplay và bệ `EchoPlatform` không đổi, không thể gây desync (sửa #5) |
| 27/10/2026 | Chấp nhận 2D SRP Batcher bỏ qua `mat_EchoGlitch` (dùng `_MainTex_TexelSize`) | Viền và giật ngang cần kích thước pixel; tối đa 4 echo nên chỉ thêm vài draw call |
| 27/10/2026 | Hai Global Light 2D: `Global Light 2D` (Default + Foreground, 8C88B8, 0.55) và `Background Light 2D` (Background, trắng, 0.8) | Mỗi sorting layer chỉ nhận một Global Light; nhân vật và tile tối, lạnh như dưới lòng thành phố mà nền vẫn giữ màu đã chỉnh ở 2.2 |
| 27/10/2026 | Đèn neon của biển trên ảnh nền là con của lớp nền chứa biển, trong prefab `Background_Undercity`, chỉ chiếu `Background` | Biển là một phần của sprite parallax: đèn phải trôi cùng nền; mọi màn Khu 1 có sẵn đèn |
| 27/10/2026 | Bloom Threshold 1, không Tonemapping | Chỉ màu HDR (viền echo, chỗ đèn > 1) mới toả; tile thường không loá; giữ đúng màu pixel art |
| 27/10/2026 | Chromatic aberration khi hết lượt bằng Volume riêng `vol_RunEnd` (Priority 1, Weight 0) + `RunEndFx` | GDD 11; không sửa profile của màn bằng code nên Khu 2–3 đổi profile vẫn chạy |
| 27/10/2026 | `RunEndFx` đăng ký event ở `Awake` / `OnDestroy` (ngoại lệ quy ước OnEnable/OnDisable) | Component tự tắt giữa các lần loé để `Update` không tốn gì; OnDisable sẽ huỷ đăng ký |
| 27/10/2026 | Renderer2D Light Render Texture Scale 0.5 → 1 | Màn hình chỉ 384 × 216 nên rẻ; viền đèn khớp lưới pixel hơn |
| 28/10/2026 | Tương tác qua `IInteractable` + `CharacterInteractor` (trên Wren và Echo), motor chỉ phát `OnInteractPressed` | Motor không biết gì về giải đố; Player và Echo vẫn chỉ khác nguồn command; echo lặp E là gạt được |
| 28/10/2026 | Một lần E chỉ dùng vật gần nhất; layer mới `Interactable` = 12 | Hai cần gạt sát nhau không cùng đổi; lọc Overlap rẻ, không đụng ma trận va chạm |
| 28/10/2026 | Wren và echo cùng gạt một cần gạt trong một tick thì nó đảo hai lần | Hệ quả đúng của luật, tất định; không thêm luật đặc biệt |
| 28/10/2026 | Nút hẹn giờ: cửa sổ cố định từ lúc bấm (chạm thêm không cộng giờ), hết giờ phải rời ra rồi chạm lại | Câu đố căn thời điểm (1-5); echo đứng yên trên nút lúc hết input không giữ nút bật mãi |
| 28/10/2026 | Thời lượng nút đổi ra số tick nguyên ở `Awake`; luật trong `ButtonTimer` (C# thuần) | Tắt đúng cùng tick mọi lượt, không lệch echo; test được bằng EditMode |
| 29/10/2026 | Gizmo tín hiệu viết bằng `[DrawGizmo]` trong assembly Editor thay vì `OnDrawGizmos` trong `SignalReceiver` | Cần `Handles`/`Selection` (chỉ có trong UnityEditor); gameplay không phụ thuộc Editor, build không mang theo |
| 29/10/2026 | Đầu mũi tên đặt giữa đoạn nối, kích thước cố định trên màn hình; chỉ làm mờ đường khác khi đang chọn object thuộc mạng tín hiệu; Prefab Mode không vẽ | Đầu ở bộ nhận bị sprite cửa che; zoom xa vẫn đọc được; tránh báo lỗi giả trong prefab |
| 29/10/2026 | `ServiceLocator` tĩnh, khoá theo interface, tự xoá mỗi lần Play; dịch vụ là MonoBehaviour trên object `Services` (DontDestroyOnLoad) trong Boot | Không Singleton (03); test đăng ký được bản giả; domain reload tắt nên phải tự xoá static |
| 29/10/2026 | Play ở scene bất kỳ đi qua Boot bằng `playModeStartScene` + `SessionState`; hỏi lưu scene trước khi Play; có menu bật/tắt | Editor giống bản build (dịch vụ luôn có); Boot load scene từ đĩa nên thay đổi chưa lưu sẽ mất |
| 29/10/2026 | Trước MainMenu (2.13), Boot load thẳng `Level_1-2`; scene Sandbox bỏ khỏi Scene List (Editor vẫn load theo đường dẫn) | Chưa có menu; Sandbox không vào build (04) |
| 29/10/2026 | Lượt đầu chờ fade xong mới bắt đầu, input gameplay tắt trong lúc chờ | Thời gian lượt không bị trừ khi màn còn tối; Wren không đi trước tick 0 |
| 29/10/2026 | F5 (map Dev) tải lại scene, xử lý trong `DebugOverlay` | Thử chuyển cảnh và bắt lỗi khi vào lại màn (static, event chưa gỡ); tự gỡ trong bản release |
| 29/10/2026 | SFX tự tổng hợp bằng script (kiểu jsfxr, CC0), giao kèm cue qua `.unitypackage` | Không tải được Kenney từ môi trường làm việc; một "giọng" retro-cyber thống nhất; đổi tiếng sau chỉ cần thay clip trong cue |
| 29/10/2026 | `AudioService` là dịch vụ trong Boot: pool 24 nguồn, nhạc 2 nguồn crossfade, `PlayMusic` cùng cue thì không phát lại | Không cấp phát khi chơi; nhạc liền mạch qua F5 và các màn cùng khu |
| 29/10/2026 | Âm thanh 2D: pan theo vị trí trên màn hình, tắt dần ngoài màn hình | Định hướng được echo ở đâu; echo ở xa không làm rối |
| 29/10/2026 | Tiếng echo đi nhóm mixer `Echo` (con của SFX, -6 dB, lọc + vang) | Nghe ra đâu là Wren, đâu là bản ghi; núm SFX vẫn chỉnh được cả hai |
| 29/10/2026 | `AudioService` dùng `System.Random` riêng; motor chỉ thêm event để nghe (`OnJumped`, `OnLanded`) | Âm thanh không thể làm lệch echo |
| 29/10/2026 | Nhạc theo màn nằm trong `LevelDataSO.music` | LevelRig dùng chung cho mọi khu |
| 29/10/2026 | Mix mặc định: nhạc 0.35, bước chân 0.7, tiếp đất 0.9 | Nhạc gốc master to, át tiếng chân |
| 29/10/2026 | Menu cài đặt (2.13) có thanh Music / SFX dùng `IAudioService.SetVolume` (tham số đã expose sẵn) | Người chơi tự chỉnh nhạc nền và hiệu ứng |
| 29/10/2026 | Nhóm mixer `Music` hạ xuống −3.5 dB (chỉnh lúc kiểm tra 2.9) | Nhạc vẫn hơi to so với SFX khi nghe thật |
| 30/10/2026 | HUD theo MVP: `HudPresenter` nghe Event Channel + đọc `LevelManager` (chỉ đọc), `HudView` chỉ hiển thị; prefab `Hud` lồng trong LevelRig | Đổi giao diện không đụng logic; HUD không thể làm lệch echo; màn mới tự có HUD |
| 30/10/2026 | Canvas Screen Space - Overlay, phóng hệ số nguyên giống Pixel Perfect Camera (`PixelCanvasScaler`), UI trong khung 384 × 216 | Chữ không bị bloom / vignette / chromatic aberration; pixel HUD khớp pixel game và nằm trong windowbox |
| 30/10/2026 | Khi đủ echo, ô của echo cũ nhất nhấp nháy trong lượt | Người chơi biết trước lượt này sẽ thay echo nào (FIFO) mà không cần chữ |
| 30/10/2026 | Thanh thời gian đỏ + nhấp nháy ở 10 s cuối; đứng yên khi hoàn thành màn; tên màn chỉ hiện ở lượt đầu | Cảnh báo trước khi lượt tự hết; không làm phiền khi reset liên tục |
| 30/10/2026 | Font tiêu đề / HUD: Silkscreen (OFL), Font Asset raster sampling 8 | Font pixel lưới 8 px hợp 384 × 216, sắc nét ở mọi hệ số phóng; font hội thoại chọn ở 2.11 vì Silkscreen chỉ có chữ in hoa |
| 30/10/2026 | Sprite UI dùng PPU 100 (ngoại lệ của preset PPU 16) | 1 pixel sprite = 1 đơn vị Canvas |
| 30/10/2026 | Prefab HUD dựng bằng công cụ Editor `HudPrefabBuilder` thay vì tạo tay | ~20 object UI với anchor dễ sai; dựng lại được khi cần |
| 30/10/2026 | Debug overlay chuyển xuống góc dưới trái | Không che ô echo của HUD |
| 30/10/2026 | Hộp thoại mở thì cả màn tạm dừng: `LevelManager` nghe `EVT_DialogueToggled`, đặt `Time.timeScale = 0` và tắt input gameplay | Đọc không mất thời gian lượt; không có tick nào chạy nên bản ghi, đồng hồ và echo dừng cùng nhau, không thể lệch; menu tạm dừng (2.13) dùng chung |
| 30/10/2026 | Action map riêng `Dialogue` (`Advance`: E / Space / Enter), Gameplay tắt khi hộp mở; bật lại gameplay một frame sau khi đóng | Phím đọc tiếp không làm Wren nhảy hay mở lại terminal |
| 30/10/2026 | Terminal chỉ cho Wren đọc (lọc layer Player trong `Interact`) | Echo lặp E ở đúng tick đó nhưng không mở hộp thoại; vẫn tất định |
| 30/10/2026 | Font hội thoại Tiny5 (OFL), lưới 8 px như Silkscreen; tên người nói cũng dùng Tiny5 | Có chữ thường, sắc nét ở mọi hệ số phóng; ascender Silkscreen 8.24 px dễ lệch nửa pixel khi canh trên |
| 30/10/2026 | Chân dung ARC = `monitor-face` (4 frame), Wren không có chân dung | Có sẵn asset; mặt ARC "nói" khi chữ chạy |
| 30/10/2026 | Chữ chạy dừng sau dấu câu chỉ khi ở cuối từ (`19:47` không dừng), dấu — và … luôn dừng | Nhịp đọc tự nhiên; câu glitch của ARC có khoảng ngắt |
| 30/10/2026 | Đoạn mở đầu màn nằm trong `LevelDataSO.introDialogue`, phát bởi `LevelIntroDialogue` ở lượt đầu; đoạn cuối màn làm cùng 2.14 | Dữ liệu theo màn, LevelRig dùng chung; cuối màn gắn với màn hình kết quả |
| 30/10/2026 | Prefab DialogueBox và Terminal dựng bằng builder Editor; asset mẫu (event, speaker, thoại 1-2, cue) tạo sẵn | Giống HUD: tránh sai anchor / vị trí pixel, dựng lại được |
| 30/10/2026 | `JsonSaveService` làm ở task 2.12 (chỉ phần fragment); 2.13 thêm màn đã mở, kỷ lục, cài đặt (bạn chọn trên thẻ quyết định) | "Lưu lại đã nhặt" cần file lưu thật; không phải viết code tạm rồi bỏ |
| 30/10/2026 | Memory Fragment lưu **ngay khi nhặt**, không đợi qua màn (sửa GDD 9) | Thứ khám phá thêm; nhặt xong thoát màn mà mất là cảm giác tệ. Chỉ một lần ghi file nhỏ mỗi mảnh |
| 30/10/2026 | Ghi save an toàn: file tạm → `File.Replace`, giữ `save.json.bak`; file hỏng thì đọc backup, vẫn hỏng thì bắt đầu trống | Tắt máy / crash lúc lưu không mất tiến độ |
| 30/10/2026 | Layer `Pickup` (13) chỉ va chạm `Player`; fragment không reset theo lượt, không collider rắn | Echo không nhặt hộ; fragment không ảnh hưởng tick nên không thể làm lệch echo |
| 30/10/2026 | Nhật ký mở bằng J / Tab (RB), tạm dừng màn như hộp thoại, map phím riêng `Journal`; `LevelManager` đếm số lớp phủ đang mở | Đọc không mất thời gian lượt; W/S chọn trang không tới Wren; nhiều lớp phủ (sau này menu) không mở khoá nhau |
| 30/10/2026 | Fragment đã nhặt ở lần chơi trước hiện mờ (alpha 0.3), đứng yên, không nhặt lại | Người chơi biết chỗ đó đã nhặt |
| 30/10/2026 | Viết nháp 5 trang Khu 1 (FRG_01–05) theo dàn ý 02_Story 9; Level_1-2 đặt tạm FRG_02 ở (-12.5, 1.5) | Có nội dung thật để thử nhật ký; lời sửa ở 3.9, vị trí chọn lại ở 2.15 |
| 30/10/2026 | Prefab MemoryFragment và Journal dựng bằng builder Editor; sprite, SFX, cue, event, catalog tạo sẵn | Như HUD / hộp thoại: dựng lại được, không sai vị trí pixel |
| 30/10/2026 | Không lưu "màn đã mở": save chỉ lưu màn đã qua + ít echo nhất (`LevelRecords`); màn mở = màn đầu, màn trước đã qua, hoặc chính nó đã qua (`LevelProgress`) theo thứ tự `LevelCatalog` | Một nguồn sự thật; thêm màn 1-1 trước 1-2 ở 2.15 không khoá lại màn người chơi đã qua |
| 30/10/2026 | `SaveData` version 2 (`LevelRecords`, `Settings`); file v1 nhận cài đặt mặc định, giữ fragment | Save của 2.12 vẫn dùng được |
| 30/10/2026 | Kỷ lục ghi khi Wren chạm cổng (trong `LevelManager.CompleteLevel`), chỉ ghi file khi là lần đầu hoặc ít echo hơn | GDD 4.6 / 9; màn kết quả 2.14 đọc được ngay |
| 30/10/2026 | `SetVolume` tương đối với mức trong mixer (1 = mix gốc); thanh âm lượng 10 nấc; Sound chỉnh cả SFX và UI | Không ghi đè Music −3.5 dB (2.9); người chơi hiểu "Sound" là mọi thứ trừ nhạc |
| 30/10/2026 | Cài đặt áp ngay, ghi file khi đóng trang cài đặt; Fullscreen tắt = cửa sổ bội số nguyên của 384 × 216 (≤ 85% chiều cao màn hình) | Kéo chuột không ghi file mỗi nấc; hình pixel không méo, không viền |
| 30/10/2026 | Menu tạm dừng phát `EVT_PauseToggled`, `LevelManager` cộng vào bộ đếm lớp phủ; map phím `Menu` (`Back`) riêng; chọn / bấm dùng EventSystem + `InputSystemUIInputModule` (trong `Services` của Boot) | Tạm dừng không có tick nên echo không lệch; Esc vừa mở menu không đóng ngay; có chuột + tay cầm sẵn |
| 30/10/2026 | Menu chính: New Game / Continue, Levels, Journal, Settings, Quit; tạm dừng: Resume, Journal, Settings, Main Menu. Không có nút Restart (phím R); credits để M4 | GDD 10; 08 ghi credits ở M4 |
| 30/10/2026 | Component dòng menu tên `MenuRow` (không phải `MenuItem`) | `MenuItem` trùng attribute `UnityEditor.MenuItem`, builder không compile được |
| 30/10/2026 | Menu chính và menu tạm dừng dựng bằng builder (`MainMenuSceneBuilder`, `PauseMenuPrefabBuilder`); nền menu là 3 lớp Warped City dạng UI Tiled trượt ngang; 4 tiếng UI tự tổng hợp | Dựng lại được; không cần camera / Pixel Perfect cho menu |
| 31/10/2026 | Chạm cổng → chờ 1.2 s (echo vẫn chạy) → thoại cuối màn (`LevelDataSO.outroDialogue`, nếu có) → bảng kết quả | Kịp thấy Wren tới đích và tiếng hoàn thành; 02_Story 6 hẹn thoại cuối màn ở 2.14 |
| 31/10/2026 | Bảng kết quả **không tạm dừng** màn: echo vẫn phát lại sau lớp tối | GDD 4.6; màn đã xong nên không có rủi ro lệch |
| 31/10/2026 | State Completed tắt input gameplay (R, Esc, J, F, Q không làm gì); chơi lại bằng nút Replay → `LevelManager.RequestRestart()` (như R, không tải lại scene), gọi một frame sau khi bấm | Thay quyết định 24/10 "tạm thời R chơi lại từ Completed"; bấm R lúc bảng sắp hiện không reset màn dưới bảng; Space/Enter không làm Wren nhảy |
| 31/10/2026 | Bảng kết quả: Echoes used / par + nhãn Under / On / Over par, Best (+ `NEW BEST` chỉ khi phá kỷ lục cũ), Fragment (chỉ khi màn có); nút Next Level (ẩn ở màn cuối catalog), Replay, Main Menu. Không có nút Journal, số lượt hay thời gian | GDD 10; giữ đúng phạm vi |
| 31/10/2026 | Prefab Results dựng bằng `ResultsPrefabBuilder`, builder tự lồng vào LevelRig và gán LevelManager | Bớt thao tác tay, không quên gán reference |
| 31/10/2026 | **Tổng số màn 13–14 → 18**: Khu 1 giữ 5, Khu 2 lên 7, Khu 3 lên 5 + màn kết (6). Màn thêm dùng lại cơ chế có sẵn, không thêm cơ chế mới; thời lượng dự kiến 2–2.5 giờ | Người làm muốn độ khó trải dài và chơi lâu hơn; mỗi cơ chế Khu 2–3 có thêm màn kiểm tra trước màn ghép. Đổi số màn trong 01, 02 (mảnh 17), 06, 08 (3.5, 3.7) |
| 31/10/2026 | `maxEchoes` cho phép 0 (`LevelDataSO.UsesEchoes`): F bị bỏ qua, lượt không hết giờ, chết không tạo echo, HUD ẩn ô echo và thanh thời gian. Chỉ dùng cho 1-1 | 06 hẹn 1-1 có 0 echo; Echo Recorder chỉ được giới thiệu ở 1-2 |
| 31/10/2026 | Màn mới dựng bằng `LevelGrayboxBuilder` từ sơ đồ chữ (copy `Level_1-2` làm khuôn); trang trí sau khi chốt bố cục, không chạy lại builder nữa | Vẽ tay 4 màn × 700–900 ô dễ lệch một ô (Wren cao 2.875 ô); sửa bố cục chỉ cần sửa chữ rồi dựng lại |
| 31/10/2026 | 1-4 "Two Hands" thành màn **chồng 2 echo** (gờ 8 ô, cần gạt trước cửa A, bệ ở chân gờ giữ cửa B); 1-5 cửa D dời xa cửa C (còn khoảng 0.6 s dư trong cửa sổ 3 s) | Chơi thử thấy Khu 1 dễ; chồng echo có trong GDD 4.5 nhưng chưa màn nào dạy. 1-1 đến 1-3 giữ dễ vì là màn dạy luật |
| 31/10/2026 | Memory Fragment Khu 1 đặt ở chỗ phải dùng cơ chế khác đường chính (1-3: echo trên thùng; 1-5: echo trên nút) hoặc phải quay lại (1-1, 1-2, 1-4) | Thử thách phụ cho người chơi giỏi, không chặn người mới |
| 02/11/2026 | Trang trí 1-1, 1-3, 1-4, 1-5 (Decor, đèn neon, chữ 19:47) làm ở cuối 2.16, sau khi chốt bố cục theo chơi thử; trong lúc chơi thử vẫn sửa bố cục bằng `LevelGrayboxBuilder` | Trang trí chưa được làm ở 2.15; nếu trang trí trước thì mỗi lần sửa bố cục phải sửa tay hoặc mất trang trí. Trang trí một lần trên bố cục đã chốt |
| 03/11/2026 | Log chơi thử `PlaytestLog` ghi CSV mỗi màn, chỉ ở Editor / Development build | Biết chính xác chỗ chết, số lượt, F / Q / R thay vì chỉ nhớ; bản phát hành không ghi gì |
| 03/11/2026 | Dạy phím Q, R, di chuyển, Esc bằng dòng thoại ARC + dòng nhắc phím `F END RUN   Q UNDO ECHO   R RESTART` trên HUD (ẩn ở 1-1) | Người làm chọn (thẻ quyết định); thoại hợp cốt truyện, HUD nhắc lúc cần. Là tính năng nhỏ ngoài GDD, đã thêm vào GDD mục 10 |
| 06/11/2026 | **Đầu echo chỉ rắn khi echo đang đứng trên mặt đất** (`EchoPlatformRules._solidOnlyWhenGrounded`, áp cho cả Wren và echo) | Chơi thử: 1-4 qua với 1 echo (par 2) bằng cách nhảy tiếp từ đầu echo đang nhảy (với tới 9.9 ô > 2 echo chồng 9.25). Nâng gờ không sửa được; chồng echo đứng yên vẫn chạy. GDD 4.5 đã sửa |
| 06/11/2026 | 1-2 bỏ gai | Chơi thử: kẹt 6 phút, chết 20 lần ở gai, phần lớn ở lượt có echo. Màn dạy echo chỉ dạy một ý; gai đã dạy ở 1-1 |
| 06/11/2026 | Màn **Controls** (bảng 8 dòng phím) ở menu chính và menu tạm dừng, thêm bằng menu vá `Add Controls Screen` thay vì dựng lại prefab | Người chơi muốn bảng phím; vá prefab giữ override trong LevelRig (`_journal`) |
| 06/11/2026 | Dừng chơi thử ở **1 buổi** (1 người); "Xong khi" của 2.16 đổi thành 1 người | Người làm chọn (thẻ quyết định): buổi 1 đã chỉ ra đủ chỗ kẹt và nhận xét hình ảnh; chưa tìm được người chơi mới. Chơi thử với người ngoài dời sang 4.5 |
| 06/11/2026 | Vật giải đố và mặt đất có sprite pixel tự vẽ (con `Visual` + `PixelSpriteFit`, gắn bằng `Apply Puzzle Sprites`); Rule Tile mặt đất dùng `spr_ground_top` viền xanh lơ + `spr_ground_body` gạch; Global Light 0.55 → 0.7 | Chơi thử: tối, mặt đất lẫn nền, vật giải đố là khối vuông đơn điệu. Giữ collider và logic ở gốc nên câu đố và desync không đổi |
| 06/11/2026 | Kẻ địch **có tấn công** tuỳ loại (lao vào, bắn đạn); Wren vẫn không tấn công. Mọi kẻ địch chạy theo tick, nhịp cố định, reset mỗi lượt, nhắm mục tiêu gần nhất (Wren hoặc echo) | Người làm thấy chỉ giải đố thì nhàm. Giữ tất định để echo không lệch và giữ trụ cột "tư duy, không phản xạ". GDD mục 7 và 12 đã sửa |
| 06/11/2026 | Mỗi màn Khu 2–3 giới thiệu tối đa một thứ mới; bảng phân bổ kẻ địch ở 06 mục 2 (tháp canh 2-2, drone 2-4, cop 2-5, egg turret 3-2, Patrol Cruiser 3-3) | Người làm muốn mỗi màn khác nhau, không lặp như M1 |
| 06/11/2026 | Xe bay: `v-red`, `v-truck`, `v-yellow` chỉ bay ngang nền (task 2.17); `v-police` là kẻ địch Patrol Cruiser (bay theo làn, thả đạn theo nhịp) | Người làm để Claude quyết; một xe làm kẻ địch cho thế giới liền mạch, ba xe còn lại làm thành phố "còn sống" |
| 06/11/2026 | Thêm task **2.17 Thế giới sống Khu 1** trước Kiểm tra Mốc 2 | Bản demo Khu 1 bớt tĩnh; code nền (xe bay, neon nhấp nháy) dùng lại cho Khu 2–3 |
| 07/11/2026 | Xe bay dùng **Object Pool** 3 xe tạo sẵn trong `Awake`, lịch xuất hiện là lớp C# thuần `TrafficSchedule` với `System.Random` riêng | Không `Instantiate` lúc chơi, GC 0 B; không đụng `UnityEngine.Random` nên tiếng vọng không lệch; test được ở EditMode |
| 07/11/2026 | Xe bay trên sorting layer **Default**, order −27 (làn xa) và −23 (làn gần): trước toàn bộ lớp nền (layer Background), sau Decor (−20) và mặt đất (−10) | Xe không bao giờ che màn chơi nhưng vẫn bay trước dãy nhà nền |
| 07/11/2026 | **Follow 0.5** cho cả hai làn, **Near Scale 0.7** (người làm tự chỉnh trong `AmbientTraffic_Undercity`) | Follow 0.9 / 0.8 làm xe như tăng tốc hoặc đứng im so với mặt tiền Decor khi camera chạy; thử 1 rồi 0, người làm chọn 0.5 sau khi chơi thử. Độ cao xe 0.35–0.9 màn hình, hai xe liền nhau cách ít nhất 0.15 |
| 07/11/2026 | Biển neon: prefab `NeonSign_*` (11 loại) dùng sprite động có sẵn của Warped City, vật liệu **Unlit**, order −9, đèn `Glow` cùng màu; nhấp nháy bằng `FlickerPattern` (sáng 2–9 s, chớp 1–4 cái 0.04–0.12 s, tối còn 30 %) | Biển luôn sáng rực giữa màn tối, chớp như bóng neon sắp hỏng, mỗi biển một nhịp; order −9 nằm sau mọi vật giải đố, Wren và tiếng vọng |
| 07/11/2026 | Đèn giao thông: cắt cột `trafic-light.png` (13 ô) còn 4 ô, tách bảng đèn thành mặt nạ trắng `spr_traffic_panel` để tô xanh 5 s → vàng 1.2 s → đỏ 5 s | Sprite gốc chỉ có một bảng đỏ và cao hơn màn chơi |
| 07/11/2026 | Code bật / tắt `Light2D` qua kiểu `Behaviour` | Assembly Gameplay không tham chiếu URP 2D Runtime; tránh thêm phụ thuộc |
| 07/11/2026 | Biển và đèn giao thông **đặt tay** trong object `Props` của từng màn, toạ độ bội số 1/16 do Claude tính từ bản đồ thật (06 mục 3) | Chỗ đặt phụ thuộc mặt tiền Decor người làm tự vẽ; toạ độ 1/16 cho mép biển chạm đúng trần hoặc tường |
| 07/11/2026 | Player Settings: Company Name `Hoang Khang`, Product Name `Echoes of Vesper`, Version `0.2.0`, Fullscreen Window 1920×1080, bật Resizable Window | Tên thật cho file .exe và thư mục save; viết không dấu để đường dẫn `AppData/LocalLow/Hoang Khang/Echoes of Vesper` an toàn. Đổi Company Name làm save cũ (cả Editor) bị bỏ, chấp nhận vì chưa phát hành |
| 07/11/2026 | Bản demo Mốc 2 là bản **Release** (không Development) ở `Builds/M2_Demo`, scripting backend Mono | Giống bản người chơi nhận: debug overlay, phím F3 / F5 và `PlaytestLog` tự tắt; Mono build nhanh, không cần cài C++ |
| 07/11/2026 | Nền di động: `MovingPlatform` kế thừa `SignalReceiver` và cài `IMovingGround`, Rigidbody2D Kinematic trên layer `Ground`; vị trí do lớp C# thuần `PlatformPath` tính theo bước cố định mỗi tick; execution order −40 | Dùng lại hệ tín hiệu (AND / OR / TOGGLE, gizmo, âm thanh) và cơ chế chở người của đầu echo (1.13), không phải sửa motor; bước cố định và không đọc thời gian nên echo đứng trên nền lệch 0 px (đã đo); −40 = sau nguồn tín hiệu, trước motor |
| 07/11/2026 | Hai kiểu nền: `LoopWhileOn` (chạy qua lại khi có tín hiệu, mất tín hiệu thì đứng yên) và `GoToEndWhileOn` (có tín hiệu thì tới cuối, mất thì về đầu, đổi giữa đường thì quay đầu tại chỗ) + tuỳ chọn `Always On` | Đủ cho các câu đố đã lên ở 06 (2-1 giữ bệ đi thang máy, 3-3 nền nối tiếp, 2-7 nền chạy theo nhịp) mà không thêm kiểu khác |
| 07/11/2026 | Thêm hook `SignalReceiver.OnRunStart()` (gọi trước `ApplyState` khi Capture / Restore) | Nền cần về điểm đầu mỗi lượt; hook giữ `IResettable` của lớp cha, cửa và laser không đổi gì |
| 07/11/2026 | Tốc độ, điểm dừng, thời gian chờ của nền và Invert của laser là field serialize trên từng object trong scene, không phải ScriptableObject | Đây là dữ liệu bố cục của từng màn (như vị trí cửa, thời gian nút hẹn giờ), mỗi nền một giá trị; không có giá trị dùng chung để gom vào SO |
| 07/11/2026 | Rào laser: gốc prefab là vùng `Hazard` (trigger 4 px + component `Hazard`), tắt laser = tắt collider; tuỳ chọn `Invert`; prefab dọc và ngang riêng (không xoay) | `HazardSensor` có sẵn xử lý chết / tan biến theo tick, không cần code mới cho Wren / echo; `PixelSpriteFit` không hỗ trợ xoay |
| 07/11/2026 | Laser vẽ bằng sprite tự vẽ (tia Unlit nhấp nháy + đầu phát 9-slice) + Light 2D đỏ (bản sao `NeonLight`), thay cho LineRenderer ghi ở 05 | Cùng cách với các vật giải đố khác (`Visual` + `PixelSpriteFit`), pixel vuông đúng lưới; không cần thêm Freeform light |
| 07/11/2026 | Nền di động và laser tạm dùng tiếng bật / tắt của cửa (`SignalAudio`) | Có phản hồi âm thanh ngay (Definition of Done); tiếng riêng có thể làm ở 4.1 Juice |
| 07/11/2026 | Kẻ địch: lớp cha `EnemyBrain` (máy trạng thái theo tick, order −65, `IResettable`) với hitbox trigger trên layer `Hazard`; lớp con chỉ điền hook (Template Method) | `HazardSensor` có sẵn xử lý chết / tan biến nên không sửa Wren hay echo; −65 = sau reset, trước cảm biến, nên kẻ địch và cảm biến nhìn cùng trạng thái; 3.3 / 3.3b chỉ viết phần riêng |
| 07/11/2026 | `TargetSelector`: ứng viên theo thứ tự cố định (Wren, rồi echo cũ trước), chỉ ứng viên gần hơn hẳn mới thay; tầm nhìn bằng một linecast trên layer Ground | Bằng khoảng cách luôn ra cùng kết quả nên phát lại tất định; cửa đóng và nền di động chắn tầm nhìn, dùng được trong câu đố |
| 07/11/2026 | **Drone nổ khi chạm** Wren, echo hoặc tường (tuỳ chọn `Explodes On Contact` trong `Enemy_Drone`, mặc định bật); báo trước bằng nháy đỏ 0.5 s rồi lao thẳng tới chỗ mục tiêu lúc đó | Claude quyết (người làm để "tuỳ bạn"): echo đi trước "tiêu" drone là mồi nhử rõ ràng nhất cho 2-4; lao thẳng có báo trước giữ trụ cột "tư duy, không phản xạ" |
| 07/11/2026 | Drone dùng 1 frame (`drone-1`) lật theo hướng bay + nhấp nhô hình 2 px (chỉ hình, hitbox đứng yên), thay 4 frame xoay gốc | Người làm thấy drone tự xoay khó hiểu, muốn nhấp nhô như tàu lượn và quay mặt theo hướng bay |
| 07/11/2026 | **Cop**: đi tuần giữa hai đầu, thấy mục tiêu cùng tầng (lệch ≤ 1 ô) phía trước 8 ô / sau lưng 1.5 ô thì ngắm 0.5 s, bắn 1 viên, nghỉ 0.8 s; chạm cop chết; cop không chết, không trọng lực | Nhịp cố định đọc được; "cùng tầng" cho cách né bằng độ cao; sau lưng 1.5 ô để echo "dụ cop quay đầu" (06) |
| 07/11/2026 | Đạn cop: pool 4 viên tạo lúc load, không có `FixedUpdate` riêng (cop bước đạn theo thứ tự pool); trúng nhân vật thì giữ 1 tick rồi mất, nên echo chắn được đạn | Không `Instantiate` khi chơi (GC 0 B); thứ tự cố định không phụ thuộc thứ tự Unity gọi script; giữ 1 tick để `HazardSensor` của mục tiêu kịp thấy |
| 07/11/2026 | Thông số kẻ địch nằm trong SO dùng chung (`Enemy_Drone`, `Enemy_Cop`); tuyến bay / hai đầu tuần tra / hướng đầu là field trên từng con trong scene | Mọi drone (cop) cùng luật nên gom vào SO; tuyến là dữ liệu bố cục từng màn (như điểm dừng của nền) |
| 07/11/2026 | Rời Ready thì `ResetLevel()` (đặt lại mọi `IResettable` ngay trước tick 0 của lượt 1) | Sửa lỗi tiềm ẩn 3.1: trong lúc màn hiện dần, nền Always On (nay thêm kẻ địch) chạy trước nên lượt 1 khác các lượt sau, echo lượt 1 có thể lệch |
| 07/11/2026 | `SignalReceiver` bỏ qua Capture / Restore khi object bị tắt sẵn trong scene (chưa `Awake`) | Lỗi gặp ở 3.2: tắt `MovingPlatform` trong Sandbox làm `LevelManager.Start` ném lỗi và dừng lưu trạng thái mọi thứ sau nó (Cop báo NullReferenceException mỗi tick). `ResetRegistry` gom cả object tắt nên mỗi `IResettable` phải tự chịu được |
| 07/11/2026 | 3 SFX kẻ địch tự tổng hợp (`sfx_enemy_alert_01`, `_shoot_01`, `_explode_01`) | Có phản hồi âm thanh ngay (Definition of Done); có thể thay ở 4.1 / 3.10 |
| 07/11/2026 | Dòng `Curl error 7 … cloud.unity3d.com` trong `Player.log` được bỏ qua | Đó là dịch vụ Unity Cloud (Analytics / Diagnostics) không kết nối được, không ảnh hưởng game; xem lại ở 5.1 (tắt trong Project Settings → Services nếu muốn log sạch) |
| 08/11/2026 | Tháp canh bắn theo **nhịp cố định đếm bằng tick** (`TurretRhythm`), không nhìn mục tiêu; chu kỳ và thời điểm phát đầu là field trên từng tháp, báo trước 0.4 s bằng nháy đỏ + tiếng ù (state Charge, không bíp như drone / cop) | Đúng GDD 7 "chu kỳ cố định": người chơi đếm nhịp được; không phụ thuộc Wren / echo nên mọi lượt gặp đúng các viên giống nhau; so le tháp là dữ liệu bố cục từng màn |
| 08/11/2026 | Tách pool đạn của Cop thành `ProjectilePool` (C# thuần) dùng chung cho cop, tháp canh, egg turret | Ba loại kẻ địch bắn, viết một lần; vẫn tạo lúc load và bước theo thứ tự pool (GC 0 B, không lệch). Hành vi cop không đổi (đã thử lại) |
| 08/11/2026 | Egg turret: Aim 0.6 s bám mục tiêu gần nhất, rồi **khoá hướng** và bắn loạt 3 viên theo đường đó (không ngắm lại từng viên); tầm nhìn 8 ô mọi hướng, đo từ lỗ nòng | Claude quyết: có cảnh báo và chạy là né được, giữ trụ cột "tư duy, không phản xạ"; tiếng vọng gần hơn kéo hướng ngắm (mồi nhử 3-2) |
| 08/11/2026 | Đạn egg turret dùng lại `EnemyBullet` (viên `enemy-shoot` tròn); đạn tháp canh là prefab mới `TurretShot` (vệt `shot`), `EnemyProjectile` thêm `Sprite Faces Left` | Viên tròn bay chéo không cần xoay hình; vệt `shot` nhìn sang phải nên cần lật ngược lại |
| 08/11/2026 | Tháp canh dùng 1 frame `turret-5` (đầu nhìn trái) lật theo hướng; egg turret mở vỏ một lần khi ngắm (`EnemyAnimator` thêm `Alert Frames Play Once`) | 6 frame turret là cảnh đầu quay một vòng, giống drone thì dễ rối; vỏ mở rồi giữ nguyên cho thấy rõ lúc nó sắp bắn |
| 08/11/2026 | 2 SFX tháp canh tự tổng hợp (`sfx_turret_charge_01`, `sfx_turret_shoot_01`); egg turret dùng lại tiếng bíp và tiếng súng của cop | Nghe là phân biệt được tháp canh với cop; có thể thay ở 4.1 / 3.10 |
| 10/11/2026 | Patrol Cruiser bay theo **làn cố định đếm bằng tick** (`PatrolLane`, C# thuần) và dùng lại `TurretRhythm`; đến nhịp **chỉ thả khi có người ngay bên dưới** (lệch ≤ 1 ô), báo trước 0.4 s cũng chỉ khi có người bên dưới | Claude quyết: đường bay và nhịp không phụ thuộc mục tiêu nên mọi lượt gặp đúng chiếc xe y hệt (echo không lệch, người chơi học được); không rải bom vô nghĩa, luật đọc được: "đừng đứng dưới xe lúc nhịp tới" |
| 10/11/2026 | Xe `v-police` **vẽ lại nửa cỡ** (82 × 30, ~5 ô) thay vì dùng bản gốc 163 × 60 (~10 ô); không thu nhỏ bằng Scale trong Unity | Người làm thấy xe quá to so với bom và màn. Scale làm pixel to nhỏ lẫn lộn; vẽ lại giữ đúng cỡ pixel của Wren (quy tắc mới ở 04) |
| 10/11/2026 | Bom Patrol Cruiser tự vẽ (`spr_cruiser_bomb`, 12 × 16 px, hitbox bán kính 5 px) thay cho viên `enemy-shoot`; nổ bằng `enemy-explosion` nửa cỡ; prefab riêng `CruiserBomb` | Người làm thấy bom quá nhỏ; viên tròn nhỏ không giống "thả bom", bom có cánh, đầu chĩa xuống đọc rõ hướng rơi |
| 10/11/2026 | Đất Khu 2 là **sprite tự cắt nửa ô** từ phiến mái, giàn thép và đá của tileset WC2 (`spr_skyline_ground`), vẽ bằng **tile tự viết** `LayeredGroundTile` thay cho Rule Tile | Claude quyết: tileset WC2 không có đất có viền; phiến mái 3 hàng cắt nửa ô thì mặt mái nằm đúng chỗ Wren đứng. Rule Tile không chọn được hoa văn theo `x mod 4` nên mái dài sẽ lặp một ô |
| 10/11/2026 | **Tòa gạch đỏ của `front.png` thành đất** (`=`, `tile_skyline_tower`), bỏ lớp nền gần, hạ lớp nền xa xuống y 0.25 | Người làm thấy video demo của tác giả dùng tòa đỏ làm đất, lớp nền gần bị chìm dưới mặt đất, nền xa để lộ nhiều khoảng đỏ; giữ tòa đỏ ở nền nữa sẽ trông như đất mà không với tới |
| 10/11/2026 | Khu 2 sáng **hồng chiều `EBD7EB`, 0.85** (override `Global Light 2D` từng scene, prefab LevelRig không đổi) | Sân thượng lúc hoàng hôn sáng và ấm hơn Khu 1 dưới lòng đất (`8C88B8`, 0.7); Khu 1 không bị ảnh hưởng |
| 10/11/2026 | **Cột đỡ và giàn chéo do builder tự đặt** lên Decor dưới mỗi phiến mái tím lơ lửng (`SupportPillarPlanner`) | Người làm để Claude trang trí; tự đặt thì dựng lại màn không mất, và phiến nào cũng có chỗ "đứng" hợp lý |
| 10/11/2026 | **Tháp tròn giữ nguyên hình** (`O` tháp trụ, `U` mái vòm, từ `front.png`) đứng **sau đường đi**: Wren đi xuyên thân, mái là **bệ một chiều** (`PlatformEffector2D`); motor chỉ coi đất một chiều là đất khi chân ở trên mặt nó; 1–2 tháp mỗi màn Khu 2 | Người làm muốn màn bớt phẳng như video demo ("AIR STEP"), và thấy tháp nằm sau mà lại chặn đường là vô lý. Mái một chiều cho phép đứng dưới nhảy lên; va chạm vẫn là hình hộp tĩnh nên echo không lệch |
| 10/11/2026 | Đèn còi xe là 2 đèn 2D đỏ / xanh bật luân phiên (`SirenLights`, chỉ hình); xe dùng lại `Cue_TurretCharge` và `Cue_EnemyShoot`, không SFX mới | Nhận ra xe cảnh sát từ xa trong màn tối; tiếng ù báo trước giống tháp canh nên người chơi đã quen nghĩa của nó |
| 11/11/2026 | Builder Khu 2 đọc **chữ thường** trong sơ đồ: nền di động (3 ô), laser (cột dọc), kẻ địch (một ô), mỗi chữ khai báo một lần trong `Platforms` / `Lasers` / `Enemies`; thêm bệ `Q`, `R`; hố chạm đáy bản đồ = vùng chết `Pit_Bottom` | Claude quyết: 7 màn dựng lại được bằng một menu; sửa bố cục chỉ cần sửa chữ |
| 11/11/2026 | **2-6 Drift par 2 → 1** (một echo giữ P rồi đẩy vào cửa A đang đóng; lượt sau A mở thì echo đi tiếp tới R); cách vụng cần 3 echo | Cái hay của màn ⭐ hiện rõ; vẫn giải được vụng hơn (nguyên tắc 4 của 06). Người làm đồng ý 11/11/2026 |
| 11/11/2026 | Bỏ drone ở 2-6; drone chỉ ở 2-4 (màn của nó), 2-5 (canh fragment) và 2-7 (người làm thêm) | Drone nhắm mục tiêu gần nhất: đặt gần đường đi của nhiều echo thì mỗi lượt mỗi khác, rối câu đố đi lệch |
| 11/11/2026 | Tên Memory Fragment 7 "Night Shift", 10 "Static" (02); nhạc Khu 2 tạm dùng nhạc Khu 1 | Hai mảnh của màn thêm chưa có tên; nhạc Khu 2 làm ở 3.10 |
| 13/11/2026 | **Kẻ địch không đứng sát cửa hay cổng**: tuần tra giữa đường, có chỗ trú (mái tháp cao 3, thùng cao 2, cop chỉ thấy cùng tầng ±1). 2-5, 2-7 bỏ cop gác hành lang, thay bằng cop tuần tra phố + bệ Q trên thùng giữ cửa D (par giữ nguyên) | Người làm chơi thử thấy kẻ địch đứng im ngay cửa là rẻ tiền; Wren không nhảy qua được cop nên phải có chỗ trú |
| 13/11/2026 | **Terminal và thoại không giải thích chiêu kẻ địch** (7 file thoại viết lại); gợi ý câu đố vẫn được | Người làm muốn người chơi tự khám phá |
| 13/11/2026 | Cop chỉ bắn ngang, không bắn chéo | Người làm hỏi, đồng ý giữ: chỗ trú trên cao là luật đọc được; bắn có ngắm đã có egg turret (Khu 3) |
| 13/11/2026 | **Đồ trang trí Khu 2 nằm trong sơ đồ** (`Props`: biển neon, đèn giao thông, chữ trên tường), builder đặt khi dựng; biển chỉ gắn trên mặt khối đặc. Khác Khu 1 (đặt tay, không chạy lại builder) | Claude quyết: Khu 2 còn sửa bố cục nhiều lần; đặt tay sẽ mất mỗi lần dựng lại |
| 13/11/2026 | Graffiti 2-1 viết `DON'T LET HER READ / THE LETTER - W.` (2 dòng, xanh lơ như echo, dấu `-` thay `—`) | Font Silkscreen có thể thiếu `—`; màu echo gợi ý là chữ của chính Wren. Lời cuối sửa ở 3.9 |
| 13/11/2026 | Xe bay Khu 2 dùng chung `AmbientTraffic_Undercity` (con `Traffic` của `Background_Skyline`) | Giữ đúng số người làm đã chỉnh ở 2.17; tách config khi Khu 2 cần xe khác |
| 13/11/2026 | Người làm tự thêm sau chơi thử: tháp canh thứ 2 trên mái tháp 2-2 (fragment dời lên (15.5, 15.5)), drone thứ 2 trên mái 2-4, drone trên hố nền di động 2-7; đưa vào sơ đồ với thông số mặc định của prefab | Người làm muốn thêm thử thách; giữ trong sơ đồ để dựng lại không mất |
| 14/11/2026 | **Phong cách Khu 3 "tháp đóng băng"**: cùng asset Khu 2, ánh sáng lạnh (`Global Light 2D` `C8D2F5` 0.95, `Background Light 2D` `6890E0` 0.8) + `vol_Tower` (Bloom tint cyan, Saturation −20, Split Toning chàm / cyan, Vignette chàm) | Claude chọn (người làm cho phép): tương phản với hoàng hôn đỏ Khu 2, Wren áo vàng và echo cyan nổi rõ, để dành màu ấm cho bình minh 3-F. Hướng vàng bị loại: giống Khu 2, áo Wren chìm |
| 14/11/2026 | Không dùng Chromatic Aberration thường trực ở Khu 3 | Giữ nó làm tín hiệu hết lượt (`vol_RunEnd`) |
| 14/11/2026 | Menu chọn màn **18 dòng, hiện 14, cuộn từng dòng** (`ListViewport` có `RectMask2D`, `MenuMath.FirstVisibleRow`, mũi tên ▲ ▼ 5 × 3 px) thay vì thu nhỏ chữ hay chia trang | Claude quyết: khung 216 px không chứa 18 dòng chữ 10 px cùng tiêu đề; cuộn giữ cỡ chữ pixel, thêm màn sau (3-6, 3-7, khu thử thách) không phải sửa bố cục |
| 14/11/2026 | Đổi so với 06: **3-2 par 3 → 2** (tiếng vọng trên cùng của chồng vừa làm bậc vừa làm mồi), **3-3 max 3 → 4** (tiếng vọng thứ 4 lấy fragment), **3-4 max / par 4 / 3 → 3 / 2** | Claude đề xuất ở bước 1, người làm đồng ý (không góp ý khi qua bước 1) |
| 14/11/2026 | Câu đố Khu 3 đặt Egg turret và Patrol Cruiser vào chỗ người chơi **đứng yên hoặc không né được** (người giữ bệ, người trên thang, hầm thấp 3 ô); không đổi hành vi kẻ địch nào | Hai loại này dễ né khi đang chạy; đặt như vậy thì phải dùng tiếng vọng, không lách bằng tay được |
| 14/11/2026 | Builder thêm `EnemySpec.EggTurret` (`g`) và `EnemySpec.Cruiser` (`v`, làn lưu trong `PatrolLeft` / `PatrolRight`); màn Khu 3 sinh từ bản thiết kế `maps.py` bằng `gen_tower.py` | Giống cách làm Khu 2: sửa bố cục ở một chỗ, dựng lại không mất gì |
| 14/11/2026 | Tên Memory Fragment 14 "The Report", 16 "The Key"; bản nháp FRG_13 … FRG_17 | Hai mảnh của màn thêm chưa có tên; lời sửa ở 3.9 |
| 14/11/2026 | Trang trí Khu 3 chỉ dùng **biển màu lạnh** (Kanji, Box, Scroll, Mini) và chữ tên phòng sơn mờ (`CHRONOS TOWER`, `FLOOR 12`, `SHAFT B`, `SERVER ROOM`, `CONTROL ROOM`); không đèn giao thông | Giữ hướng "tháp đóng băng", màu ấm để dành cho bình minh 3-F; các màn ở trong nhà |
| 14/11/2026 | **Thêm màn khó: 3-6, 3-7 trước 3-F (task 3.7b) và khu thử thách khoảng 5 màn mở sau khi qua 3-F (task 3.8b)**; tổng 20 màn chính. Màn dài (lượt khoảng 120 s), nhiều chướng ngại, đủ cả 6 loại kẻ địch | Người làm thấy game hơi ít màn và muốn có màn dài, khó "để tạo độ ức chế"; chọn làm cả hai (cao trào trước kết + nội dung sau khi phá đảo) |
| 14/11/2026 | Ánh sáng và Volume Khu 3 do builder gán theo vùng `Tower` (override trong scene, prefab LevelRig không đổi); một profile cho cả 5 màn | Dựng lại không mất, Khu 1–2 không bị ảnh hưởng; chưa cần đổi màu theo từng màn |
| 15/11/2026 | **3-6 Night Watch, 3-7 The Long Stair: max 4 / par 3, lượt tối đa 120 s**; mẹo par là một tiếng vọng làm hai việc ở hai thời điểm (3-6: giữ P lúc người đi qua rồi giữ Q; 3-7: làm bậc trên thang rồi giữ R); 4 tiếng vọng là cách vụng | Claude quyết (người làm cho tự chọn): màn khó mà vẫn có chỗ cho người chưa nghĩ ra mẹo; tiếng vọng thứ 4 dùng cho Memory Fragment |
| 15/11/2026 | Nửa đầu màn khó là việc của tiếng vọng, nửa sau **Wren đi một mình** qua kẻ địch phản ứng theo người (cop, drone, Egg turret) | Kẻ địch phản ứng theo người làm lượt phát lại khác đi nếu nhiều người cùng đi qua; để chúng ở nửa chỉ có Wren thì tiếng vọng luôn lặp đúng, độ khó nằm ở tay người chơi |
| 15/11/2026 | 3-7 thang `n` dùng **GoToEndWhileOn** (lên đỉnh rồi dừng khi bệ còn giữ) và đi 20 ô (6.7 s) | Tiếng vọng làm bậc đứng yên ở đỉnh được; 20 ô dài hơn thời gian bệ sống khi không có mái che (5–6 s), nên 2 tiếng vọng không lách được |
| 15/11/2026 | Memory Fragment 18 "Alarms" (3-6), 19 "Footsteps" (3-7), bản nháp; tổng 19 mảnh cho 20 màn | Mỗi màn một chi tiết cốt truyện (06 nguyên tắc 6); lời sửa ở 3.9 |
| 15/11/2026 | Menu chọn màn **20 dòng** (`LevelRowCount` 20, hiện 14, cuộn) | 19 màn hiện có + 3-F |
| 16/11/2026 | **Game chia chương.** 20 màn hiện có (Khu 1–3, kết 3-F) là Chương 1; task 3.8b đổi từ "khu thử thách cùng phong cách Khu 3" thành **Chương 2 khu 1**: thế giới mới (gói miễn phí Warped: Super Grotto Escape của Ansimuz, CC0), kẻ địch mới, cùng cơ chế tiếng vọng. Làm xong 3.8 trước rồi mới tới chương mới. Ngân sách asset vài USD: không mua Warped Collection / Ultimate (khoảng 55 USD) | Người làm muốn mở rộng game thành vài chương với thế giới và kẻ địch khác; tác giả có nhiều gói miễn phí cùng phong cách pixel 16 px, dùng được ngay với Pixel Perfect hiện tại |
| 16/11/2026 | **3-F Chronos Core: max 4 / par 4, 90 s, 4 bệ AND (P Q R W)**, mỗi bệ mở đường tới bệ sau (P → cửa A, Q → thang, R → laser, W trên bậc cuối); thêm ký tự bệ thứ 4 `W` | 02_Story: cần "mọi phiên bản của mình"; xếp nối tiếp để Wren đi qua chỗ cả bốn tiếng vọng đang đứng; bậc cao 2 ô chắn đường đạn tháp canh nên người giữ bệ an toàn |
| 16/11/2026 | **Đoạn kết dựng bằng cảnh trong màn**, máy trạng thái `EndingDirector` (không dùng Timeline), unscaled time; do builder dựng (`HasEnding`), không chỉnh tay. Màn chữ cuối ở UI (`EndingCard`) qua 2 kênh `EVT_EndingStarted` / `EVT_EndingFinished` | Mỗi đoạn chờ đoạn trước (thoại do người chơi bấm) nên state machine đơn giản hơn Timeline; giữ chiều phụ thuộc Core ← Gameplay ← UI; dựng lại màn không mất đoạn kết |
| 16/11/2026 | **Gameplay tham chiếu URP** (`Universal.Runtime` + `Universal.2D.Runtime`) | Bình minh cần đổi màu / độ sáng `Light2D` mượt theo thời gian; trước đây tránh bằng `Behaviour`. Light2D nằm ở assembly 2D riêng (lỗi CS0246 lần đầu) |
| 16/11/2026 | Iris là **Wren tô lại** (áo trắng, tóc bạch kim); lõi, thư, mặt trời tự vẽ; bỏ chi tiết "Iris khóc" | Không có sprite người khác hợp phong cách; không tốn tiền; cảm xúc để trong lời thoại |
| 16/11/2026 | **Âm thanh và nhạc kết tự tổng hợp** (lõi tắt, chuông 19:48, bình minh, nhạc hộp nhạc 53 s); nhạc khu dừng hẳn khi lõi tắt, nhạc kết bắt đầu lúc bình minh và chạy qua THE END | Người làm thấy đoạn kết không có tiếng thì "đơn điệu"; khoảng lặng trước tiếng chuông làm 19:48 rõ hơn. Có thể thay nhạc tốt hơn ở 3.10 |
| 16/11/2026 | Trang trí 3-F: biển lạnh + **một biển ấm** (Life đỏ) ở cầu thang, chữ `CHRONOS CORE`, `FLOOR 100` | Màu ấm để dành cho bình minh; một điểm đỏ nhỏ báo hiệu gần tới |
| 16/11/2026 | Góp ý sau Chương 1, xếp vào M4: **4.1c cổng thoát cao hơn** (cổng thấp hơn Wren một cái đầu), **4.1b cảnh quay xem trước màn** (đã có), **4.4b sao theo thời gian** (0–3 sao theo tổng thời gian giải, mốc trong `LevelDataSO`, chỉnh ở 4.5). Phần thưởng khác Claude gợi ý, chốt ở 4.4b: (1) tổng sao mở màu áo / mũ cho Wren; (2) tổng sao mở trang nhật ký phụ / tranh concept trong menu; (3) huy hiệu `PAR` riêng khi dùng đúng số tiếng vọng tối thiểu; (4) thành tựu Steam (3 sao mọi màn, qua 3-F không chết…) | Người làm muốn giữ chân người chơi: chết chỉ chơi lại, không có gì để phấn đấu. Đồng hồ cộng mọi lượt nên chết nhiều = ít sao, có lý do chơi lại cho nhanh |
| 16/11/2026 | **Chương 2 tách thành mốc riêng M6** (6.1–6.5), làm sau khi Chương 1 xong M3 → M5 và phát hành `v1.0`; bỏ task 3.8b. Thứ tự tiếp theo: 3.9 → 3.10 → M4 → M5 → M6 | Người làm còn nhiều thứ chưa chốt ở Chương 1 (text, nhạc, hoàn thiện), muốn làm xong và chốt Chương 1 trước khi mở thế giới mới |
| 17/11/2026 | **Nhật ký cuộn 13 dòng trên 19 trang** (ô dòng cố định, presenter điền lại khi cuộn, `MenuMath.FirstVisibleRow` dùng chung với menu chọn màn, mũi tên 5 × 3 px); mũi tên thêm bằng menu **Add Journal Scroll Arrows** sửa prefab tại chỗ thay vì dựng lại | Khung 176 px không chứa 19 dòng; không dựng lại prefab để giữ override của Journal trong LevelRig và MainMenu. Sửa #22 |
| 17/11/2026 | **Chốt lời toàn bộ text (3.9).** Sửa 3 mâu thuẫn: Iris ở 3-F nói "You came this far once before. Then you turned back…" (cũ: "You always get this far", trái với nhật ký 17, 19); viết lại `FRG_15` (Wren từng tới cửa phòng lõi rồi quay lại); Wren ở 3-6 nói "Her journal says…" (cô đọc, không nghe). 8 sửa nhỏ: than → "never go dark", túi đỏ → mailbag, ngoặc kép `FRG_11`, glitch ARC ở 1-5, "almost everything" ở 1-2, song → rhythm, ngữ pháp 2-6, **2-7 đổi tên Skyline → Last Roof** | Claude đọc duyệt, người làm duyệt "ổn" cả danh sách. Text nguồn là file `.asset` trong `Data/Dialogue`, `Data/Fragments`; 02 chỉ giữ dàn ý |
| 17/11/2026 | **4 graffiti mới của Wren** (`PropSpec.WallText` trong sơ đồ): 2-3 `IT IS ALWAYS 19:47` (đỏ), 2-5 `KEEP WALKING - W.`, 2-7 `LOOP 111. STILL HERE - W.`, 3-7 `THIS TIME, DELIVER IT - W.` | 02_Story coi graffiti là kênh kể chuyện hồi 2 nhưng mới có 1 câu; mạch từ "đừng để chị đọc" (2-1) tới "lần này, giao nó đi" (3-7) báo trước twist |
| 17/11/2026 | **Nhạc 3.10:** Khu 2 `cyber city 2-b` (WC2, CC0, có sẵn), Khu 3 "Lost and Faltering" (Eric Matyas, CC-BY), menu "Observation" và kết "Reunion" (Robot Meadows, Ambient Synths, không cần credit). Mỗi chỗ một `AudioCueSO` (`Cue_Music_Skyline` / `Tower` / `Menu`; `Cue_Music_Ending` đổi clip), âm lượng giữ như Khu 1 (0.357, kết 0.4). Hộp nhạc tự làm `mus_ending_01` giữ lại làm dự phòng | Người làm để Claude chọn; nghe thử "tất cả đều ổn", không cần chỉnh âm lượng. Menu và kết cùng một gói nên mở đầu và kết thúc game cùng chất nhạc; tên "Reunion" hợp cảnh gặp Iris. Chỉ nhận nhạc CC0 / CC-BY / giấy phép ghi rõ dùng tự do để bán được trên Steam (tránh Pixabay, YouTube Audio Library) |
| 17/11/2026 | Nhạc ngoài lẻ đổi tên `mus_*` và đặt ở `Audio/Music/` (không vào `ThirdParty/`); `.meta` làm sẵn với GUID cố định để cue trỏ đúng ngay khi import | Một file lẻ không cần cả thư mục bộ asset; tên gốc / tác giả ghi ở 05 |
| 15/11/2026 | Thêm task **4.1b Cảnh quay xem trước màn** (camera lướt qua bản đồ trước lượt đầu, bỏ qua được) | Người làm đề xuất: màn dài khó hình dung đường đi và chướng ngại; để ở M4 vì là phần hoàn thiện, cách làm chốt khi bắt đầu |

## 6. Nhật ký buổi làm việc

Mẫu (thêm mới lên trên cùng):
### 30/11/2026 (dọn Docs)
- Làm được: bỏ Chương 2 / các chương sau khỏi Docs: 01 (bảng cấu trúc, đoạn "Chương", thời lượng, phần thưởng sao, cổng thoát), 02 (đoạn "Chương 1 và các chương sau"), 04 (quy tắc tủ đồ), 05 (dòng Super Grotto Escape), 06 (đầu file, dòng tổng), 08 (M6 đánh dấu đã huỷ). Kiểm tra asset, scene, prefab: không có text "Chapter" người chơi thấy.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (30/11/2026).
- Buổi sau: tiếp 4.6 Sửa lỗi và hiệu năng.

### 28/11/2026 (5.1)
- Làm được: task 5.1 Build Windows. Icon game `tex_app_icon` (2 lần: bản đầu đơn giản, bản B đồng hồ 19:48); Player Settings Version `0.9.0`, Default Icon; Crop Frame Stretch Fill trên `LevelRig` / Main Camera; `PixelCanvasScaler.CalculateFillScale` + ô `Fill Screen`, 5 test mới trong `HudTests`. Bản Release `Builds/Release_v0.9.0`, xoá thư mục Burst DoNotShip, nén `EchoesOfVesper_v0.9.0_Windows.zip`. Kiểm tra: người làm qua 3-6, 3-7; `Player.log` chỉ có `Curl error 7`; save trống (đổi tên thư mục save sang `_backup` rồi trả lại): NEW GAME, chơi 1-1, 1-2, CONTINUE và âm lượng nhớ sau khi mở lại; zip giải nén ra Desktop chạy được; màn 2560 × 1440 kín hình.
- Vấn đề gặp phải: trên máy người làm game mở sẵn mọi màn vì bản build và Editor dùng chung save ở `AppData/LocalLow/Hoang Khang/Echoes of Vesper` (zip không có save, người chơi mới bắt đầu từ đầu). Viền đen ở màn 1440p (đã sửa bằng Stretch Fill).
- Quyết định mới: xem mục 5 (chỉ bản Release, `0.9.0`, 5.1 trước 4.6, icon, Stretch Fill, xoá thư mục Burst).
- Buổi sau: đăng itch.io / cộng đồng / LinkedIn (thread riêng); gom góp ý vào 4.6.

### 28/11/2026 (4.5)
- Làm được: task 4.5 Cân bằng. Code: `PlaytestCsv` thêm cột `solve_s,stars`, `PlaytestLog` ghi `SolveTime` và số sao khi qua màn; `PlaytestSummary` đọc log (cột theo tên, log cũ vẫn đọc, lời giải gọn sau R); `StarRating.SuggestTimes` (luật mốc sao). Editor: cửa sổ **Balance Table** (`LevelBalanceWindow`), menu **Sync Ground Tiles With Blueprint** (`GroundTileSync`). Test 209 → 219. Dữ liệu: mốc sao 20 `Level_*`, par 3-2 = 3, 3-3 = 2. Bố cục: 3-6 trần sau cửa A, 3-5 bậc lên fragment (sửa `TowerBlueprints.cs` + `design/maps.py` task 3.7 / 3.7b, chạy Sync ở 2 scene). Người làm chơi gọn 1-1 → 3-5 trong Editor 25/11/2026 (log `playtest_2026-11-25_22-22-46` … `23-06-35`); Claude đọc save và log trên máy người làm (chỉ đọc).
- Vấn đề gặp phải: 3-2 kẹt (par 2 không làm được), 3-6 không vào được hầm, 3-5 không lấy được fragment, 2-4 qua với 0 tiếng vọng, 3-3 qua với 2. Hai màn cuối (3-7, 3-F) người làm không chơi lại vì dài; 3-6 sau khi sửa có fragment nhưng chưa qua màn.
- Quyết định mới: xem mục 5 (luật mốc sao, par 3-2 / 3-3, giữ mẹo 2-4, sửa 3-6 / 3-5, chơi thử người ngoài sang 5.1).
- Buổi sau: M4 task 4.6 Sửa lỗi và hiệu năng.

### 25/11/2026 (4.4d)
- Làm được: task 4.4d Phụ kiện. Code: `Gameplay/Wardrobe` thêm `AccessorySO`, `AccessoryAnchorsSO`, `HeadFinder`; `CharacterOutfit` thêm rig phụ kiện (Socket theo khung, lật, chép màu, ô Test Head / Test Neck); `WardrobeCatalogSO.Anchors` + `ResolveAccessory`; `EchoController.Outfit`, `EchoVanishEffect` mang phụ kiện; `WardrobeMenu` xem trước phụ kiện, tháo món đang đeo, `WardrobeMath` gợi ý TAKE OFF. Editor: menu `Build Accessories` (import 8 PNG, 8 asset, dò đầu 17 khung, catalog, rig trong prefab Wren / Echo), `ColourSetBuilder` gọi lại bước dò đầu, `WardrobeScreenBuilder` thêm `AccessorySocket`. 8 sprite tự vẽ bằng script. 11 test `AccessoryTests`. Thử trong Editor: mũ + khăn bám đúng ở idle, run, jump (cả lúc lộn), fall, hurt, lật theo hướng, echo đeo theo; WARDROBE mua / đeo / tháo, vào màn đeo đúng. Kiểm tra cuối (gộp cho cả 4.4c, người làm báo kết quả 25/11/2026): `DesyncTestRunner` ở Sandbox_Movement với Wren + echo mặc bộ màu, đội mũ, đeo khăn: PASS 0.000 px; Profiler: GC Alloc 0 B ở FixedUpdate / Update / PreLateUpdate.
- Vấn đề gặp phải: zip bước 1 thiếu `using EchoGame.Gameplay.Wardrobe;` trong `EchoController.cs` (2 lỗi CS0246), người làm thêm tay.
- Quyết định mới: xem mục 5 (dò đầu + Socket, 8 phụ kiện và giá, tháo được, echo mang phụ kiện).
- Buổi sau: M4 task 4.5 Cân bằng.

### 24/11/2026 (4.4c)
- Làm được: task 4.4c Token và tủ đồ (bộ màu). Code: save v4 (`WardrobeData`, `CosmeticSlot`, `SaveData.Tokens`, `TryBuy`), `Gameplay/Wardrobe` (`CosmeticItemSO`, `ColourSetSO`, `WardrobeCatalogSO`, `CharacterOutfit`), `WardrobeMenu` + `WardrobeMath`, `MainMenuPresenter` mở WARDROBE. Editor: menu `Build Colour Sets` (7 asset bộ màu, 102 ảnh tô lại, 30 clip, 6 override controller, catalog, gắn `CharacterOutfit` vào prefab Wren / Echo), `Add Wardrobe Screen` (vá MainMenu), `MainMenuSceneBuilder` dựng 8 dòng; `SaveMenu` thêm Reset Wardrobe / Own All Wardrobe Items. 16 test `WardrobeTests`. Thử trong Editor: Wren đỏ ở mọi động tác, echo mặc theo; mua / mặc / lưu trong WARDROBE.
- Vấn đề gặp phải: lần thử đầu Wren vẫn vàng vì bấm Play khi thay đổi trong prefab (ô Test Colours) chưa kịp lưu; Play lại là đúng. Bước 3 lỡ xoá hằng `width` trong `MainMenuSceneBuilder` (8 lỗi CS0103), sửa ở bước 3b.
- Quyết định mới: xem mục 5 (token tính từ sao, save v4, 7 bộ màu và giá, bake + override controller, echo mặc cùng bộ, bố cục WARDROBE).
- Buổi sau: M4 task 4.4d Phụ kiện.

### 23/11/2026 (4.4b)
- Làm được: task 4.4b Sao theo thời gian. Code: `StarRating` (hàm thuần), `LevelDataSO` 3 mốc + `RateStars`, đồng hồ `LevelManager.SolveTime` (đếm tick), save v3 (`LevelRecord.BestTime` / `BestStars`, `RecordCompletion`, `TotalStars`), `StarRow` (UI/Common), bảng kết quả (sao nảy + `Cue_StarGet1..3`, TIME, STAR TIMES, panel 158 px), menu chọn màn (sao mỗi dòng, BEST TIME, STARS, tổng sao), `StarTimerView` trên HUD + `Cue_StarLost`, dòng `Solve` trên F3. Menu `Add Star Ratings` (vá MainMenu), `Add Star Timer To HUD` (vá Hud.prefab), `Build Results Prefab` dựng lại; `StarCues` tạo 4 cue; sprite `spr_ui_star`, 4 SFX tự tổng hợp. Mốc tạm cho 21 file `Level_*`. 8 test `StarRatingTests`. Thử trong Editor: đồng hồ dừng khi tạm dừng, chết vẫn chạy, sao / thời gian / NEW BEST đúng, menu chọn màn hiện sao.
- Vấn đề gặp phải: thanh HUD bản đầu đếm ngược từng đoạn và cạn đúng mốc đồng nên trông như luôn được 1 sao; đổi thành đồng hồ đếm lên và thanh dài 1.7 × mốc đồng. Một lần thử vẫn chạy file cũ (chưa chép / chưa compile bước 3c): so dòng `Solve` của F3 với đồng hồ để biết.
- Quyết định mới: xem mục 5 (đồng hồ theo tick, save v3, tỉ lệ 1 : 2 : 3.4, thanh sao HUD, sao chậm có tiếng, phần thưởng token + tủ đồ tách 4.4c / 4.4d, đồ theo nhân vật).
- Buổi sau: M4 task 4.4c Token và tủ đồ (bộ màu).

### 23/11/2026 (4.4)
- Làm được: task 4.4 Credits. Code: `CreditsSO` (`Data/UI/Credits`), `CreditsRequestSO` (`Data/UI/CreditsRequest`), `CreditsMath`, `CreditsMenu`; `MainMenuPresenter` thêm dòng CREDITS, mở credits sau đoạn kết; `EndingCardPresenter` gọi `Request()`; menu `EchoGame → UI → Add Credits Screen` (`CreditsScreenBuilder`, vá MainMenu và Level_3-F, tìm theo component); `MainMenuSceneBuilder` và `EndingSceneBuilder` dựng lại vẫn có credits; 5 test `CreditsTests`; `ThirdParty/LICENSES.md` thêm 2 nguồn nhạc. Thử trong Editor (7 dòng menu, cuộn, Esc / BACK, test xanh), sau THE END của 3-F (mở thẳng credits, nhạc kết chạy tiếp) và trong bản build.
- Vấn đề gặp phải: dựng lại 3-F bằng builder tạo lại `EndingCard` nên sẽ mất ô `Credits Request` gán tay; sửa bằng cách cho `EndingSceneBuilder` tự gán.
- Quyết định mới: xem mục 5 (credits cuộn, credits sau đoạn kết, nội dung là dữ liệu, cờ giữa 2 scene).
- Buổi sau: M4 task 4.4b Sao theo thời gian và phần thưởng.

### 23/11/2026 (4.3)
- Làm được: task 4.3 Cài đặt. Code: `SettingsData.ScreenShake` / `VSync`, `GameSettings.ApplyVSync` / `TargetFrameRate` / `ShakeGain`, `ScreenShakeSetting` (FollowCamera trong LevelRig), `SettingsMenu` thêm 2 nút và phát `EVT_SettingsChanged`, `MenuMath.FormatOnOff`, FPS trên `DebugOverlay`, menu `EchoGame → UI → Add Shake And VSync Settings` (`SettingsRowsBuilder`), `MenuBuildKit.BuildSettings` 6 dòng, 6 test `SettingsTests`. Thử trong Editor (6 dòng, rung tắt / bật ngay, nhớ sau Play lại, test xanh) và trong Development build `Builds/Dev_4.3`: VSync OFF = 240 FPS; ON = 1400–1500 vì driver NVIDIA ép Vertical sync Off (không phải lỗi game); desync, GC báo đúng.
- Vấn đề gặp phải: lần chạy menu đầu không thêm gì vì panel có ảnh nền cũng tên `Back`, `Transform.Find("Back")` trả về ảnh nền thay vì nút BACK; sửa bằng cách duyệt mọi con cùng tên và lấy con có `Selectable`. Console bật Clear on Play nên dòng báo cáo của menu bị xoá khi bấm Play. Bản build: Wren bị vẽ sau cổng thoát (lỗi có từ 4.1c, cùng Order in Layer 0); 4 prefab giải đố trừ 3.
- Quyết định mới: xem mục 5 (phạm vi 4.3, Gain của Impulse Listener, VSync 240 FPS, không tăng Version save, menu nâng cấp).
- Buổi sau: M4 task 4.4 Credits.

### 23/11/2026 (4.2)
- Làm được: task 4.2 Nhạc phân lớp theo số echo ⭐. Code: `MusicLayersSO` (asset `Data/Settings/MusicLayers`, gán sẵn ở Boot), `MusicLayerMath`, `IAudioService.SetMusicLayer`, `AudioService` trượt 2 tham số mixer, `LevelAudio` đếm tiếng vọng đang hiện, `EndingDirector` trả nhạc về nguyên bản lúc tắt lõi, 6 test `MusicLayerTests`. Người làm tự thêm Lowpass Simple + Echo vào nhóm Music và expose `MusicCutoff`, `MusicEchoWet`. Nghe thử: "ổn".
- Vấn đề gặp phải: bộ số đầu quá nhẹ, nghe như không đổi; người làm push bản wip để Claude đọc mixer / Boot (nối đúng), tăng mạnh số là xong. Tham số mới expose có tên mặc định `MyExposedParam`, phải đổi tên.
- Quyết định mới: xem mục 5 (lớp = hiệu ứng mixer, đếm tuyệt đối 0–3+, bộ số).
- Buổi sau: M4 task 4.3 Cài đặt.

### 23/11/2026 (4.1c)
- Làm được: task 4.1c Cổng thoát cao hơn. Vẽ lại `spr_exit` 28 × 56, sửa prefab `ExitGate` (collider, Visual, Gate Light), builder thêm `ExitOffsetX` và kiểm tra chỗ trống quanh cổng; 3-1 nâng phòng cổng lên 4 ô, 2-6 dời cổng 0.5 ô. Người làm dựng lại Khu 2, Khu 3 và kiểm tra trong Editor, báo xong. Rồi người làm muốn cổng "sinh động hơn", gộp vào 4.1c: `ExitGate` thành vật bấm E, `ExitGateView` (cửa cuốn mở khi lại gần, chữ E, Wren đi vào và mờ dần, cửa đóng), `ExitGateStyleSO` + asset `ExitGateStyle_Vesper`, 4 frame `spr_exit_closed` / `open_1..3`, `PlayerController.WalkToExit`, 4 test `ExitGateTests`, màn CONTROLS dòng E `LEVER / TERMINAL / EXIT`. Người làm thử 1-1, Replay, tiếng vọng đi qua cổng ở 1-2, Test Runner: "đã đúng ý". Lượt vẫn kết thúc ở tick bấm E, đoạn đi vào không được ghi, nên echo không lệch.
- Quyết định mới: xem mục 5 (cổng 28 × 56 thay vì 48 px, giữ gốc cổng ở chỗ cũ, trigger phủ cả lối cửa, bấm E để vào cổng, hình cổng theo `ExitGateStyleSO`).
- Buổi sau: M4 task 4.2 Nhạc phân lớp theo số echo ⭐ (hoặc bỏ, sang 4.3 Cài đặt).

### 20/11/2026 (4.1b)
- Làm được: task 4.1b Cảnh quay xem trước màn. Code: `LevelPreview`, `PreviewRoute` (7 test), `LevelPreviewSO` (asset `Data/Settings/LevelPreview`), `LevelManager` / Ready chạy cảnh quay với time scale 0, `InputReaderSO` any button, HUD `SkipHint` (menu Add Skip Hint To HUD), menu Remove Duplicate Camera Brains. Người làm gắn `LevelPreview` vào FollowCamera trong LevelRig, thử 2-3, 1-1, 3-7 và vài màn từ MainMenu; desync trong 2-3 (có và không bỏ qua), GC, test báo pass, không gửi dòng log. Xong task 4.1b.
- Vấn đề gặp phải: ô Brain gán trong prefab nhưng trong scene trống: mọi scene màn có 2 `CinemachineBrain` trên Main Camera (Brain thừa thêm ở scene khuôn 1-2). Sửa: `LevelPreview` tự tìm Brain và đặt cho mọi Brain, rồi xoá Brain thừa bằng menu.
- Quyết định mới: xem mục 5 (đường bay tự tính, cổng → Wren, dùng lại FollowCamera, thế giới đứng yên, chạy mỗi lần vào màn, bỏ qua bằng phím bất kỳ, xoá Brain thừa).
- Buổi sau: M4 task 4.1c Cổng thoát cao hơn.

### 19/11/2026 (4.1)
- Làm được: task 4.1 Juice. Code: `CharacterSquash`, `CharacterDust`, `CharacterLandShake`, `EnemyShake`, `RunEndFx` thêm `_RewindAmount`, Build Drone Prefab tự thêm rung. Người làm tự dựng Particle System `Dust` (Wren, Echo), `mat_Dust`, Shader Graph `sg_RunRewind` + `mat_RunRewind` và Full Screen Pass trên Renderer2D; gắn Impulse Source cho Wren và Drone. Desync / GC / test / chơi thử báo đúng hết, không gửi dòng log. Xong task 4.1.
- Vấn đề gặp phải: `NullReferenceException` ở `CharacterLandShake.OnEnable` (đọc `Motor.Position` trước khi motor order 100 chạy `Awake`), đổi sang `transform.position`. Hiệu ứng tua lại lúc đầu không chạy vì `_RewindAmount` để Scope Per Material (bỏ tích Show In Inspector chỉ ẩn thanh trượt), đổi sang Global. Nối nhầm R thay cho G của Split (dải thành cột), sửa khi soát ảnh.
- Quyết định mới: xem mục 5 (juice dùng chung Wren / echo, rung theo độ cao rơi, `sg_RunRewind`, người làm tự dựng PS / Shader Graph, bụi y −1.6).
- Buổi sau: M4 task 4.1b Cảnh quay xem trước màn.

### 17/11/2026 (3.10)
- Làm được: task 3.10 Nhạc còn lại. Tìm nhạc miễn phí có giấy phép bán được trên Steam; chọn Khu 2 `cyber city 2-b`, Khu 3 "Lost and Faltering", menu "Observation", kết "Reunion". 3 cue mới, `Cue_Music_Ending` đổi clip, 15 `Level_2-*` / `Level_3-*` đổi ô Music, menu gán tay. Người làm nghe thử: "tất cả đều ổn". Không đổi code nên không chạy lại desync / GC. Xong task 3.10, xong mốc M3.
- Vấn đề gặp phải: container không tải được từ itch.io / OpenGameArt nên người làm tự tải, đổi tên file theo `.meta` làm sẵn.
- Quyết định mới: xem mục 5 (nhạc 3.10, nhạc ngoài ở `Audio/Music`).
- Buổi sau: M4 task 4.1 Juice.

### 17/11/2026
- Làm được: task 3.9 Viết toàn bộ text. Sửa nhật ký cuộn đủ 19 trang (#22) + 1 test; đọc duyệt 63 đoạn thoại, 19 trang nhật ký, chữ trên tường, tên 20 màn; sửa 11 file text (6 thoại, 4 nhật ký, tên 2-7); thêm 4 graffiti, dựng lại Khu 2 và Khu 3. Người làm thử nhật ký, duyệt text "ổn", báo xong bước kiểm tra graffiti / thoại. Xong task 3.9.
- Vấn đề gặp phải: không có.
- Quyết định mới: xem mục 5 (nhật ký cuộn, chốt lời text, 2-7 Last Roof, graffiti mới).
- Buổi sau: M3 task 3.10 Nhạc còn lại.

### 16/11/2026
- Làm được: task 3.8 Màn kết 3-F và đoạn kết. Thiết kế giấy 3-F (64 × 42, 4 bệ AND, ký tự `W`), dữ liệu `Level_3-F` (max / par 4, 90 s, `Is Finale`), thoại Intro / Terminal, catalog. Đoạn kết: `EndingDirector` + `EndingMath` (4 test), `DawnLighting`, `EndingCard` (UI), `EndingSceneBuilder`, sprite Iris / lõi / thư / mặt trời, `vol_Dawn`, `SPK_Iris`, 3 thoại kết, 2 kênh sự kiện; âm thanh và nhạc kết tự tổng hợp; trang trí 3-F. Người làm xem đoạn kết, thích; desync / GC / test báo xong, không gửi dòng log. Xong task 3.8.
- Vấn đề gặp phải: lỗi CS0246 `Light2D` (thiếu tham chiếu `Unity.RenderPipelines.Universal.2D.Runtime`), sửa trong asmdef. Về MainMenu báo lỗi `MainMenuPresenter needs ...` / `LevelSelectMenu needs ...`: ô Catalog trong `MainMenu.unity` trống từ commit 3.7 (#23), người làm gán lại `LevelCatalog`. Container không đẩy được file LFS nên mọi file đi bằng zip.
- Quyết định mới: xem mục 5 (game chia chương, 3.8b thành Chương 2, bố cục 3-F, đoạn kết bằng state machine, Gameplay tham chiếu URP, Iris, âm thanh kết, trang trí 3-F).
- Buổi sau: M3 task 3.9 Viết toàn bộ text (Chương 2 tách thành mốc M6, làm sau khi phát hành Chương 1).

### 15/11/2026
- Làm được: task 3.7b Màn khó 3-6 và 3-7. Thiết kế giấy 2 màn (ảnh sơ đồ, lời giải, cách lách, mô phỏng nhịp xe); `TowerBlueprints` thêm 3-6 Night Watch, 3-7 The Long Stair (sinh bằng `gen_tower_b.py`); dữ liệu `Level_3-6`, `Level_3-7` (120 s), 6 file thoại `DLG_3-06/07_*`, `FRG_18`, `FRG_19` (bản nháp), catalog; menu chọn màn 20 dòng; trang trí 2 màn. Người làm chơi cả hai màn, không góp ý bố cục; desync 3-6 / 3-7, GC, test: báo xong, không gửi dòng log. Xong task 3.7b.
- Vấn đề gặp phải: lần dựng đầu builder báo tháp `O` 1–3 ô vì chữ cop `c` vẽ đè lên ô tháp; dời cop ra khoảng trống, đường tuần tra giữ nguyên. Phát hiện nhật ký (J) chỉ dựng 13 dòng trong khi có 19 mảnh (#22).
- Quyết định mới: xem mục 5 (max / par 3-6 và 3-7, nửa sau Wren một mình, thang GoToEnd 3-7, mảnh 18 / 19, menu 20 dòng, task 4.1b cảnh quay xem trước màn).
- Buổi sau: M3 task 3.8 Màn kết 3-F và đoạn kết.

### 14/11/2026
- Làm được: task 3.7 Thiết kế màn 3-1 đến 3-5. Menu chọn màn 18 dòng có cuộn (+2 EditMode test); thiết kế giấy 5 màn (ảnh sơ đồ, lời giải, cách lách, mô phỏng nhịp xe); builder thêm Egg turret và Patrol Cruiser; `TowerBlueprints` 5 màn; dữ liệu `Level_3-1` … `Level_3-5`, 15 file thoại `DLG_3-0N_*`, `FRG_13` … `FRG_17` (bản nháp), `LevelCatalog` khu "Chronos Tower", `FragmentCatalog` 17 mảnh; trang trí 5 màn từ sơ đồ. Người làm chơi cả 5 màn: giải được, cách lách không qua, bom 3-3 trúng tiếng vọng trên mà không trúng tiếng vọng dưới (#20 đóng); desync 3-3 / 3-4 / 3-5, GC, test: báo ổn, không gửi dòng log. Xong task 3.7.
- Vấn đề gặp phải: không có lỗi build; vài chỗ sửa trên giấy trước khi dựng (ô S 3-2 bị kệ ghi đè, hố 3-2 chạm đáy, P 3-3 dời sang chỗ lệch xe 1 ô vì giữa làn chỉ 9 s một quả bom).
- Quyết định mới: xem mục 5 (menu cuộn, đổi par / max, cách đặt egg turret / xe, tên mảnh 14 / 16, trang trí lạnh, thêm màn khó 3.7b + khu thử thách 3.8b).
- Buổi sau: M3 task 3.7b Màn khó 3-6 và 3-7.

### 14/11/2026
- Làm được: task 3.6 Phong cách Khu 3. Vùng `LevelZone.Tower` trong builder (đèn + profile Volume gán trong scene), menu Build Tower Volume (`vol_Tower`), menu Build Tower Levels (`TowerBlueprints`), scene thử `Sandbox_Tower` (bố cục 2-7). Ảnh mô phỏng 2 hướng màu, chọn "tháp đóng băng"; sau ảnh chụp đầu làm nền lạnh hơn. Người làm chạy thử: đọc rõ, desync / GC / EditMode test pass (không gửi dòng log). Khu 1–2 không đổi.
- Vấn đề gặp phải: thành phố nền còn hồng đỏ ở lần đầu (hạ `Background Light 2D` `7896DC` 0.9 → `6890E0` 0.8, Saturation −15 → −20).
- Quyết định mới: xem mục 5 (hướng tháp đóng băng, không Chromatic Aberration thường trực, builder gán ánh sáng / Volume theo vùng).
- Buổi sau: M3 task 3.7 Thiết kế màn 3-1 đến 3-5.

### 13/11/2026
- Làm được: task 3.5 Thiết kế màn 2-1 đến 2-7. Thiết kế giấy 7 màn (ảnh sơ đồ, lời giải, cách lách); builder mở rộng (`PlatformSpec`, `LaserSpec`, `EnemySpec`, `PropSpec`, bệ `Q` / `R`, `Pit_Bottom`, menu Add Desync Test To Open Level); `SkylineBlueprints` 7 màn; dữ liệu `Level_2-1` … `Level_2-7`, 21 file thoại `DLG_2-0N_*`, `FRG_06` … `FRG_12` (bản nháp), `LevelCatalog` khu "The Skyline", `FragmentCatalog` 12 mảnh; trang trí 7 màn từ sơ đồ (biển neon WC2, đèn giao thông, graffiti 2-1) và xe bay ở `Background_Skyline`. Người làm chơi thử cả 7 màn, sửa theo góp ý, tự thêm 3 kẻ địch (đã đưa vào sơ đồ); đo desync ở 2-4, 2-6, 2-7 và GC: người làm báo xong, không gửi dòng log. Xong task 3.5.
- Vấn đề gặp phải: tháp tròn vẽ chồng lên bệ / terminal báo lỗi "tower ... wide" (dời tháp sang cạnh bệ; luật: không vẽ gì trong cột tháp); `KK` đặt 2 terminal chồng nhau (`K` là một chữ); kẻ địch đứng sát cửa, thoại giải thích kẻ địch (sửa, xem mục 5).
- Quyết định mới: xem mục 5 (builder chữ thường, 2-6 par 1, bỏ drone 2-6, kẻ địch tuần tra có chỗ trú, thoại không lộ chiêu, trang trí trong sơ đồ, graffiti, xe bay chung config).
- Buổi sau: M3 task 3.6 Phong cách Khu 3.

### 10/11/2026
- Làm được: task 3.4 Tilemap Khu 2. Sprite tự cắt `spr_skyline_ground` (mái tím), `spr_skyline_tower` (mái gạch đỏ), `spr_skyline_decor` (cột, giàn), `spr_skyline_landmark` (2 tháp tròn); `LayeredGroundTile` + `LayeredGroundRules`, `SupportPillarPlanner`, `LandmarkTowerPlanner`; menu `Build Skyline Tiles`, `Build Skyline Background Prefab` (`Background_Skyline`: trời, thành phố đỏ, tháp tím), `Build Skyline Levels`; builder theo khu (`LevelZone`, ký tự `=` `O` `U`, cột tự động, ánh sáng chiều, `DesyncTest` cho scene thử); scene thử `Sandbox_Skyline`; palette `pal_Skyline` làm tay. Người làm chạy thử: đứng đúng trên cả hai loại đất, nền không lộ mép, echo lệch 0 px (chạy qua hai loại đất, echo làm bậc lên phiến 3 ô, tháp), GC 0 B, test xanh (+15: `LayeredGroundRulesTests` 6, `SupportPillarPlannerTests` 5, `LandmarkTowerPlannerTests` 4); người làm báo xong, không gửi dòng log. Dọn `Sandbox_Movement`: PatrolCruiser tắt, MovingPlatform / Drone / Cop bật. Khu 1 không đổi. Xong task 3.4.
- Vấn đề gặp phải: lớp nền gần chìm và nền xa lộ nhiều đỏ (sửa: tòa đỏ thành đất, hạ nền xa). Bước 1 Claude viết sai "chui qua gầm phiến 3 ô được" (gầm chỉ 2 ô), sửa bằng cách hạ sàn phải 1 ô. Tháp tròn bản đầu chặn đường dù vẽ phía sau; đổi sang mái một chiều.
- Quyết định mới: xem mục 5 (sprite tự cắt + tile tự viết, tòa đỏ thành đất, ánh sáng chiều, cột tự động, tháp tròn mái một chiều).
- Buổi sau: M3 task 3.5 Thiết kế màn 2-1 đến 2-7.

### 10/11/2026
- Làm được: task 3.3b Patrol Cruiser. `PatrolLane` (làn bay theo tick), `CruiserBrain` + `CruiserStates` (Patrol ↔ Charge, dùng lại `TurretRhythm`, `ProjectilePool`, `TargetSelector`), `CruiserSettingsSO` (`Enemy_Cruiser`), `SirenLights`; menu `Build Patrol Cruiser Prefab` (prefab `PatrolCruiser`, `CruiserBomb`); sprite tự làm trong `Art/Sprites/Enemies` (xe nửa cỡ, bom, nổ nửa cỡ); `PatrolLaneTests` 7. Thử trong Sandbox: xe bay qua lại, quay đầu, đèn còi; đứng yên thì bom rơi đúng cùng giây mỗi lượt; chạy khỏi cột là né; bom giết echo. Bước 2 (DesyncTestRunner 3 tình huống với làn bay tạm dời sang trái, Profiler GC, EditMode test) người làm báo xong, không gửi dòng log. Sandbox: xe đặt lại (0, 3), làn 6 / 6 và tắt; MovingPlatform, Drone, Cop bật lại; ba tháp tắt. Xong task 3.3b.
- Vấn đề gặp phải: bản đầu dùng `v-police` gốc (~10 ô) và viên đạn tròn của cop: xe quá to, bom quá nhỏ. Sửa bằng sprite vẽ lại nửa cỡ và bom tự vẽ. Chưa thử được echo đứng cao hơn hứng bom cho Wren (Sandbox phẳng), xem tồn đọng #20.
- Quyết định mới: xem mục 5 (làn + nhịp, chỉ thả khi có người bên dưới, xe vẽ lại nửa cỡ, bom tự vẽ, đèn còi).
- Buổi sau: M3 task 3.4 Tilemap Khu 2.

### 08/11/2026
- Làm được: task 3.3 Tháp canh và Egg turret. `ProjectilePool` (tách từ Cop), `TurretRhythm` + `TurretBrain` (Idle ↔ Charge), `EggTurretBrain` (Watch → Aim → Burst → Cooldown), `EnemyAnimator` thêm frame ngắm chạy một lần, `EnemyAudio` thêm Charge Cue; menu `Build Turret Prefab`, `Build Egg Turret Prefab` (prefab `Turret`, `TurretShot`, `EggTurret`, SO `Enemy_Turret`, `Enemy_EggTurret`, 2 cue); 2 SFX tự tổng hợp. Thử trong Sandbox: tháp bắn đều 2 s, nhảy né, echo chắn một phát, hai tháp so le hai tầng đạn; egg turret mở vỏ bắn loạt, chạy khỏi chỗ là né, echo gần hơn kéo hướng ngắm, nấp sau bậc thềm thì không bị thấy; cop vẫn chạy như cũ. Bước 3 (DesyncTestRunner 5 tình huống với tầm đạn tạm rút ngắn, Profiler GC, EditMode test với `TurretRhythmTests` 6) người làm báo xong, không gửi dòng log. Xong task 3.3.
- Vấn đề gặp phải: không. Lưu ý khi test lệch: Wren thật đứng ở chỗ xuất phát có thể bị đạn bay tới (đạn tháp bay xa, đạn egg turret bay tiếp sau khi trúng echo) làm test dừng; tạm rút tầm đạn trong SO.
- Quyết định mới: xem mục 5 (nhịp tháp canh, `ProjectilePool`, egg turret khoá hướng, đạn dùng lại / `TurretShot`, 1 frame tháp + vỏ trứng mở, SFX tháp).
- Buổi sau: M3 task 3.3b Patrol Cruiser.

### 07/11/2026
- Làm được: task 3.2 Kẻ địch tuần tra. Nền chung `EnemyBrain` / `EnemyState` / `TargetSelector` / `SightLine` / `EnemyAnimator` / `EnemyAudio` / `OneShotFlipbook`; Drone (Patrol → Windup → Dive → Recover → Return, nổ khi chạm, nhấp nhô) và Cop (Patrol → Aim → Cooldown, đạn pool `EnemyProjectile`); menu `Build Drone Prefab`, `Build Cop Prefab` (prefab `Drone`, `Cop`, `EnemyBullet`, SO `Enemy_Drone`, `Enemy_Cop`, 3 cue); 3 SFX tự tổng hợp. Thử trong Sandbox: drone lao giết Wren, né drone (drone cắm xuống sàn), echo làm mồi drone; cop đi tuần, bắn, không thấy khác tầng, echo chắn đạn, chạm cop chết, quay lại khi bị áp sau lưng. Bước 3 (DesyncTestRunner 4 tình huống, Profiler GC, EditMode test với `TargetSelectorTests` 7) người làm báo xong, không gửi dòng log. Xong task 3.2.
- Vấn đề gặp phải: drone nổ tại chỗ khi lao (tuyến bay đè lên nền di động Always On của Sandbox; tắt nền khi thử); NullReferenceException mỗi tick ở `EnemyBrain` khi tắt `MovingPlatform` (sửa `SignalReceiver`, xem mục 5); Sandbox quá chật để cảm nhận độ khó, người làm thấy cop khá dễ né (chỉnh ở 3.5).
- Quyết định mới: xem mục 5 (EnemyBrain + hitbox Hazard, TargetSelector, drone nổ khi chạm, drone nhấp nhô, luật cop, pool đạn, thông số trong SO, reset khi rời Ready, SignalReceiver bỏ qua object tắt, SFX kẻ địch).
- Buổi sau: M3 task 3.3 Tháp canh và Egg turret.

### 07/11/2026
- Làm được: task 3.1 MovingPlatform và LaserBarrier. `PlatformPath` + `MovingPlatform` (2 kiểu chạy, Always On, gizmo đường đi), `LaserBarrier` (Invert, tia Unlit nhấp nháy, đèn Glow đỏ), hook `SignalReceiver.OnRunStart`, menu `Build Moving Platform Prefab` và `Build Laser Barrier Prefabs` (prefab `MovingPlatform`, `LaserBarrier`, `LaserBarrier_Horizontal`), 5 sprite tự vẽ. Thử trong Sandbox: echo giữ bệ cho Wren đi thang máy, cần gạt tắt laser, Wren chết / echo tan biến ở laser. `DesyncTestRunner` PASS 0.000 px ở 3 tình huống (echo trên nền chạy vòng; echo 1 giữ bệ + echo 2 đi thang máy; echo qua laser đã tắt và echo chết ở laser, tan biến đúng tick). GC Alloc 0 B. EditMode test xanh, thêm `PlatformPathTests` (7). Xong task 3.1.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (nền kinematic + `PlatformPath`, 2 kiểu nền, hook `OnRunStart`, thông số trên object, laser là vùng Hazard, sprite thay LineRenderer, tạm dùng tiếng cửa).
- Buổi sau: M3 task 3.2 Kẻ địch tuần tra.

### 07/11/2026
- Làm được: Kiểm tra Mốc 2. Player Settings (Company Name, Product Name, Version 0.2.0, Resizable Window); build Windows Release `Builds/M2_Demo`. Chơi thử bản build: menu chính, New Game, 1-1 đến 1-5 qua Next Level, âm thanh, echo F / Q / R, fragment + nhật ký, tạm dừng, cài đặt âm lượng, thoát rồi Continue giữ đúng tiến độ, Alt+Enter và đổi kích thước cửa sổ đều đúng; F3 / F5 không chạy (đúng với Release). `Player.log` không có Exception / Error (chỉ có `Curl error 7` của Unity Cloud). Xong Mốc 2.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (Player Settings, bản Release, bỏ qua Curl error).
- Buổi sau: M3 task 3.1 MovingPlatform và LaserBarrier.

### 07/11/2026
- Làm được: task 2.17 Thế giới sống Khu 1. Bước 1: xe bay `v-red`, `v-yellow`, `v-truck` ở 5 màn Khu 1 và menu chính (`AmbientTrafficSO`, `TrafficSchedule`, `AmbientTraffic`, `MenuTraffic`, menu `Install Flying Traffic`). Bước 2: 11 biển neon nhấp nháy và đèn giao thông đổi màu (`NeonFlickerSO`, `FlickerPattern`, `NeonFlicker`, `SpriteFrameAnimator`, `TrafficLightSO`, `TrafficLightCycle`, menu `Build Neon Sign And Traffic Light Prefabs`); đặt 2–3 biển + 1 đèn mỗi màn. Test EditMode: `TrafficScheduleTests` (7), `NeonPropsTests` (5). Xong task 2.17.
- Vấn đề gặp phải: xe như tăng tốc hoặc đứng im khi camera chạy (chỉnh Follow, xem mục 5); xe ra cùng độ cao (thêm khoảng cách tối thiểu); cảnh báo `SendMessage cannot be called during OnValidate` từ `PixelSpriteFit` (dời sang `EditorApplication.delayCall`); `Traffic` ở MainMenu trống Config sau lần cài đầu (OpenScene dỡ asset vừa tạo; installer nạp lại và tự sửa); biển rộng số lẻ pixel lệch nửa pixel (công thức ở 04).
- Quyết định mới: xem mục 5 (pool xe, sorting xe, Follow 0.5, biển neon, đèn giao thông, Light2D qua Behaviour, đặt tay trong Props).
- Buổi sau: Kiểm tra Mốc 2.

### 06/11/2026
- Làm được: phân tích buổi chơi thử 1 (log CSV + nhận xét, 06 mục 3). Sửa: 1-2 bỏ gai; luật đầu echo chỉ rắn khi echo đứng đất (chặn cách lách 1-4, chơi lại ok); màn Controls ở menu chính và tạm dừng. Hình ảnh: sprite pixel cho gai, cửa, bệ, cần gạt, nút, cổng; mặt đất viền xanh lơ; Global Light 0.7; đèn neon và chữ 19:47 bằng `Add Undercity Lights And Wall Text`; người làm tự vẽ Decor 1-1, 1-3, 1-4, 1-5. Xong task 2.16.
- Vấn đề gặp phải: một số ô mặt tiền bị vẽ lên Ground (rắn): 1-1 khối 3 × 4 ở chỗ xuất phát, 1-4 hai ô đè lên ô bệ, 1-5 khối 2 × 2. Sửa bằng `DecorTileMover` (chuyển sang Decor).
- Quyết định mới: xem mục 5 (luật echo đứng đất, bỏ gai 1-2, Controls, 1 buổi chơi thử, sprite tự vẽ, kẻ địch có tấn công, phân bổ kẻ địch, xe bay, task 2.17).
- Buổi sau: task 2.17 Thế giới sống Khu 1.

### 03/11/2026
- Làm được: `PlaytestLog` (CSV mỗi màn), bảng kết quả ẩn dòng echo ở màn 0 echo (đóng #10), thoại dạy phím + dòng nhắc phím trên HUD, bản build Windows Development `Builds/Playtest_1`. Buổi chơi thử 1: khoảng 21 phút, 5/5 fragment.
- Buổi sau: phân tích log và sửa.

### 02/11/2026
- Làm được: kiểm tra task 2.15 trên GitHub. Code, 4 scene mới, Scene List, `LevelCatalog` (5 màn), 12 `DLG_1-0N` đủ. Thiếu: Docs 01, 02, 03, 04, 08 của 2.15 chưa được chép vào repo (commit Docs chỉ có 06, 07) → bổ sung cùng Docs đầu 2.16. Tilemap Decor của 1-1, 1-3, 1-4, 1-5 trống, chưa có đèn neon, chưa có chữ 19:47 → dời trang trí sang cuối 2.16. Bắt đầu task 2.16 Chơi thử Khu 1.
- Quyết định mới: xem mục 5 (trang trí sau chơi thử).
- Buổi sau: 2.16 bước 2 (log chơi thử + bản build Windows).

### 31/10/2026
- Làm được: task 2.15 Thiết kế màn 1-1 đến 1-5. Giấy: sơ đồ, lời giải, cách lách và thoại cho 4 màn mới (06 mục 3). Code: `LevelDataSO` cho phép 0 echo (`UsesEchoes`), `LevelManager` (F bỏ qua, không hết giờ, không thêm echo), `HudView.SetTimeBarVisible`. Editor: `LevelBlueprint`, `UndercityBlueprints`, `LevelGrayboxBuilder` (EchoGame → Level → Build Graybox Levels). Dữ liệu: `Level_1-1`, `1-3`, `1-4`, `1-5`, 12 `DLG_1-0N_Intro/Terminal/Outro`, `LevelCatalog` 5 màn. Scene `Level_1-1`, `1-3`, `1-4`, `1-5`; Scene List Boot, MainMenu, Level_1-1…1-5. 1-2: gờ 1 ô + dời FRG_02 ra sau điểm xuất phát. Chơi thử cả 5 màn qua được; Next Level nối đúng. Trang trí chưa làm (dời sang 2.16, xem 02/11/2026).
- Vấn đề gặp phải: lần dựng đầu Wren rơi xuyên sàn vì scene copy từ 1-2 giữ hình collider cũ (Composite Collider chưa tính lại trước khi lưu). Sửa: builder gọi `ProcessTilemapChanges()` + `GenerateGeometry()` trước khi lưu. Chơi thử bản đầu thấy Khu 1 dễ → làm lại 1-4 (chồng echo) và siết 1-5.
- Quyết định mới: xem mục 5 (18 màn, màn 0 echo, builder sơ đồ chữ, 1-4 chồng echo, chỗ đặt fragment).
- Buổi sau: M2 task 2.16 Chơi thử Khu 1.

### 31/10/2026
- Làm được: task 2.14 Màn hình kết quả. `UI/Results`: `ResultsPresenter`, `ResultsView`, `ResultsInfo`, `ResultsMath`; Editor `ResultsPrefabBuilder` → `Prefabs/UI/Results` (lồng trong LevelRig, Sort Order 24). `LevelDataSO.outroDialogue` + `DLG_1-02_Outro` (3 câu ARC / Wren); `LevelManager`: `CompletedEchoes`, `BestEchoes`, `IsNewBest`, `RequestRestart()`; state Completed tắt input gameplay. `ResultsTests` 4 xanh (tổng 93). Chơi thử đúng bảng kiểm tra: thoại cuối màn, bảng kết quả, Replay, kỷ lục, Main Menu.
- Vấn đề gặp phải: không. Chưa thử được Next Level vì catalog mới có 1-2.
- Quyết định mới: xem mục 5 (chờ rồi thoại cuối màn, không tạm dừng khi hiện bảng, Completed tắt input + Replay, nội dung bảng, builder tự lồng).
- Buổi sau: M2 task 2.15 Thiết kế màn 1-1 đến 1-5.

### 30/10/2026
- Làm được: task 2.13 Save và menu. `Core/Save`: `SaveData` v2 (`LevelRecords`, `Settings`), `LevelRecord`, `SettingsData`; `Core/Settings/GameSettings`; `AudioService.SetVolume` tương đối với mixer; `Bootstrapper` áp cài đặt, First Scene = `MainMenu`. `Gameplay/Level`: `LevelCatalogSO` (`Data/Levels/LevelCatalog`), `LevelProgress`, `LevelDataSO.sceneName`; `LevelManager` ghi kỷ lục, nghe `EVT_PauseToggled`. Input map `Menu`. `UI/Menu`: `MenuRow`, `MenuScreen`, `MenuMath`, `MenuBackdrop`, `SettingsMenu`, `PauseMenuPresenter`, `MainMenuPresenter`, `LevelSelectMenu`; Editor `MenuBuildKit`, `PauseMenuPrefabBuilder`, `MainMenuSceneBuilder` → `Prefabs/UI/PauseMenu` (lồng trong LevelRig), `Scenes/MainMenu`. EventSystem trong `Services` của Boot. Scene List: Boot, MainMenu, Level_1-2. 4 SFX UI + 4 cue. `ProgressTests` 8 + `MenuTests` 3 xanh. Chơi thử đúng bảng kiểm tra (tạm dừng, nhật ký, cài đặt nhớ sau khi thoát, menu chính, chọn màn, Continue / New Game, kỷ lục).
- Vấn đề gặp phải: lần đầu dựng MainMenu, `MainMenuPresenter` và `LevelSelectMenu` báo thiếu reference (menu không hiện); gán lại tay rồi chạy đúng. Chưa thử được màn bị khoá vì catalog mới có 1-2 (luật đã có EditMode test).
- Quyết định mới: xem mục 5 (không lưu màn đã mở, save v2, kỷ lục khi chạm cổng, âm lượng tương đối, lưu cài đặt khi đóng, menu tạm dừng + map Menu + EventSystem, nút menu, `MenuRow`, builder).
- Buổi sau: M2 task 2.14 Màn hình kết quả.

### 30/10/2026
- Làm được: task 2.12 Memory Fragments. `Core/Save`: `SaveData`, `ISaveService`, `JsonSaveService` (đăng ký trong `Bootstrapper`); `Gameplay/Narrative`: `MemoryFragmentSO`, `MemoryFragmentCatalogSO`, `FragmentEventChannelSO`, `MemoryFragment`; `UI/Journal`: `JournalPresenter`, `JournalView`, `JournalMath`; Editor: `MemoryFragmentPrefabBuilder`, `JournalPrefabBuilder`, `SaveMenu` → `Prefabs/Narrative/MemoryFragment`, `Prefabs/UI/Journal` (lồng trong LevelRig). Input: Gameplay `OpenJournal`, map `Journal`; `LevelManager` nghe `EVT_JournalToggled`, đếm lớp phủ. Layer `Pickup` (13). Kênh `EVT_FragmentCollected`, `EVT_JournalToggled`; `FRG_01`–`FRG_05` + `FragmentCatalog`; 4 sprite + hạt; 2 SFX + 4 cue. Level_1-2 có fragment "My Sister". `SaveTests` 7 + `JournalTests` 3 xanh. Chơi thử đúng bảng kiểm tra.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (save ở 2.12, lưu ngay khi nhặt, ghi save an toàn, layer Pickup, nhật ký tạm dừng + map Journal, fragment đã nhặt hiện mờ, 5 trang nháp, builder).
- Buổi sau: M2 task 2.13 Save và menu.

### 30/10/2026
- Làm được: task 2.11 Terminal và hội thoại. `Gameplay/Narrative`: `SpeakerSO`, `DialogueLine`, `DialogueSO`, `DialogueEventChannelSO`, `TerminalTrigger`, `LevelIntroDialogue`; `UI/Dialogue`: `DialoguePresenter`, `DialogueView`, `DialogueMath`; Editor: `DialogueBoxPrefabBuilder`, `TerminalPrefabBuilder` → `Prefabs/UI/DialogueBox` (lồng trong LevelRig cùng object `LevelDialogue`), `Prefabs/Narrative/Terminal`. Input map `Dialogue`; `LevelManager.SetPaused` / `IsPaused`; `LevelDataSO.introDialogue`. Kênh `EVT_DialogueRequested`, `EVT_DialogueToggled`; `SPK_ARC`, `SPK_Wren`; `DLG_1-02_Intro`, `DLG_1-02_Recorder`; 2 SFX + 3 cue; font Tiny5 + `fnt_Tiny5`. Level_1-2 có đoạn mở đầu và một terminal. `DialogueTests` 6 test xanh. Chơi thử đúng bảng kiểm tra; echo lệch 0 px; GC Alloc 0 B khi chữ chạy.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (tạm dừng khi đọc, map Dialogue, terminal chỉ cho Wren, font Tiny5, chân dung ARC, nhịp dấu câu, đoạn mở đầu trong LevelData, builder).
- Buổi sau: M2 task 2.12 Memory Fragments.

### 30/10/2026
- Làm được: task 2.10 HUD. `UI/Hud`: `HudPresenter`, `HudView`, `HudMath`; `UI/Common/PixelCanvasScaler`; `Editor/UI/HudPrefabBuilder` (menu EchoGame → UI → Build HUD Prefab) → `Prefabs/UI/Hud` lồng trong LevelRig và thêm vào Sandbox. `LevelManager.RunTimeLeft`. Sprite `spr_ui_echo_full` / `_empty`; font Silkscreen + `fnt_Silkscreen`; TMP Essential Resources. Debug overlay xuống góc dưới trái. `HudTests` 11 test xanh. Chơi thử Sandbox (3 echo) và Level_1-2: tên màn, ô echo, nhấp nháy FIFO, Q / R, thanh thời gian, đổi kích thước cửa sổ đều đúng. Echo lệch 0 px; GC Alloc 0 B.
- Vấn đề gặp phải: nút Generate Font Atlas bị khoá khi chưa import TMP Essential Resources.
- Quyết định mới: xem mục 5 (MVP, Canvas Overlay phóng nguyên, nhấp nháy echo cũ nhất, thanh thời gian, font Silkscreen, PPU 100 cho UI, builder, vị trí debug overlay; Music −3.5 dB từ 2.9).
- Buổi sau: M2 task 2.11 Terminal và hội thoại.

### 29/10/2026
- Làm được: task 2.9 Âm thanh. Core/Audio: `IAudioService`, `AudioService` (pool 24, crossfade nhạc, pan theo màn hình), `AudioCueSO`, `AudioChannel` / `AudioBus`, `AudioMath`; `Bootstrapper` đăng ký Audio. Mixer `mx_Main` (Music, SFX → Echo, UI; 4 tham số expose). `CharacterAudio` (Wren + Echo), `SignalAudio` (4 prefab giải đố), `LevelAudio` (LevelRig), `LevelDataSO.music`; motor thêm `OnJumped` / `OnLanded`; `SignalReceiver.OnActiveChanged`. 18 SFX + 17 cue; nhạc Khu 1 streaming. `AudioTests` 7 test xanh. Desync 20 lần PASS 0.000 px; GC Alloc 0 B khi chơi.
- Vấn đề gặp phải: gói `.unitypackage` đầu tiên thiếu mục thư mục cha nên Unity 6 không mở được (NullReferenceException), đã tạo lại. Nhạc mặc định át tiếng chân, đã hạ.
- Quyết định mới: xem mục 5 (SFX tự tổng hợp, AudioService, pan, nhóm Echo, random riêng, nhạc trong LevelData, mix mặc định, thanh âm lượng ở 2.13).
- Buổi sau: M2 task 2.10 HUD.

### 29/10/2026
- Làm được: task 2.8 Boot và chuyển cảnh. Core: `ServiceLocator`, `ISceneService` + `SceneService` (fade đen 0.35 s), `Bootstrapper`; scene `Boot` (BootCamera, Services, FadeCanvas); Scene List = Boot, Level_1-2. Editor `PlayFromBoot` (Play ở scene nào cũng qua Boot, menu bật/tắt). Lượt đầu chờ fade; F5 (Dev) tải lại scene. `ServiceLocatorTests` 4 test xanh. Desync 20 lần PASS 0.000 px, cả sau F5.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (Service Locator, Play From Boot, First Scene tạm, lượt đầu chờ fade, F5).
- Buổi sau: M2 task 2.9 Âm thanh.

### 29/10/2026
- Làm được: task 2.7 Gizmo tín hiệu. `Editor/Puzzle/SignalLinkGizmos` (mũi tên, nhãn luật + số nguồn bật, làm nổi đường đang chọn, cảnh báo đỏ khi nối sai); `SignalReceiver` thêm `SourceCount`, `GetSource`, `Logic`, bỏ `OnDrawGizmos`. Đã thử ở Sandbox_Movement và Level_1-2.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (gizmo trong Editor, cách vẽ).
- Buổi sau: M2 task 2.8 Boot và chuyển cảnh.

### 29/10/2026
- Làm được: task 2.6 Giải đố Khu 1 còn lại. `IInteractable`, `CharacterInteractor` (gắn Wren + Echo), `CharacterMotor.OnInteractPressed`; `Lever` + prefab; `ButtonTimer`, `TimedButton` + prefab (thanh đếm giờ); `ButtonTimerTests` (6 test); layer `Interactable` = 12; Sandbox có Lever và TimedButton nối vào Door (Logic_Or). Desync test PASS.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (tương tác, vật gần nhất, luật nút hẹn giờ).
- Buổi sau: M2 task 2.7 Gizmo tín hiệu.

### 27/10/2026
- Làm được: task 2.5 Ánh sáng và hậu kỳ. `vol_Undercity` (Bloom, Vignette) + Global Volume trong LevelRig, Post Processing trên Main Camera; tách Global Light 2D / Background Light 2D; `Aura Light` trên Wren, `Glow Light` trên Echo, `Gate Light` trên ExitGate; prefab `NeonLight` (`Prefabs/Environment`), đèn neon trong `Background_Undercity` và đèn cửa cuốn trong Level_1-2; `vol_RunEnd` + `RunEndFx` (chromatic aberration khi hết lượt). Desync test PASS.
- Vấn đề gặp phải: đèn neon target `Default` không sáng biển BAR/HOTEL vì biển nằm trên ảnh nền (layer `Background`) — sửa: đèn làm con của lớp nền, target `Background`.
- Quyết định mới: xem mục 5 (hai Global Light, đèn neon trong nền, bloom, RunEndFx, light texture scale).
- Buổi sau: M2 task 2.6 Giải đố Khu 1 còn lại.

### 27/10/2026
- Làm được: task 2.4 Hình ảnh echo. `EchoSprite.hlsl` + `sg_EchoGlitch` (Sprite Unlit, Custom Function) + `mat_EchoGlitch` gán cho prefab Echo; sprite Wren Full Rect; `EchoVanishEffect` (bóng dissolve), `EchoManager.OnEchoRemoved`, `EchoController.Renderer`. Chơi thử: echo tan biến khi chạm nguy hiểm, Q, R, FIFO. Desync test PASS.
- Vấn đề gặp phải: menu tạo nằm ở Create → Shader Graph (không phải Create → Shader); cảnh báo 2D SRP Batcher do `_TexelSize` (chấp nhận).
- Quyết định mới: xem mục 5 (shader Unlit, HLSL, dissolve theo pixel, bóng tan biến, SRP Batcher).
- Buổi sau: M2 task 2.5 Ánh sáng và hậu kỳ.

### 27/10/2026
- Làm được: task 2.3 Camera. Pixel Perfect 384 × 216; `FollowCamera` (Position Composer, Pixel Perfect, Confiner 2D, Impulse Listener) trong LevelRig; layer `CameraBounds` + object `CameraBounds` trong Level_1-2; `CameraRig` (cắt camera khi reset, rung khi chết); Level_1-2 thêm hành lang trái. Chơi thử: camera theo Wren, dừng ở biên, parallax trôi đúng, câu đố với echo vẫn qua được.
- Vấn đề gặp phải: Screen Position Y của Cinemachine 3 tính theo màn hình (âm = lên trên); Lens 13.79 làm Confiner ghim camera vào tâm khung, chỉ chạy đúng khi chọn FollowCamera trước khi Play (sửa: Lens Orthographic Size = 6.75).
- Quyết định mới: xem mục 5 (độ phân giải, camera, CameraRig, Level_1-2).
- Buổi sau: M2 task 2.4 Hình ảnh echo.

### 26/10/2026
- Làm được: task 2.2 Tilemap Khu 1. Sorting Layer Background / Foreground; palette `pal_Undercity`; Rule Tile `tile_undercity_ground`; công cụ Swap Tile, đổi Level_1-2 sang tile thật; Tilemap `Decor`; `ParallaxLayer` + prefab `Background_Undercity` 3 lớp. Chơi thử Level_1-2 với echo: bình thường.
- Vấn đề gặp phải: nền đen trong Game view vì `Global Light 2D` chỉ chiếu layer `Default` (sửa: Target Sorting Layers = All trong prefab LevelRig).
- Quyết định mới: xem mục 5 (Rule Tile, Decor, Swap Tile, parallax).
- Buổi sau: M2 task 2.3 Camera.

### 26/10/2026
- Làm được: task 2.1 Animation nhân vật. Pivot sprite Wren, object con `Visual` trong prefab Wren và Echo, collider 0.75 × 2.875; 5 clip + `ac_Wren`; `CharacterAnimator`; Hurt khi chết; sửa #4 trong `RestoreSnapshot`. Chơi thử Level_1-2: Wren và echo chạy, nhảy, rơi, quay mặt đúng; Wren đứng được trên đầu echo. Desync test PASS.
- Vấn đề gặp phải: clip tạo mới mặc định 60 samples nên animation chạy quá nhanh (sửa: đặt Samples trước rồi thả lại sprite; Idle 8, Run 12, Jump 12).
- Quyết định mới: xem mục 5 (kích thước collider, pivot, animation theo motor, sửa #4).
- Buổi sau: M2 task 2.2 Tilemap Khu 1. Nhắc: task 2.3 quyết định lại độ phân giải 320 × 180.

### 25/10/2026
- Làm được: Kiểm tra Mốc 1. Prefab `Wren` (Prefabs/Player), `PressurePlate`, `Door` (Prefabs/Puzzle, Door đổi sang layer `Ground`), `LevelRig` (Prefabs/Level); `Level_1-2` (Data/Levels: id `1-02`, "First Echo", 1 echo, par 1); scene `Levels/Level_1-2` dựng bằng Tilemap. Chơi thử: không qua được cửa nếu không có echo; đứng trên bệ, bấm F, lượt 2 echo giữ bệ, Wren qua cửa → `Completed`.
- Vấn đề gặp phải: prefab PressurePlate/Door của task 1.11 chưa từng được lưu; Grid tạo từ Hierarchy nằm ở tâm Scene view thay vì (0, 0) nên lưới lệch camera (sửa: Reset Grid, bật Preferences → Scene View → Create Objects at Origin).
- Quyết định mới: xem mục 5 (LevelRig chứa Wren, graybox bằng Tilemap).
- Buổi sau: M2 task 2.1 Animation nhân vật.

### 25/10/2026
- Làm được: task 1.13 Kiểm tra desync và chốt luật (`DesyncTestRunner` trong Sandbox, `RunEndReason.DebugReplay`; `EchoPlatform` + `EchoPlatformRules`, `IMovingGround`, motor bỏ qua mặt đất bị ignore và chạy theo mặt đất di chuyển; layer `EchoPlatform` 10). Test desync PASS 20/20, lệch 0.000 px: lượt 621 tick (bệ + cửa), lượt chết vì gai (tan biến đúng tick), lượt Wren đứng lên echo 1 (echo 2 lặp lại, 200 tick).
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (không snapshot, echo rắn từ phía trên, echo chỉ đứng lên echo cũ hơn).
- Buổi sau: kiểm tra Mốc 1 (màn 1-2 graybox).

### 25/10/2026
- Làm được: task 1.12 Nguy hiểm và cái chết (layer `Hazard`, `HazardSensor` trên Wren và prefab Echo, component `Hazard`, prefab `Spike` / `Pit` trong `Prefabs/Hazards`; `EchoController.Vanish()`, `EchoManager.OnEchoVanished`; overlay hiện `vanished`; `EchoDriftProbe` so vị trí + tick lúc chết với lúc echo tan biến; bỏ `KillZoneTest`). Trong Sandbox: chạm gai hoặc rơi vực → Wren chết, thành echo; echo tan biến đúng tick Wren chết (vd. tick 441 = 441, lệch 0.000 px); lượt sau echo hiện lại; thử cả F, Q, R, nhiều echo và echo đang đè bệ.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (HazardSensor, echo tan biến, kích thước gai).
- Buổi sau: task 1.13 Kiểm tra desync và chốt luật.

### 24/10/2026
- Làm được: task 1.11 Tín hiệu cơ bản (`SignalSource`, `SignalReceiver`, `ActivationLogicSO` + AND / OR / TOGGLE và asset `Logic_*`, `PressurePlate`, `Door`, `ExitGate`; `LevelManager` thêm state Completed, Wren thêm state Finished; `EVT_LevelCompleted`; prefab trong `Prefabs/Puzzle`). EditMode `ActivationLogicTests` 5 test xanh. Trong Sandbox: echo giữ bệ, cửa mở, Wren đi qua chạm cổng → `Run 2: Completed`. Đã thử reset khi chết, Q, R, TOGGLE và AND với echo.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5 (tín hiệu, bệ kiểm tra mỗi tick, cổng thoát).
- Buổi sau: task 1.12 Nguy hiểm và cái chết.

### 24/10/2026
- Làm được: task 1.10 EchoManager (`EchoFactory` + Object Pool, `EchoManager` FIFO theo `maxEchoes`, Q xoá echo mới nhất, R chơi lại; `RunEndReason` thêm `DeleteEchoPressed` / `RestartPressed`; `EVT_EchoCountChanged`; overlay hiện danh sách echo; prefab Echo màu xanh lơ). Thử trong Sandbox với maxEchoes = 3: lượt thứ 4 thay echo cũ nhất, pool giữ đúng 3 object; Q, R, chết và R lúc đang chết đều đúng; echo mới nhất lệch 0.000 px.
- Vấn đề gặp phải: không có.
- Quyết định mới: xem mục 5 (luật Q / R, slot + pool, màu echo).
- Buổi sau: task 1.11 Tín hiệu cơ bản.

### 24/10/2026
- Làm được: task 1.9 Vòng đời lượt (IResettable, ResetRegistry, LevelDataSO + `Level_Test_Sandbox`, LevelManager với state Loading / Ready / Running / EndingRun / Resetting, EVT_RunStarted / EVT_RunEnded; PlayerController reset về điểm xuất phát; EchoDriftProbe thay RecordingTestDriver; overlay hiện `Run N: <state>`). EditMode test ResetRegistryTests 5 test xanh. Bấm F, chết, hết giờ: Wren về điểm xuất phát, echo phát lại lượt vừa xong cùng lúc; echo lệch 0.000 px (cả khi chết).
- Vấn đề gặp phải: sau reset, Wren hiện state Fall 1 tick rồi mới Idle (motor chỉ tính lại `IsGrounded` ở tick kế tiếp). Không ảnh hưởng gameplay; xem mục 7, #4.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.10 EchoManager.

### 24/10/2026
- Làm được: task 1.8 Debug overlay (map `Dev` + F3, `InputReaderSO` thêm `IDevActions`, `DebugOverlay` trong Sandbox_Movement). Overlay hiện Run, Tick, Commands, Player, Echo; F3 bật/tắt, vẫn chạy khi Wren chết.
- Vấn đề gặp phải: lượt kết thúc do chết, `RecordingTestDriver` báo echo lệch 1.536 px. Nguyên nhân là cách đo của Sandbox: vị trí Wren được chụp ngay trong callback va chạm, còn echo chạy thêm tick chứa command Stop lúc chết (lượt kết thúc bằng F vẫn lệch 0.000 px). Xem mục 7, #3.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.9 Vòng đời lượt.

### 24/10/2026
- Làm được: task 1.7 Phát lại (MotorSnapshot, RecordingPlayback, EchoController, prefab Echo; layer Player / Echo; RecordingTestDriver phát lại lượt vừa xong trên echo). EditMode test RecordingPlaybackTests 8 test xanh. Bấm F: echo lặp lại đúng đường đi, dừng lệch 0.000 px so với Wren (lượt 260 tick).
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.8 Debug overlay.

### 24/10/2026
- Làm được: task 1.6 Ghi lại (ICommandSource, TimedCommand, Recording, CommandRecorder; RecordingTestDriver trong Sandbox_Movement; EditMode test RecordingTests, 16/16 xanh). Bấm F hoặc chết in số command và tick cuối (vd. 10 command, tick cuối 219, 4.40s).
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.7 Phát lại.

### 24/10/2026
- Làm được: task 1.5 PlayerController (PlayerController, PlayerState + 5 state, EVT_PlayerDied). Thay MotorTestDriver; thử trong Sandbox_Movement bằng PlayerStateDebugView (đổi màu theo state) và KillZoneTest (Dead). Điều khiển như 1.4, Dead in đúng một lần và khoá input.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.6 Ghi lại.

### 24/10/2026
- Làm được: task 1.4 CharacterMotor (PlayerMovementSO, CharacterMotor, MotorTestDriver tạm trong Sandbox_Movement). Chạy, nhảy cao theo giữ phím, coyote, buffer đều chạy mượt; chỉnh SO lúc Play có hiệu lực ngay.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.5 PlayerController.

### 24/10/2026
- Làm được: task 1.3 Command (IControllable, ICommand, Move / JumpPress / JumpRelease / Interact) và EditMode test CommandTests.
- Vấn đề gặp phải: không.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.4 CharacterMotor.

### 23/10/2026
- Làm được: task 1.2 Input (EchoInputActions, InputReaderSO, InputReaderTestLogger trong Sandbox_Movement). Bàn phím in đúng 7 hành động.
- Vấn đề gặp phải: lỗi "Destroy may not be called from edit mode" (sửa bằng DestroyImmediate ngoài Play mode); action không bật khi Play do tắt Domain Reload.
- Quyết định mới: xem mục 5.
- Buổi sau: task 1.3 Command.

### 23/10/2026
- Làm được: task 1.1 Event Channel (Void / Int / Bool), test gửi/nhận trong Sandbox_Movement.
- Vấn đề gặp phải: không.
- Quyết định mới: không.
- Buổi sau: task 1.2 Input.

### 23/10/2026
Pixel Perfect dùng Upscale Render Texture + Windowbox — giữ pixel đồng nhất cho sprite, light, bloom; xem lại ở task 2.3 khi gắn Cinemachine.

```
### dd/mm/yyyy
- Làm được:
- Vấn đề gặp phải:
- Quyết định mới (nếu có, chép vào mục 5):
- Buổi sau:
```

## 7. Lỗi và việc tồn đọng

| # | Mô tả | Mức độ | Trạng thái |
|---|---|---|---|
| 1 | `EchoGame.Editor.asmdef` exclude Editor thay vì include Editor | Trung bình | Đã sửa 23/10/2026 |
| 2 | Chưa test binding tay cầm trên thiết bị thật (không có tay cầm) | Thấp | Mở |
| 3 | Sandbox đo lệch echo sai 1 tick khi lượt kết thúc do chết (vị trí Wren chụp trong callback va chạm, echo chạy thêm tick của command Stop). Task 1.9: `LevelManager` kết thúc lượt và so vị trí ở cùng một tick | Thấp | Đã sửa 24/10/2026 (task 1.9, đo lại 0.000 px) |
| 4 | Sau reset (và lúc vào màn), Wren ở state Fall 1 tick trước khi về Idle vì `IsGrounded` chỉ được tính lại trong `FixedUpdate` của motor. Sửa khi làm animation (task 2.1), vd. lưu `IsGrounded` trong `MotorSnapshot` | Thấp | Đã sửa 26/10/2026 (task 2.1: `RestoreSnapshot()` kiểm tra mặt đất ngay; lúc vào màn Wren chưa reset nên vẫn có thể Fall 1 tick đầu tiên, không thấy được) |
| 5 | Echo bị thay (FIFO), bị xoá (Q / R) hoặc chạm nguy hiểm (`Vanish()`) biến mất ngay, chưa có hiệu ứng tan biến (GDD 4.3, 4.5). Làm cùng shader echo (`sg_EchoGlitch`) ở giai đoạn art / juice | Thấp | Đã sửa 27/10/2026 (task 2.4: EchoVanishEffect).|
| 6 | Cửa đóng khi có nhân vật đứng trong khung cửa: vật lý đẩy nhân vật ra theo hướng khó đoán (vẫn tất định). Quyết định khi thiết kế màn thật: chặn cửa đóng khi có người, hoặc giết như bị kẹp | Thấp | Mở |
| 7 | Chưa có prefab `LevelRig` (LevelManager + camera + cổng thoát) theo 04 mục 6; `ExitGate` trong scene phải tự gán `LevelManager`. Làm khi dựng màn 1-2 thật | Thấp | Đã sửa 25/10/2026 (prefab `LevelRig`, chứa cả Wren và ExitGate) |
| 8 | Bệ `EchoPlatform` đi theo vị trí dự đoán của echo; tick echo va vào tường / đáp đất, bệ lệch 1 tick rồi bắt kịp (Wren đang đứng trên có thể rung nhẹ). Chưa thử Wren bị kẹp giữa echo đang nhảy lên và trần. Xem lại khi có level thật | Thấp | Mở |
| 9 | Màn 1-2 chỉ rộng 1 màn hình, camera đứng yên nên parallax mới thử bằng cách kéo camera tay. Kiểm tra lại khi Cinemachine theo Wren (task 2.3) | Thấp | Mở | Đã sửa 27/10/2026 (task 2.3: Level_1-2 rộng 33 ô, camera theo Wren, parallax trôi đúng)
| 10 | Bảng kết quả màn 1-1 (0 echo) vẫn hiện `ECHOES USED 0 / PAR 0 ON PAR` và `BEST 0`; có thể ẩn hai dòng này khi màn không có echo | Thấp | Đã sửa 03/11/2026 (task 2.16: `ResultsView.ShowEchoLines`) |
| 11 | Menu chọn màn dựng sẵn 14 dòng (`MainMenuSceneBuilder.LevelRowCount`); game giờ có 18 màn. Đổi thành 18 và dựng lại MainMenu khi catalog vượt 14 màn (M3) | Trung bình | Đã sửa 14/11/2026 (task 3.7: 18 dòng, hiện 14, cuộn) |
| 12 | Luật đầu echo chỉ rắn khi đứng đất (2.16) mới được chơi lại bằng tay; chưa chạy `DesyncTestRunner` đo 0 px và Profiler GC với luật mới | Thấp | Mở |
| 13 | Chó robot, cua máy, robot bay trắng (video demo Ansimuz) không có trong Warped City 1 và 2. Nếu muốn dùng: mua gói đầy đủ, kiểm tra giấy phép, thêm vào 05 | Thấp | Mở |
| 14 | Sprite "tiếng vọng lạ" chạy ở nền màn 1-3 (đề xuất ở 06, cần vẽ sprite riêng); không làm trong 2.17 | Thấp | Mở |
| 15 | Nền di động không chống ép: nền đẩy Wren / echo vào tường hoặc trần sẽ đẩy xuyên qua. Hiện chặn bằng luật thiết kế ở 06 mục 1; nếu màn nào cần thì thêm "bị ép = chết" | Thấp | Mở |
| 16 | Kẻ địch đi / lao qua laser không bị phá (GDD 7 có nhắc "đi vào laser"). Thêm khi một màn cần: kẻ địch kiểm tra overlap với laser đang bật | Thấp | Mở |
| 17 | Độ khó drone / cop (tầm nhìn, thời gian báo trước, tốc độ đạn) mới thử trong Sandbox chật; người làm thấy cop khá dễ né. Chỉnh `Enemy_Drone` / `Enemy_Cop` khi dựng 2-4, 2-5 (3.5) | Thấp | Đã xử lý 13/11/2026 (3.5: giữ số mặc định; độ khó chỉnh bằng cách đặt: cop tuần tra có chỗ trú, thêm drone) |
| 18 | Cop không có trọng lực và không tự dừng ở mép sàn; đi ra khỏi sàn thì lơ lửng. Chặn bằng luật đặt ở 04 / 06 | Thấp | Mở |
| 19 | Độ khó tháp canh / egg turret (nhịp 2 s, báo trước 0.4 / 0.6 s, tốc độ đạn 8 / 7) mới thử trong Sandbox; chỉnh `Enemy_Turret` / `Enemy_EggTurret` khi dựng 2-2, 3-1, 3-2 (3.5, 3.7) | Thấp | Đã xử lý 14/11/2026 (3.7: chơi thử 3-1, 3-2, 3-5 ổn với số mặc định; độ khó chỉnh bằng cách đặt) |
| 20 | Patrol Cruiser: chưa thử echo đứng cao hơn Wren trong cùng cột hứng bom (Sandbox chỉ có sàn phẳng; code chắn giống tháp canh, đã thử ở 3.3). Thử và chỉnh độ khó (`Enemy_Cruiser`: bay 3 ô/s, nhịp 1 s, báo trước 0.4 s, bom 8 ô/s) khi dựng 3-3 (3.7) | Thấp | Đã thử 14/11/2026 (3-3: bom trúng tiếng vọng trên, tiếng vọng dưới sống; giữ số mặc định) |
| 21 | Tháp tròn Khu 2: Wren chưa xuống xuyên qua mái một chiều được (không có phím xuống); trang trí riêng từng màn Khu 2 (biển neon WC2, đèn giao thông, xe bay nền Khu 2) làm ở 3.5 khi chốt bố cục | Thấp | Mở (trang trí xong 13/11/2026 ở 3.5; còn thiếu phím xuống qua mái, chưa màn nào cần) |

| 22 | Nhật ký (J) dựng sẵn 13 dòng (`JournalPrefabBuilder.RowCount`) nhưng `FragmentCatalog` có 19 mảnh (từ 3.7: 17): mảnh 14 trở đi không hiện, Console báo cảnh báo. Khung 176 px không chứa 19 dòng 10 px: cần cuộn như menu chọn màn (`MenuMath.FirstVisibleRow`) rồi dựng lại prefab Journal (giữ override trong LevelRig) | Trung bình | Đã sửa 17/11/2026 (task 3.9: nhật ký cuộn 13 dòng trên 19 trang, thêm mũi tên bằng menu Add Journal Scroll Arrows, không dựng lại prefab) |
| 23 | Ô `Catalog` của `MainMenuPresenter` (gốc `MainMenu`) và `LevelSelectMenu` (`MainMenu/Frame/LevelSelect`) trong `MainMenu.unity` trống (`{fileID: 0}`) từ commit 3.7 (3e167d2): về menu báo lỗi `... needs ...`. Không thấy lúc kiểm tra 3.7 vì chỉ chơi từ scene màn | Trung bình | Đã sửa 16/11/2026 (người làm kéo lại `LevelCatalog`, commit `MainMenu.unity` cùng task 3.8). Khi kiểm tra task có dựng lại MainMenu: xem cả hai ô này |
| 24 | Mốc sao (`Gold / Silver / Bronze Time`) của 20 màn là số tạm theo par (4.4b), chưa đo lời giải thật; 3-F lưu sao nhưng không có bảng kết quả để thấy | Trung bình | Đã sửa 28/11/2026 (task 4.5: mốc thật từ lượt chơi người làm, bảng ở 06; 3-F vẫn không có bảng kết quả, sao chỉ thấy ở menu chọn màn: chấp nhận) |
| 25 | 3-6 (sau khi sửa trần) và 3-7 chưa ai qua trọn màn từ khi dựng ở 3.7b; mốc sao hai màn này là ước lượng | **Cao** | Đã xử lý 28/11/2026 (5.1: người làm qua cả 3-6 và 3-7 trong bản Release theo lời giải par; mốc sao hai màn vẫn là ước lượng, chỉnh khi có góp ý) |
| 26 | Log chơi thử: dòng `exit` có `level_s` âm (vd. −1429) khi dừng Play trong Editor lúc cảnh quay xem trước / time scale 0 | Thấp | Mở: chỉ ảnh hưởng cột `level_s` của dòng exit, Balance Table không dùng |
