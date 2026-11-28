# 06 — Thiết kế màn chơi

> Phiên bản: v0.3.11 — 28/11/2026 (task 4.5: mốc sao thật từ lượt chơi của người làm; 3-2 par 3, 3-3 par 2; sửa lối vào hầm 3-6, bậc lên fragment 3-5). Trước đó v0.3.10 — 23/11/2026 (task 4.4b: mốc sao mỗi màn, tỉ lệ 1 : 2 : 3.4). Trước đó v0.3.9 — 23/11/2026 (task 4.1c: cổng thoát cao 3.5 ô; phòng cổng 3-1 cao 4 ô; cổng 2-6 dời 0.5 ô). Trước đó v0.3.8 — 17/11/2026 (task 3.9: 2-7 đổi tên thành Last Roof, graffiti 2-3 / 2-5 / 2-7 / 3-7; 3-F Chronos Core thiết kế, chơi thử, trang trí và đoạn kết ở 3.8; 3-6, 3-7 thiết kế, chơi thử và trang trí ở 3.7b; Khu 1 thiết kế ở task 2.15, chơi thử, sửa và trang trí ở 2.16; tổng 20 màn chính + khu thử thách (3.7); phân bổ kẻ địch Khu 2–3; quy tắc đặt drone và cop (3.2), tháp canh và egg turret (3.3), Patrol Cruiser (3.3b); Khu 2 thiết kế, chơi thử và trang trí ở 3.5; phong cách Khu 3 ở 3.6; Khu 3 thiết kế, chơi thử và trang trí 3-1 … 3-5 ở 3.7)
> Tên màn hiển thị trong game bằng tiếng Anh.
> Khu thử thách cũ đổi thành Chương 2 (mốc M6 ở 08, thế giới Super Grotto Escape), thiết kế sau khi Chương 1 phát hành.

---

## 1. Nguyên tắc thiết kế

1. **Mỗi màn một ý tưởng.** Một cơ chế mới hoặc một cách dùng mới của cơ chế cũ.
2. **Giới thiệu → kiểm tra → biến tấu.** Màn đầu dạy an toàn, màn sau kiểm tra, màn sau nữa thêm một biến số.
3. **Nhìn là hiểu.** Người chơi thấy được toàn bộ câu đố (hoặc gần hết) ngay khi vào màn.
4. **Par hợp lý.** Par = số tiếng vọng tối thiểu. Thiết kế để giải được với par, và vẫn giải được (vụng hơn) với số tiếng vọng tối đa. Mỗi màn ghi rõ các cách "lách" với ít tiếng vọng hơn và kiểm tra chúng không qua được.
5. **Kích thước nhỏ.** Một màn rộng 1–3 màn hình (1 màn hình = 24 × 13.5 tile ở 384 × 216; màn nhỏ nhất 24 × 14 tile để camera không lộ ra ngoài). Ngoại lệ: màn khó 3-6, 3-7 và khu thử thách được dài hơn (3-6 rộng khoảng 6 màn hình, 3-7 cao khoảng 4.5 màn hình).
6. **Kể chuyện qua môi trường.** Mỗi màn có ít nhất một chi tiết cốt truyện: terminal, chữ trên tường, hoặc Memory Fragment.
7. **Memory Fragment là thử thách phụ.** Đặt ở chỗ phải khám phá hoặc phải dùng cơ chế theo cách khác đường chính (vd. tiếng vọng đứng trên chỗ cao hơn), không chặn đường chính.

**Số liệu dùng khi thiết kế** (`PlayerMovement`, prefab Wren): Wren rộng 0.75, cao 2.875 ô (lối đi cao ≥ 3 ô); nhảy cao nhất 3.5 ô (bậc 3 ô leo được, 4 ô thì không); nhảy xa khoảng 5 ô khi chạy hết tốc (hố 4 ô dễ, cách ≥ 7 ô là không qua); đứng trên đầu tiếng vọng +2.875 ô (với tới khoảng 6.4 ô so với chân tiếng vọng, hai tiếng vọng chồng nhau khoảng 9.25 ô); chạy 7 ô/giây; nút hẹn giờ mặc định 3 giây.

**Cổng thoát (4.1c):** 1.75 × 3.5 ô, chân trên sàn, tâm ở giữa ô `X`. Chừa **4 hàng trống** trên ô `X` ở cột `X` và hai cột kề (cổng lấn 0.375 ô sang mỗi bên); trong khe 2 ô sát cửa / tường thì đặt `ExitOffsetX = 0.5` trong sơ đồ để cổng nằm giữa khe. Builder báo lỗi nếu cổng đè lên thứ gì.

**Mốc sao (4.4b, chốt ở 4.5):** mỗi `Level_*` có `Gold / Silver / Bronze Time` (giây, thời gian giải cả màn, cộng mọi lượt kể cả R). Luật (`StarRating.SuggestTimes`): **vàng = lời giải gọn nhanh nhất × 1.25** (lời giải gọn = các lượt từ lần R cuối tới khi qua màn), **bạc = 2 × vàng**, **đồng = 3.4 × vàng nhưng ít nhất vàng + 120 s**, tất cả làm tròn lên 5 s. Đo và sửa bằng EchoGame → Level → **Balance Table** (đọc log chơi thử; nút Stars áp luật). Số hiện tại (vàng / bạc / đồng, giây) đo từ lượt chơi của người làm 25/11/2026; 2-4 lấy lời giải par (khoảng 30 s) chứ không lấy mẹo né drone; 3-6, 3-7 ước lượng (khoảng 100 s, chưa ai qua sau khi sửa), 3-F từ lần qua nhanh nhất trong log cũ (111.6 s):

| Màn | Vàng | Bạc | Đồng | | Màn | Vàng | Bạc | Đồng |
|---|---|---|---|---|---|---|---|---|
| 1-1 | 20 | 40 | 140 | | 2-6 | 35 | 70 | 155 |
| 1-2 | 20 | 40 | 140 | | 2-7 | 80 | 160 | 275 |
| 1-3 | 30 | 60 | 150 | | 3-1 | 45 | 90 | 165 |
| 1-4 | 30 | 60 | 150 | | 3-2 | 35 | 70 | 155 |
| 1-5 | 30 | 60 | 150 | | 3-3 | 55 | 110 | 190 |
| 2-1 | 40 | 80 | 160 | | 3-4 | 55 | 110 | 190 |
| 2-2 | 30 | 60 | 150 | | 3-5 | 40 | 80 | 160 |
| 2-3 | 30 | 60 | 150 | | 3-6 | 125 | 250 | 425 |
| 2-4 | 40 | 80 | 160 | | 3-7 | 125 | 250 | 425 |
| 2-5 | 30 | 60 | 150 | | 3-F | 140 | 280 | 480 |

Chỉnh lần cuối sau buổi chơi thử với người ngoài (5.1): cửa sổ Balance Table tô cam khi trung vị lần qua đầu tiên chậm hơn mốc đồng.

**Sửa bố cục màn đã dựng (4.5):** màn đã được các task sau sửa bằng menu (cổng 4.1c, đoạn kết 3.8, graffiti 3.9) thì **không** chạy lại Build … Levels; sửa sơ đồ trong `<Khu>Blueprints.cs` (và `design/maps.py` của task tạo màn) rồi mở scene màn đó, chạy EchoGame → Level → **Sync Ground Tiles With Blueprint** (chỉ đổi ô đất, hỏi số ô trước).

**Nền di động và laser (Khu 2, task 3.1):**
- Nền mặc định 3 × 0.5 ô, chạy 3 ô/giây (đi lên 4 ô mất khoảng 1.3 giây), chờ 0.5 giây ở mỗi điểm (kiểu chạy vòng). Điểm dừng tính tương đối so với chỗ đặt nền.
- **Không cho nền ép Wren hoặc tiếng vọng vào trần, tường hay nền khác.** Nền kinematic đẩy nhân vật xuyên tường; chặn bằng thiết kế đường đi (chừa ít nhất 3 ô trên mặt nền suốt đường đi), không bằng code.
- Tiếng vọng đứng trên nền đi theo nền ở lượt sau; nếu tín hiệu của nền đổi khác lượt gốc thì tiếng vọng đi lệch (đúng luật GDD 4.4), có thể dùng làm câu đố.
- Laser dọc cao từ **4 ô** trở lên mới chặn được Wren (nhảy cao 3.5 ô). Đầu phát chiếm 4 px ở mỗi đầu, đặt sát sàn và trần.
- Laser bật lại khi có người đứng trong tia thì người đó chết hoặc tan biến ngay (dùng được cho bẫy với Invert).

## 2. Danh sách màn

### Khu 1 — The Undercity (Warped City) — đã chốt (task 2.15), chơi thử ở 2.16

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 1-1 | Post Office 9 | Di chuyển, nhảy giữ phím, terminal, chết = đặt lại | 0 | 0 | Bậc 2 ô, hố gai 4 ô, gờ 3 ô phải giữ Space | ARC giao nhiệm vụ; Memory Fragment 1 |
| 1-2 | First Echo | Bệ áp lực, cửa, phím F | 1 | 1 | Một bệ giữ một cửa; đứng lên bệ, bấm F, rồi đi qua khi tiếng vọng giữ bệ (bỏ gai sau chơi thử 2.16) | ARC giải thích Echo Recorder; Memory Fragment 2 |
| 1-3 | Stepping Stone | Tiếng vọng làm bệ đứng | 1 | 1 | Tường cao 5 ô, đứng lên đầu tiếng vọng để leo | Thoại cuối: tiếng vọng lạ chạy ngang qua |
| 1-4 | Two Hands | Cần gạt, chồng 2 tiếng vọng, thứ tự lượt | 2 | 2 | Cần gạt mở cửa A; bệ ở chân gờ 8 ô giữ cửa B; leo lên 2 tiếng vọng chồng nhau | Chữ trên tường: 19:47 |
| 1-5 | Countdown | Nút hẹn giờ, logic AND, căn thời điểm | 2 | 2 | Một lần bấm nút mở cả cửa D lẫn cửa C (C = nút AND bệ trong hố); tiếng vọng phải chờ rồi mới bấm | Kết hồi: tiếng vọng mang túi thư |

### Khu 2 — The Skyline (Warped City 2) — 7 màn, đã chốt (task 3.5)

**Khối dựng Khu 2 (3.4)** trong sơ đồ chữ: `#` mái tím (phiến lơ lửng tự có cột đỡ), `=` mái gạch đỏ (tường, khối, đáy hố), `O` / `U` tháp tròn rộng 4 ô (tháp trụ / mái vòm), vẽ từ hàng mái xuống chân. Tháp đứng sau đường đi: Wren đi xuyên thân, đứng dưới nhảy lên được mái (mái là bệ một chiều, cao ≤ 3 ô so với chỗ đứng thì nhảy tới). Mỗi màn 1–2 tháp, đặt ở chỗ cần thêm độ cao hoặc cho đẹp; phần còn lại dùng `#` / `=`. Thử khối mới trong `Sandbox_Skyline`.

Các màn đánh dấu *(mới)* được thêm ngày 31/10/2026 để độ khó trải dài; mỗi màn thêm tối đa một thứ mới (bảng phân bổ bên dưới). Chi tiết từng màn ở mục 3b.

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 2-1 | Rooftops | Nền di động | 2 | 1 | Nền 1 tự chạy; nền 2 chỉ chạy khi tiếng vọng giữ bệ | Graffiti "DON'T LET HER READ THE LETTER - W." |
| 2-2 | *(mới)* Cargo Lift | Tháp canh (kiểm tra: nền di động + chồng tiếng vọng) | 2 | 2 | Tiếng vọng đứng trên thang nâng làm bậc ở độ cao mới; hành lang trên có tháp canh | Nhật ký "Night Shift" |
| 2-3 | Light Fence | Rào laser (cả laser đảo) | 2 | 2 | Một bệ tắt laser này và bật laser kia; tiếng vọng rời bệ đúng lúc | Nhật ký Iris chuyển giọng |
| 2-4 | Decoy | Drone | 2 | 1 | Lượt chết vì drone thành tiếng vọng mồi nhử cho lượt sau | ARC lỡ lời "You're faster this time." |
| 2-5 | *(mới)* Patrol Route | Cop tuần tra (kiểm tra: laser + nút hẹn giờ) | 3 | 2 | Nút trong hố bẫy tắt laser; trốn cop trên mái tháp và thùng; tiếng vọng giữ bệ cửa cuối | Nhật ký "Static" |
| 2-6 | Drift ⭐ | Tiếng vọng đi lệch có chủ đích | 3 | 1 | Tiếng vọng đẩy vào cửa đóng, lượt sau cửa mở thì nó đi tiếp: một tiếng vọng làm hai việc | — |
| 2-7 | Last Roof | Tổng hợp Khu 2 | 3 | 3 | Nền di động + laser + cop, mỗi thứ cần một tiếng vọng | Kết hồi: hàng trăm tiếng vọng hướng về tháp |

### Khu 3 — Chronos Tower (tái dùng tileset, đổi ánh sáng) — 7 màn + màn kết (3-1 … 3-5 chốt ở 3.7, 3-6 và 3-7 ở 3.7b)

**Phong cách (3.6):** "tháp đóng băng": cùng ký tự sơ đồ, tile, tháp tròn và nền với Khu 2 (`#`, `=`, `O`, `U`), nhưng ánh sáng lạnh xanh chàm, ít màu, thành phố bên dưới chìm vào màu đêm (`vol_Tower`, chi tiết ở 03_Architecture). Màu ấm để dành cho bình minh 19:48 ở 3-F (3.8). Sơ đồ nằm trong `TowerBlueprints.cs` (`Zone = Tower`), dựng bằng Build Tower Levels; thử bố cục và độ đọc rõ trong `Sandbox_Tower`.

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 3-1 | Tower Lobby | Tiếng vọng làm lá chắn | 3 | 2 | Tháp canh bắn dọc hầm thấp 3 ô; tiếng vọng đi trước nuốt một phát | Lá thư địa chỉ tầng thượng |
| 3-2 | *(mới)* Turret Hall | Egg turret | 3 | **3** | Tường 8 ô (chồng 2 tiếng vọng); tiếng vọng đi lối trên kéo hướng ngắm của trứng, Wren chạy hầm dưới | Biên bản sự cố |
| 3-3 | Elevator Shaft ⭐ | Patrol Cruiser, câu đố dọc | **4** | **2** | Hai thang nối tiếp; bệ giữ thang nằm dưới làn xe, tiếng vọng đứng trên đầu người giữ bệ làm mái che | ARC thừa nhận sự thật |
| 3-4 | *(mới)* Server Room | Logic TOGGLE | **3** | **2** | Một bệ đổi cả cửa và laser đảo: tiếng vọng nhấn 2 lần; cửa TOGGLE nhớ trạng thái sau khi tiếng vọng bị cop bắn | Chìa khoá lõi |
| 3-5 | Control Room | Ghép AND + TOGGLE + mồi nhử | 4 | 3 | Cửa AND (bệ trên gờ), bệ TOGGLE trước hành lang drone: Wren phải nhảy qua bệ | ARC quyết định giúp Wren |
| 3-6 | *(mới 14/11/2026)* Night Watch | Màn dài và khó: một tiếng vọng làm hai việc | 4 | 3 | Bảy phòng: bệ dưới xe chỉ cần giữ lúc người đi qua, hầm tháp canh, laser, phà, sảnh trứng, phố cop + drone | Chuông báo động: ARC mở mọi cửa |
| 3-7 | *(mới 14/11/2026)* The Long Stair | Màn dọc dài và khó: bậc xong rồi giữ bệ | 4 | 3 | Hai thang; bệ giữ thang dưới làn xe cần mái che; tiếng vọng làm bậc trên thang rồi nhảy vào hốc giữ bệ tắt laser; Wren một mình qua drone, cop, Egg turret | Iris nghe tiếng bước chân |
| 3-F | Chronos Core | Dùng tất cả | 4 | 4 | Bốn bệ phải giữ cùng lúc để mở lõi; Wren cần mọi phiên bản của mình | Gặp Iris, trao thư, kết thúc |

Tổng: 20 màn chính (5 + 7 + 8) = Chương 1, kết ở 3-F; sau đó Chương 2 khoảng 5 màn đầu (mốc M6, thế giới mới, mở sau khi qua 3-F). 3-6, 3-7 và khu thử thách: giới hạn lượt 120 s (lượt thật khoảng 45–60 s), nhiều chướng ngại, đủ cả 6 loại kẻ địch; vẫn giữ luật "kẻ địch không đứng sát cửa" và "thoại không giải thích kẻ địch".

### Phân bổ kẻ địch và điểm nhấn Khu 2–3 (đề xuất 06/11/2026, chốt ở 3.5 / 3.7)

Mỗi màn có **tối đa một** thứ mới (cơ chế hoặc kẻ địch, xem 01_GDD mục 7) để không màn nào giống màn trước; màn cuối khu ghép lại. Xe bay chạy ngang nền (task 2.17) có ở mọi màn Khu 1, Khu 2 (3.5) và menu chính. Mỗi màn Khu 1 có 2–3 biển neon nhấp nháy và 1 đèn giao thông trong object `Props` (toạ độ ở từng màn bên dưới, quy tắc đặt ở 04_Conventions); màn Khu 2 có 4–7 món, do builder đặt từ sơ đồ (mục 3b).

| Màn | Thứ mới | Kẻ địch có mặt | Vai trò của tiếng vọng với kẻ địch |
|---|---|---|---|
| 2-1 Rooftops | Nền di động | — | — |
| 2-2 Cargo Lift | Tháp canh (bắn theo nhịp) | 2 tháp canh | Chưa cần; học đọc nhịp bắn và né |
| 2-3 Light Fence | Rào laser | Tháp canh | — |
| 2-4 Decoy | Drone tuần tra | 2 drone | Mồi nhử: tiếng vọng đi trước, drone lao theo; drone thứ 2 trên mái phải né |
| 2-5 Patrol Route | Cop tuần tra | Cop, drone (canh fragment) | Trốn cop trên chỗ cao; tiếng vọng chắn đạn nếu cần |
| 2-6 Drift ⭐ | Tiếng vọng đi lệch có chủ đích | — (bỏ drone ở 3.5) | — |
| 2-7 Last Roof | Ghép Khu 2 | Tháp canh, drone, cop | Mọi cách trên |
| 3-1 Tower Lobby | Lá chắn bằng tiếng vọng | Tháp canh | Tiếng vọng đứng chắn đạn cho Wren đi qua |
| 3-2 Turret Hall | Egg turret (ngắm mục tiêu gần nhất) | Egg turret, tháp canh | Tiếng vọng kéo hướng ngắm ra xa Wren |
| 3-3 Elevator Shaft ⭐ | Patrol Cruiser (xe cảnh sát bay thả đạn) | Patrol Cruiser | Tiếng vọng đứng trên đầu tiếng vọng giữ bệ làm mái che hứng bom |
| 3-4 Server Room | Logic TOGGLE | Cop | Tiếng vọng xuống phố nhấn bệ rồi bị bắn; cửa vẫn mở |
| 3-6 Night Watch, 3-7 The Long Stair (3.7b) | Màn dài, khó; một tiếng vọng hai việc | Đủ 6 loại | Lá chắn, mồi nhử, mái che, bậc trên thang; nửa sau Wren tự né cop / drone / Egg turret |
| 3-5 Control Room | Ghép logic phức tạp | Drone, egg turret | Mồi nhử + lá chắn |
| 3-F Chronos Core | Dùng tất cả | Ít kẻ địch, tập trung câu đố | — |

**Quy tắc thiết kế với Drone và Cop (task 3.2, hành vi ở 01_GDD mục 7):**
- **Drone nổ khi chạm** Wren, tiếng vọng hoặc tường, nên mỗi drone chỉ tấn công được một lần mỗi lượt. Câu đố mồi nhử (2-4): cho tiếng vọng đi vào tầm 6 ô trước Wren, drone lao vào tiếng vọng và nổ, Wren đi qua. Lao vào mục tiêu đứng trên sàn mà trượt thì drone thường cắm xuống sàn và nổ, nên Wren né được bằng cách chạy khi drone nháy đỏ (0.5 s). Muốn drone đánh nhiều lần thì đặt nhiều drone, không đổi luật.
- Tuyến bay của drone không chạm tường hay nền di động, cách sàn ít nhất 1 ô (thân drone bán kính 0.75 ô). Tầm nhìn bị tường, cửa đóng, nền di động chắn: dùng cửa để "giấu" Wren khỏi drone.
- **Cop chỉ thấy cùng tầng** (tâm mục tiêu lệch nòng súng ≤ 1 ô, tức đứng trên sàn cùng độ cao hoặc cao hơn 1 ô), phía trước 8 ô, sau lưng 1.5 ô. Đứng cao hơn 2 ô là an toàn. Đạn bay ngang ở độ cao 2.1 ô trên chân cop, trúng tiếng vọng thì mất: một tiếng vọng đứng giữa cop và Wren chắn được một phát, cop nghỉ 0.8 s rồi bắn tiếp. Cop không chết, chỉ né, chắn hoặc đi vòng.
- Cop đi trên sàn liền, không ra khỏi mép (không có trọng lực). Đặt đầu tuần tra cách tường ít nhất 1 ô.
- Kẻ địch nhắm cả Wren của lượt đang chơi: lượt mới đi khác có thể khiến kẻ địch đánh Wren thay vì tiếng vọng. Đây là một phần câu đố (Wren phải ở ngoài tầm cho tới khi tiếng vọng làm xong việc).
- Mọi kẻ địch đặt dưới object gốc `Enemies` của scene và phải gán `Level Manager` (04_Conventions).

**Quy tắc thiết kế với Tháp canh và Egg turret (task 3.3):**
- **Tháp canh bắn theo nhịp, không nhìn ai**: người chơi đếm nhịp rồi đi / nhảy giữa hai phát. Đạn bay ngang ở độ cao 1.25 ô trên chân tháp (ngang ngực Wren đứng cùng sàn): nhảy qua được. Tháp đặt cao hơn sàn Wren 2 ô thì đạn bay sát trên đầu Wren đứng yên (cách 3 px), nhảy thì trúng: hai tầng đạn so le là một kiểu câu đố nhịp cho 2-2.
- Nhiều tháp: cùng `Period Seconds`, khác `First Shot Seconds` để bắn xen kẽ. Tầm đạn 12 ô; tường chặn đạn.
- **Lá chắn (3-1):** một tiếng vọng đứng giữa tháp và Wren nuốt **một** phát rồi tan biến, cho Wren đúng một chu kỳ để đi qua. Trong hầm thấp 3 ô (không nhảy được) đây là cách duy nhất qua; 3-1 đặt hố rơi cách tháp 3 ô, chạy không có lá chắn bị trúng ở khoảng 6.4 ô.
- **Egg turret** ngắm mục tiêu gần nhất trong 8 ô mọi hướng, báo trước 0.6 s, rồi bắn loạt 3 viên theo hướng **đã khoá**: chạy khỏi chỗ đứng sau khi thấy nháy đỏ là né được. Tường, cửa đóng chắn tầm nhìn: nấp sau khối là an toàn.
- **Mồi nhử (3-2):** tiếng vọng đi vào gần trứng hơn Wren thì trứng ngắm tiếng vọng. Viên đầu trúng tiếng vọng, hai viên sau **bay tiếp** theo đường đó, nên Wren không được đứng sau tiếng vọng trên cùng đường đạn; đứng lệch độ cao hoặc ngoài tầm 12 ô.
- Egg turret cao 3.25 ô: Wren nhảy qua được (nhảy 3.5 ô) nhưng sát; chạm thân là chết.

**Quy tắc thiết kế với Patrol Cruiser (task 3.3b):**
- Xe bay theo làn và nhịp **không phụ thuộc ai**, nên mỗi lượt xe ở đúng chỗ đó vào đúng giây đó: người chơi học được "giây thứ mấy xe ở trên đầu chỗ nào". Ghi vị trí xe ở từng nhịp vào thiết kế màn (làn 12 ô, 3 ô/s, dừng 0.5 s mỗi đầu: vòng lặp 9 s).
- Xe chỉ thả khi có người trong cột rộng 2 ô dưới cửa thả, nên đứng ngoài cột lúc nhịp tới là an toàn. Bom rơi thẳng từ giữa xe: lệch 1 ô vẫn bị thả nhưng bom rơi cạnh. Báo trước 0.4 s (nháy đỏ) chỉ khi có người bên dưới.
- Tường, sàn, cửa đóng, nền di động nằm giữa xe và mục tiêu chắn cả tầm nhìn lẫn bom: đứng dưới mái che là an toàn.
- **Hứng bom (3-3):** tiếng vọng đứng **cao hơn** Wren trong cùng cột (trên nền di động, bậc thang của giếng) nuốt quả bom rồi tan biến, cho Wren bên dưới một nhịp an toàn. Tiếng vọng và Wren đứng cùng độ cao, cùng chỗ thì bom trúng cả hai. Đã thử ở 3-3 (3.7): bom trúng tiếng vọng làm mái, tiếng vọng bên dưới sống (07 tồn đọng #20 đóng).
- Chỗ đứng lệch xe 1 ô ở giữa làn bị thả bom khoảng 4–5 s một quả; đúng giữa làn chỉ 9 s một quả (mô phỏng theo code ở 3.7). Đặt bệ cần giữ ở chỗ lệch 1 ô.

**Quy tắc rút ra ở 3.7:** Egg turret và Patrol Cruiser dễ né khi đang chạy (đạn khoá hướng, bom rơi thẳng); chúng chỉ đáng sợ với thứ **đứng yên** hoặc **không né được**: người giữ bệ, người đứng trên thang, người trong hầm thấp 3 ô. Đặt chúng đúng vào những chỗ đó để câu đố buộc phải dùng tiếng vọng.
- Xe rộng 5 ô, thân 3.75 × 1 ô chạm là chết: làn bay đặt cao hơn đỉnh nhảy của Wren ít nhất 1 ô ở mọi chỗ Wren đứng được.

## 3. Thiết kế chi tiết Khu 1

Bố cục chính thức nằm trong `Scripts/Editor/Level/UndercityBlueprints.cs` (sơ đồ chữ, toạ độ ô = cột / hàng tính từ góc dưới trái). Ảnh sơ đồ: `/mnt/project-files/task-2.15/map_1-X.png` (ngoài repo).

### Màn 1-1: Post Office 9
- Mục tiêu người chơi: rời bưu cục, tới cổng.
- Cơ chế giới thiệu / kiểm tra: chạy, nhảy, giữ Space để nhảy cao, terminal (E), chết thì được đặt lại.
- maxEchoes / par / maxRunDuration: 0 / 0 / không giới hạn (52 × 16 ô).
- Lời giải dự kiến: bậc 2 ô → nhảy qua hố gai 4 ô → giữ Space lên gờ 3 ô → xuống, tới cổng.
- Lời giải sai thường gặp và cách màn chơi phản hồi: nhấp Space không lên được gờ 3 ô → học giữ phím; rơi xuống gai → chết, về đầu màn ngay, không mất gì.
- Chi tiết cốt truyện: `DLG_1-01_Intro` (02_Story mục 8; thêm dòng dạy A / D và Esc ở 2.16), `DLG_1-01_Terminal` (cách nhảy, rơi thì được đặt lại), `DLG_1-01_Outro` (ARC glitch "Only ever yo— only you").
- Vị trí Memory Fragment: FRG_01 "Day One" trên bệ lơ lửng (cột 26–28, mặt hàng 10); từ đỉnh gờ 3 ô nhảy ngược sang trái.
- Biển neon (2.17): Coke (7, 11.5625), Kanji (29.375, 5.5), Big (48.875, 11.125); đèn giao thông (42, 2).
- Trạng thái: Đã chơi thử (2.16) và trang trí (Decor, đèn neon) 06/11/2026; xe bay, biển neon, đèn giao thông 07/11/2026 (2.17).

### Màn 1-2: First Echo
- Bố cục M1. Memory Fragment FRG_02 dời ra sau lưng điểm xuất phát: gờ 1 ô sát tường trái (ô (-21, -2)), fragment ở (-20.5, 0.5).
- **Chơi thử 2.16:** người chơi kẹt hơn 6 phút, chết 20 lần ở gai (x = -7) giữa điểm xuất phát và bệ, phần lớn ở lượt có tiếng vọng. Sửa: **bỏ gai**, màn chỉ dạy một ý (bệ + cửa + F); gai đã dạy ở 1-1. Thoại `DLG_1-02_Recorder` thêm dòng dạy Q và R.
- Biển neon (2.17): Kanji (-14, 2.5), Mini (3.375, 2.8125); đèn giao thông (-10, -4).
- Trạng thái: Hoàn thành, đã sửa sau chơi thử; xe bay, biển neon, đèn giao thông 07/11/2026 (2.17).

### Màn 1-3: Stepping Stone
- Mục tiêu: lên tường cao 5 ô tới cổng.
- maxEchoes / par / maxRunDuration: 1 / 1 / 60 s (40 × 16 ô).
- Lời giải: lượt 1 chạy tới chân tường, F. Lượt 2 nhảy lên đầu tiếng vọng (4.9) rồi lên tường (7).
- Lách thử (không qua): nhảy thẳng lên tường; nhảy từ thùng (cách tường 7 ô).
- Chi tiết cốt truyện: `DLG_1-03_Intro`, `_Terminal` ("Higher ground makes a higher step."), `_Outro` (tiếng vọng lạ). **Đề xuất (chưa làm, tồn đọng 07 #14):** sprite tiếng vọng lạ chạy ở nền; không làm trong 2.17 vì cần vẽ sprite riêng.
- Memory Fragment FRG_03 "Warning": kệ cao (cột 2–9, mặt hàng 9). Phải cho tiếng vọng đứng **trên thùng** (cao 2) rồi leo lên đầu nó (với tới 10.4); tiếng vọng đứng dưới sàn thì chỉ tới 8.4.
- Biển neon (2.17): Sushi (5, 7.5625), Kanji (16, 12.5), Screen (28, 12.125); đèn giao thông trên nóc khối đá (31, 7).
- Trạng thái: Đã chơi thử (2.16) và trang trí (Decor, đèn neon) 06/11/2026; xe bay, biển neon, đèn giao thông 07/11/2026 (2.17).

### Màn 1-4: Two Hands
- Mục tiêu: qua cửa A, lên gờ cao 8 ô, qua cửa B.
- Nối tín hiệu: A ← cần gạt L (OR); B ← bệ P (OR).
- maxEchoes / par / maxRunDuration: 2 / 2 / 60 s (50 × 18 ô).
- Lời giải: lượt 1 gạt cần, qua A, đứng lên bệ P sát chân gờ, F. Lượt 2 theo sau, nhảy lên đầu tiếng vọng 1, F. Lượt 3 leo tiếng vọng 1 → tiếng vọng 2 → gờ (với tới 11.25, gờ cao 10), qua B.
- Lời giải sai: ghi lượt đứng bệ mà không gạt cần → cửa A đóng, tiếng vọng không tới bệ (Q để xoá).
- Lách thử (không qua với 1 tiếng vọng): một tiếng vọng gạt cần + đứng bệ, Wren leo lên đầu nó → thiếu 1.6 ô.
- Lách tìm thấy khi chơi thử 2.16 (đã chặn): bấm F **giữa lúc đang nhảy** trên bệ; lượt sau Wren đứng lên đầu tiếng vọng đang nhảy, được nâng theo rồi nhảy tiếp (với tới 9.9 ô) → qua với 1 tiếng vọng. Chặn bằng luật mới: đầu tiếng vọng chỉ rắn khi nó đứng trên mặt đất (01_GDD 4.5). Chơi lại 06/11/2026: ok (mẹo không còn qua, lời giải 2 tiếng vọng vẫn chạy).
- Chi tiết cốt truyện: chữ "19:47" trên tường (3 chỗ, `WallText_1947`); `DLG_1-04_Intro` (chồng tiếng vọng, thứ tự lượt, thêm dòng dạy Q / R ở 2.16), `_Terminal`, `_Outro` (19:47, "Seven years? It felt like one night.").
- Memory Fragment FRG_04 "Override": bệ lơ lửng (cột 28–29, mặt hàng 11); từ trên gờ nhảy xa 4 ô sang trái.
- Lịch sử: bản 1 (giếng + cần gạt, bệ giữ cửa), bản 2 (thêm gờ 5 ô) bị đánh giá dễ; bản 3 chồng tiếng vọng (31/10/2026).
- Biển neon (2.17): Coke (7, 13.5625), Kanji (20.5625, 14.5), Mini (43, 14.8125); đèn giao thông (4, 2). Không đặt biển sau bệ P (chỗ chồng tiếng vọng).
- Trạng thái: Đã chơi thử (2.16) và trang trí (Decor, đèn neon) 06/11/2026; xe bay, biển neon, đèn giao thông 07/11/2026 (2.17).

### Màn 1-5: Countdown
- Mục tiêu: qua cửa D và cửa C tới cổng.
- Nối tín hiệu: D ← nút hẹn giờ T (OR, 3 s); C ← T AND bệ P.
- maxEchoes / par / maxRunDuration: 2 / 2 / 60 s (58 × 17 ô).
- Bố cục: nút T trên gờ thấp đầu trái (cột 5); hố gai 4 ô (cột 20–23); cửa D (cột 30); bệ P đáy hố sâu 4 ô (cột 40–42), xuống được không tự lên được; cửa C (cột 46); cổng (cột 53).
- Lời giải: lượt 1 tới nút, **chờ khoảng 1.5–2 s** rồi bước lên, F. Lượt 2 chờ cửa D mở, qua D, xuống hố đứng P, F. Lượt 3 qua D cùng tiếng vọng 2, nhảy qua hố, tới C khi nút còn giờ (D → C khoảng 2.4 s trong cửa sổ 3 s).
- Lời giải sai: tiếng vọng bấm nút ngay → D hoặc C đóng trước mặt Wren.
- Lách thử (không qua với 1 tiếng vọng): tiếng vọng giữ bệ, Wren tự bấm nút rồi chạy (hơn 40 ô, khoảng 6 s); tiếng vọng bấm nút, Wren tự đứng bệ (kẹt dưới hố).
- Chi tiết cốt truyện: kết hồi 1. `DLG_1-05_Intro`, `_Terminal`, `_Outro` (tiếng vọng mang túi thư).
- Memory Fragment FRG_05 "19:46": kệ nhỏ (cột 2–3, mặt hàng 11) bên trái nút; đứng lên đầu tiếng vọng đang ở trên nút mới tới.
- Biển neon (2.17): Box (10, 12.9375), Screen (38, 13.125), Life (48.5625, 13.125); đèn giao thông (26, 5).
- Trạng thái: Đã chơi thử (2.16) và trang trí (Decor, đèn neon) 06/11/2026; xe bay, biển neon, đèn giao thông 07/11/2026 (2.17).

### Chơi thử Khu 1 (task 2.16)

Một buổi ngày 03/11/2026, tổng khoảng 21 phút, nhặt đủ 5/5 Memory Fragment. Log CSV và phân tích ở `/mnt/project-files/task-2.16/session1/` (ngoài repo). Dừng ở 1 buổi (quyết định 06/11/2026, 07_Progress).

| Màn | Thời gian | Lượt | Chết | R | Kết quả | Xử lý |
|---|---|---|---|---|---|---|
| 1-1 | 58 s | 1 | 0 | 0 | 0 echo | Giữ nguyên |
| 1-2 | 6 phút 17 s | ~110 | 20 | ~50 | 1 echo | Kẹt → bỏ gai, thêm thoại Q / R |
| 1-3 | 4 phút 14 s | 24 | 0 | 10 | 1 echo | Giữ nguyên |
| 1-4 | 3 phút 9 s | 15 | 0 | 7 | 1 echo (dưới par) | Lách → luật đầu tiếng vọng chỉ rắn khi đứng đất |
| 1-5 | 6 phút 36 s (2 lần vào) | 25 | 1 | 4 | 2 echo | Khó nhưng đúng ý đồ, giữ nguyên |

Nhận xét chung và cách xử lý: hình ảnh tối, mặt đất lẫn với nền, vật giải đố là khối vuông → sprite pixel tự vẽ cho gai, cửa, bệ, cần gạt, nút, cổng; viền sáng trên mặt đất; Global Light 0.55 → 0.7. Muốn bảng phím → màn **Controls** + dòng nhắc phím trên HUD. Muốn màn sống động và có kẻ địch → task 2.17 và bảng phân bổ kẻ địch ở mục 2.

## 3b. Thiết kế chi tiết Khu 2

Bố cục chính thức nằm trong `Scripts/Editor/Level/SkylineBlueprints.cs` (sinh từ bản thiết kế `/mnt/project-files/task-3.5/design/maps.py`, ngoài repo; ảnh sơ đồ và ảnh trang trí ở `/mnt/project-files/task-3.5/`). Toạ độ ô = cột / hàng tính từ góc dưới trái. Dựng lại bằng EchoGame → Level → Build Skyline Levels: đồ trang trí (`Props`) cũng nằm trong sơ đồ nên dựng lại không mất. Mọi màn 60 s một lượt, nhạc tạm dùng nhạc Khu 1 (nhạc Khu 2 ở 3.10). Ký tự mới của 3.5: chữ thường là nền di động (vẽ 3 ô), laser (cột dọc) hoặc kẻ địch (`Platforms`, `Lasers`, `Enemies` trong sơ đồ); `Q`, `R` là bệ áp lực thứ 2, 3; hố chạm đáy bản đồ là rơi chết (`Pit_Bottom`).

**Quy tắc rút ra khi chơi thử 3.5:**
- Kẻ địch **không đứng sát cửa hay cổng**; đặt giữa đường đi, tuần tra, có chỗ trú (mái tháp một chiều cao 3 ô, thùng cao 2 ô: cop chỉ thấy cùng tầng ±1 ô). Wren không nhảy qua được cop (cao 3.125 ô), nên đường tuần tra của cop phải có chỗ trú.
- Terminal và thoại **không giải thích kẻ địch hoạt động thế nào** (bắn theo nhịp, lao một lần...): người chơi tự khám phá. Gợi ý câu đố (bệ, cửa, đi lệch) thì vẫn được.
- `K` là **một** chữ cho terminal rộng 2 ô; không vẽ `KK`.
- Không vẽ ký tự nào khác bên trong cột tháp `O` / `U`.

### Màn 2-1: Rooftops
- maxEchoes / par: 2 / 1 (64 × 16 ô).
- Bố cục: mái xuất phát → hố 13 ô với nền `m` (luôn chạy, qua lại 10 ô) → khối gạch giữa có bệ P (cột 28) và terminal → hố 13 ô với nền `n` (chạy vòng khi P được giữ) → mái cuối có tháp U (cột 54–57) và cổng (cột 60).
- Lời giải: lượt 1 đi nền `m` qua hố, đứng P, F. Lượt 2 tiếng vọng giữ P, nền `n` chạy; Wren đi hai nền tới cổng.
- Lách thử (không qua): tự giữ P cho nền `n` chạy rồi bỏ xuống (nền dừng tại chỗ, hai khoảng hở cộng lại vẫn 10 ô, không bên nào ≤ 4 ô); nhảy thẳng qua hố 13 ô.
- Memory Fragment FRG_06 "Silence": mái tháp U (cao 6 ô so với mái), cần tiếng vọng thứ 2 đứng chân tháp làm bậc.
- Thoại: `DLG_2-01_Intro` (roads move), `_Terminal` (ferry thứ 2 chỉ chạy khi bệ được giữ), `_Outro` (chữ viết tay của Wren).
- Trang trí: graffiti 2 dòng xanh lơ trên khối gạch giữa (31, 2.5); Box (6, 2.5), Mini (1, 10), Screen (57, 2.5), Side (63, 10); đèn giao thông (9, 5).

### Màn 2-2: Cargo Lift
- maxEchoes / par: 2 / 2 (48 × 18 ô).
- Bố cục: bệ P sát tường trái, terminal, tháp U (cột 8–11); thang nâng `m` (cột 14–16, chạy vòng lên 5 ô khi P được giữ) sát chân tường cao 13; hành lang trên có khối che (cột 24), tháp canh `y` giữa hành lang (cột 31) quay trái, cổng (cột 44). Tháp canh thứ 2 `z` trên mái tháp U (9.5, 12), người làm thêm sau chơi thử.
- Lời giải: lượt 1 đứng P, F. Lượt 2 lên thang khi thang ở dưới, đứng sát mép phải, F. Lượt 3 lên thang cùng tiếng vọng 2, khi thang lên cao nhảy lên đầu tiếng vọng rồi lên tường (8 + 2.875 + 3.5 = 14.4 > 13); nhảy qua đạn rồi qua tháp canh tới cổng.
- Lách thử (không qua): Wren một mình trên thang (11.5); hai tiếng vọng chồng dưới đất (12.25); tiếng vọng giữ P, Wren trên thang (11.5).
- Memory Fragment FRG_07 "Night Shift": lơ lửng trên giếng thang ở (15.5, 15.5) (người làm dời lên sau chơi thử), lấy từ đầu tiếng vọng 2 khi thang ở trên cao.
- Thoại: `DLG_2-02_Intro`, `_Terminal` ("Something up top is still awake..."), `_Outro` ("Then you learned its song.").
- Trang trí: Mini (1, 10), Sushi (6, 1.5), Screen (24, 8), Life (35, 9.5), Bars (43, 4); đèn giao thông (20.5, 13).

### Màn 2-3: Light Fence
- maxEchoes / par: 2 / 2 (56 × 16 ô).
- Nối tín hiệu: laser `i` (cột 11) ← P; laser `j` (cột 20) ← Q; laser `k` (cột 27) ← Q, **đảo** (Q bật nó). Cả 3 laser cao 5 ô sát trần.
- Bố cục: tháp U (cột 3–6), P (cột 7) cạnh tháp; terminal, Q (cột 16); sau `k` là bậc lên tầng có tháp canh `y` (cột 45) quay trái giữa lối lên, cổng (cột 51).
- Lời giải: lượt 1 đứng P, F. Lượt 2 qua `i`, đứng Q một lúc rồi lùi xuống, F. Lượt 3 theo tiếng vọng 2: qua `j` khi tiếng vọng đứng Q, qua `k` khi nó vừa bước xuống; nhảy qua đạn tháp canh tới cổng.
- Lách thử (không qua): 1 tiếng vọng ở P, Wren tự đứng Q rồi chạy (Q cách `j` 4 ô, bước xuống là `j` bật lại); tiếng vọng 1 đứng Q (phải qua `i` trước).
- Memory Fragment FRG_08 "Signal": mái tháp U ngay trên P, trèo lên đầu tiếng vọng 1 đang đứng P.
- Thoại: `DLG_2-03_Intro`, `_Terminal` (bệ tắt rào này, bật rào kia), `_Outro`.
- Trang trí: Kanji (11.5, 12), Screen (24, 12), Life (49, 5); đèn giao thông (32, 3).
- Graffiti (3.9): vết cào đỏ `IT IS ALWAYS / 19:47` (43, 4.5) trên khối gạch dưới mái cổng ra.

### Màn 2-4: Decoy
- maxEchoes / par: 2 / 1 (40 × 21 ô).
- Bố cục: sàn dưới, giếng rộng 3 ô với thang `m` luôn chạy (lên 10 ô); drone `d` bay qua lại 2 ô trên miệng giếng (13.5, 16.5); mái trên có tháp U (cột 30–33) và cổng (cột 37). Drone thứ 2 `e` (25.5, 18.5) bay qua lại 4 ô trên mái, người làm thêm sau chơi thử.
- Lời giải: lượt 1 đi thang lên, bị drone lao vào chết (lượt chết thành tiếng vọng). Lượt 2 tiếng vọng lên thang trước, drone `d` lao vào nó và nổ; Wren đi chuyến sau, trên mái né drone `e` (chạy khi nó nháy đỏ), tới cổng.
- Lách thử (không qua): né drone `d` trên thang (giếng bằng đúng bề rộng thang); đứng đáy giếng chờ (ngoài tầm nhìn).
- Mẹo kỹ năng (4.5, giữ lại): ở đỉnh thang, né sang đúng lúc drone lao thì drone đâm tường; qua màn với 0 tiếng vọng. Par vẫn 1, mốc vàng tính theo lời giải par.
- Memory Fragment FRG_09 "One More Loop": mái tháp U, cần tiếng vọng thứ 2 lên sau khi drone đã nổ, đứng chân tháp làm bậc.
- Thoại: `DLG_2-04_Intro` ("Something is waiting at the top."), `_Terminal`, `_Outro` ("You're faster this time.").
- Trang trí: Mini (1, 12), Box (20, 8), Bars (27, 10.5), Life (34, 6); đèn giao thông (24, 13).

### Màn 2-5: Patrol Route
- maxEchoes / par: 3 / 2 (64 × 16 ô), nút hẹn giờ 4 s.
- Nối tín hiệu: laser `i` (cột 23) ← T; cửa D (cột 56, cao 5) ← Q.
- Bố cục: mái xuất phát (terminal, gờ fragment có drone canh) → hố bẫy rộng 4 ô sâu 5 ô có nút T (cột 15) → khối giữa, laser `i` → phố thấp hơn 5 ô: cop `c` tuần tra cột 34–48, hai mái tháp O (cột 30–33, 42–45, cao 3) và thùng cao 2 (cột 50–51) có bệ Q, nằm ngoài tầm nhìn của cop → cửa D → cổng (cột 59).
- Lời giải: lượt 1 nhảy xuống hố, bấm T, F (kẹt dưới hố). Lượt 2 chờ trước laser, tiếng vọng 1 bấm T, qua laser, xuống phố, nhảy giữa hai mái tháp lúc cop quay lưng, lên thùng đứng Q, F. Lượt 3 đi lại đường đó, tiếng vọng 2 giữ Q nên cửa D mở, tới cổng.
- Lách thử (không qua): Wren tự bấm T (kẹt dưới hố); chạy thẳng trên phố (cop thấy, Wren không nhảy qua được cop).
- Memory Fragment FRG_10 "Static": gờ cao phía sau chỗ xuất phát, drone `d` canh; cần 2 tiếng vọng (một làm mồi, một làm bậc), fragment lưu ngay khi nhặt nên làm riêng với phần chính.
- Thoại: `DLG_2-05_Intro` ("Street patrol below..."), `_Terminal` (nút 4 s; "The far door listens to the plate on the crate."), `_Outro`.
- Trang trí: Screen (8, 4), Box (24, 4), Bars (38, 1), Side (56.5, 12); đèn giao thông (27, 8).
- Lịch sử: bản bước 1 có cop đứng gác cuối hành lang trần thấp ngay trước cổng; bỏ sau chơi thử (kẻ địch đứng sát lối ra).
- Graffiti (3.9): `KEEP WALKING - W.` (50, 1.2) trên mặt đất dưới hai tháp cuối.

### Màn 2-6: Drift ⭐
- maxEchoes / par: 3 / **1** (48 × 14 ô).
- Nối tín hiệu: B (tầng trên) ← P; A (đường hầm cao 3 ô) ← Q; E (cao 5, phòng cuối) ← R (cuối hầm cụt).
- Cổng nằm giữa cửa E và tường (`ExitOffsetX = 0.5`, 4.1c) để không đè lên cửa.
- Lời giải (1 tiếng vọng): lượt 1 đứng P khoảng 4 s, rồi xuống đường hầm, đi vào cửa A đang đóng và **cứ giữ D** thêm vài giây, F. Lượt 2 tiếng vọng giữ P nên B mở; Wren lên tầng trên, qua B, đứng Q; A mở, tiếng vọng (vẫn giữ D) đi tiếp tới R; E mở; Wren rời Q, xuống phòng cuối, qua E tới cổng.
- Lời giải vụng (3 tiếng vọng): một ở P, một qua B đứng Q, một qua hầm tới R.
- Lách thử: không có cách 2 tiếng vọng nào ngoài mẹo đi lệch (người ở R cần người ở Q, người ở Q cần người ở P, người ở P không qua B được sau khi rời P).
- Memory Fragment FRG_11 "ARC": mái tháp U ngay trên P, trèo lên đầu tiếng vọng 1 đang đứng P.
- Thoại: `DLG_2-06_Intro`, `_Terminal` (tiếng vọng cứ đi, kể cả vào cửa đóng), `_Outro`.
- Trang trí: Mini (1, 9), Sushi (14, 1.5), Life (22, 12), Screen (30, 12). Không có đèn giao thông (các sàn chỉ cao 3 ô).

### Màn 2-7: Last Roof
- Tên cũ "Skyline" (trùng tên khu), đổi ở 3.9.
- maxEchoes / par: 3 / 3 (72 × 18 ô), nút hẹn giờ 4 s.
- Nối tín hiệu: nền `m` ← P; laser `i` (cột 34) ← T; cửa D (cột 64) ← Q.
- Bố cục: mái xuất phát có P (sau lưng), terminal, tháp canh `y` (cột 10) quay phải bắn qua hố; hố 13 ô với nền `m` (chạy vòng khi P được giữ) và drone `e` (17.5, 9.5) bay trên hố (người làm thêm sau chơi thử); mái dài có hố bẫy với nút T (cột 29), laser `i`, tháp U (cột 37–40), phố có cop `c` tuần tra cột 43–56, mái tháp O (cột 48–51) làm chỗ trú, thùng cao 2 có bệ Q (cột 59), cửa D, cổng (cột 67).
- Lời giải: lượt 1 đứng P, F. Lượt 2 đi nền qua hố (nhảy tránh đạn, né drone), xuống hố bẫy bấm T, F. Lượt 3 qua hố, qua laser khi tiếng vọng 2 bấm T, qua phố (trú trên mái tháp O lúc cop quay lưng), lên thùng đứng Q, F. Lượt 4 đi lại đường đó, cửa D mở, tới cổng.
- Lách thử: mỗi chướng ngại cần một người riêng (giữ P, kẹt trong hố, giữ Q), chặn bằng địa hình; 2 tiếng vọng không đủ.
- Memory Fragment FRG_12 "Loop 112": mái tháp U; ghi một tiếng vọng đứng chân tháp, trèo lên lấy, rồi Q xoá tiếng vọng đó và ghi lại.
- Thoại: `DLG_2-07_Intro`, `_Terminal` ("Ferry, fence, door. Each one needs one of you."), `_Outro` (kết hồi 2: hàng trăm tiếng vọng).
- Trang trí: Mini (1, 11), Life (6, 2.5), Side (34.5, 13.5), Screen (45, 2.5), Bars (62, 2.5), Kanji (64.5, 13.5); đèn giao thông (44, 5).
- Graffiti (3.9): `LOOP 111. / STILL HERE - W.` (53.5, 2.3) trên mặt đất giữa biển Screen và Bars.

### Chơi thử Khu 2 (task 3.5)

Người làm chơi cả 7 màn trong Editor ngày 13/11/2026: giải được, độ khó tăng dần. Góp ý và cách xử lý:
- 2 terminal chồng nhau (vẽ `KK`) → một chữ `K`.
- Kẻ địch đứng sát cửa / cổng (cop gác ở 2-5, 2-7; tháp canh sát cổng ở 2-3) → cop tuần tra phố có chỗ trú, tháp canh dời vào giữa đường.
- Terminal giải thích chiêu kẻ địch → viết lại 7 file thoại.
- Người làm tự thêm: tháp canh thứ 2 ở 2-2 (fragment dời lên), drone thứ 2 ở 2-4, drone trên hố ở 2-7; đã đưa vào sơ đồ.
- Đo `DesyncTestRunner` (menu Add Desync Test To Open Level) ở 2-4, 2-6, 2-7 và Profiler GC: người làm báo xong, không gửi dòng log.

## 3c. Thiết kế chi tiết Khu 3

Bố cục chính thức nằm trong `Scripts/Editor/Level/TowerBlueprints.cs` (sinh từ bản thiết kế `/mnt/project-files/task-3.7/design/maps.py` bằng `tools/gen_tower.py`, ngoài repo; ảnh sơ đồ ở `/mnt/project-files/task-3.7/step1/design/`, ảnh trang trí ở `step4/maps/`; 3-6, 3-7 sinh từ `/mnt/project-files/task-3.7b/design/maps.py` bằng `tools/gen_tower_b.py`, ảnh ở `task-3.7b/step3/`). Dựng lại bằng EchoGame → Level → Build Tower Levels. 3-1 … 3-5 60 s một lượt, 3-6 và 3-7 120 s, nhạc tạm dùng nhạc Khu 1 (nhạc Khu 3 ở 3.10). Ký tự mới của 3.7: `g` Egg turret, `v` Patrol Cruiser (ô giữa thân xe). Trang trí: biển màu lạnh (Kanji, Box, Scroll cyan; Mini tím) và tên phòng sơn mờ, không đèn giao thông.

### Màn 3-1: Tower Lobby
- maxEchoes / par: 3 / 2 (52 × 16 ô). Nối: cửa D ← P.
- Bố cục: sảnh (P, terminal) → hầm thấp 3 ô dài 16 ô, tháp canh `y` (35, 7) cuối hầm bắn trái mỗi 1.5 s (tầm 12, 4 ô đầu hầm an toàn) → hố rơi 2 ô (cột 31–32) cách tháp 3 ô → hành lang dưới, cửa D (cột 42) → phòng cổng cao 4 ô (4.1c, trước 3 ô) → cổng (cột 47). Mái hầm có tường chắn (cột 34–35) không cho nhảy xuống cạnh tháp.
- Lời giải: lượt 1 đứng P, F. Lượt 2 chạy vào hầm, bị bắn. Lượt 3 chạy sát sau tiếng vọng 2, nó nuốt đạn, Wren rơi xuống hố, qua D, tới cổng.
- Lách thử (không qua): chạy hầm không có lá chắn (trúng ở khoảng 6.4 ô, hố ở 3 ô); không ai giữ P.
- Memory Fragment FRG_13 "The Letter": trên mái hầm (30, 12), cần tiếng vọng đứng sát chân khối hầm làm bậc.
- Thoại: `DLG_3-01_Intro` ("Nothing here has moved in seven years. Except the guards."), `_Terminal` (cửa dưới mở khi giữ bệ; hầm thấp, cần người đi trước), `_Outro` (lá thư gửi Dr. Iris Vale).
- Trang trí: chữ `CHRONOS TOWER` (10, 4), Mini (1, 11), Scroll (23, 3.5), Kanji (44, 12).

### Màn 3-2: Turret Hall
- maxEchoes / par: 3 / **3** (60 × 20 ô; par 2 → 3 ở 4.5). Laser `i` (cột 45) luôn bật.
- Bố cục: sảnh (S, terminal, kệ fragment cao 8 ở góc trái) → tường cao 8 ô (cột 14–20), tháp canh `y` (18, 11) trên đỉnh bắn trái → tháp tròn O (cột 21–24) làm bậc lên lối trên → hầm thấp 3 ô (cột 25–45), lối trên trên trần hầm kết thúc ở laser → phòng trứng: hố 2 ô (cột 46–47) ngay trước Egg turret `g` (49, 11) → hành lang dưới tới cổng (55, 6).
- Lời giải 3 tiếng vọng: lượt 1 đứng chân tường, F; lượt 2 trên đầu tiếng vọng 1, F; lượt 3 trèo lên, đi lối trên tới laser, bị trứng bắn (mồi); lượt 4 vào hầm, chờ ngoài tầm trứng, khi trứng quay lên bắn mồi thì chạy tới hố.
- Bỏ lời giải par 2 ở 4.5: tiếng vọng 2 đứng trên đầu tiếng vọng 1 chỉ với tới 2.9 + 3.5 = 6.4 ô < 8, không tự trèo lên làm mồi được. Par = 3 (lời giải 3 tiếng vọng ở trên); người làm qua với 3 tiếng vọng.
- Lách thử (không qua): chạy hầm không có mồi (trúng ở khoảng 2.3 ô cách trứng); mồi đi trong hầm trước Wren (2 viên sau bay tiếp); một tiếng vọng làm bậc (6.4 < 8).
- Memory Fragment FRG_14 "The Report": kệ cao 8 ở (3, 11), cần chồng 2 tiếng vọng cạnh kệ.
- Thoại: `DLG_3-02_Intro` ("Two of me high?" / "At least."), `_Terminal` (hai lối, chỉ một lối cho Wren; trong hầm, để người khác đi trước), `_Outro` ("It could not tell you apart." / "Can you?").
- Trang trí: Box (2.5, 6.5), Mini (1, 16), Kanji trên bức tường (17.5, 6.5), chữ `FLOOR 12` (33, 7).

### Màn 3-3: Elevator Shaft ⭐
- maxEchoes / par: **4** / **2** (34 × 40 ô, màn dọc; par 3 → 2 ở 4.5: người làm qua với 2 tiếng vọng). Thang `m` luôn chạy (lên 9 ô); thang `n` ← P (lên 18 ô, khoảng 6 s).
- Bố cục: sàn dưới, thang `m` (cột 8–10) → tầng A (mặt 12): bệ P (19, 12) dưới làn xe `v` (18, 21; làn 12 ô, cao hơn đỉnh nhảy 2.4 ô) → cửa nhỏ vào giếng phải, thang `n` (cột 29–31) → tầng B (mặt 35), cao hơn đỉnh thang 5 ô → cổng (14, 35).
- Nhịp xe: chỗ P bị thả bom ở giây 5, 9, 14, 18 … (4–5 s một quả); thang `n` cần khoảng 5.6 s. Có mái che thì giữ được khoảng 9 s.
- Lời giải: lượt 1 đi thang `m`, đứng P, F. Lượt 2 đi cùng tiếng vọng 1, nhảy lên đầu nó trước quả bom đầu, F (mái che). Lượt 3 vào thang `n` đứng chờ, F khi đang trên thang (bậc). Lượt 4 đứng thang `n` cùng tiếng vọng 3, gần đỉnh trèo lên đầu nó, nhảy sang trái lên tầng B.
- Lách thử (không qua): không có mái che (P bị bom trong 5 s); không có bậc trên thang (30 + 3.5 < 35); Wren tự giữ P.
- Memory Fragment FRG_15 "Unopened": gờ trái (3, 17), cao 5 ô so với đỉnh thang `m`, cần tiếng vọng thứ 4 đứng trên thang `m` làm bậc.
- Thoại: `DLG_3-03_Intro` ("It never stopped its patrol."), `_Terminal` (thang thứ hai chạy khi giữ bệ; "Even an echo can be a roof."), `_Outro` (ARC thừa nhận: Wren đã chết trong tháp lúc 19:47, bảy năm trước).
- Trang trí: chữ `SHAFT B` (18, 7), Box (28, 6.5), Scroll (1, 27), Mini (33, 24).

### Màn 3-4: Server Room
- maxEchoes / par: **3 / 2** (64 × 18 ô). Nối (`Logic_Toggle`): cửa A ← P; laser `i` (đảo) ← P; cửa C ← R.
- Bố cục: sàn trên (S, terminal, P) → cửa A (cột 12) → laser đảo `i` (cột 18, sáng khi tín hiệu bật) → phố thấp hơn 5 ô có 4 mái tháp O (cột 26–29, 33–36, 40–43, 47–50), cop `c` tuần tra, bệ R (38, 3) → mái cuối, cửa C (cột 55) → cổng (59, 8).
- Lời giải: lượt 1 nhảy xuống phố đứng R (cop bắn cũng được), cửa C mở và giữ nguyên. Lượt 2 đứng P (lần 1), chờ khoảng 3 s, nhảy tại chỗ (lần 2), F. Lượt 3 qua A sau lần 1, chờ trước laser, qua laser sau lần 2, đi trên các mái tháp, qua C, tới cổng.
- Lách thử (không qua): Wren tự nhấn P (lần 1 bật laser, lần 2 đóng A); Wren tự nhấn R (kẹt dưới phố); một tiếng vọng làm cả hai.
- Memory Fragment FRG_16 "The Key": dưới phố (45, 3), giữa hai tháp cuối; tiếng vọng thứ 3.
- Thoại: `DLG_3-04_Intro` ("The plates here remember."), `_Terminal` (bệ đổi cửa mỗi lần nhấn; rào phía sau nghe cùng bệ theo chiều ngược lại), `_Outro` ("Copies of a copy.").
- Trang trí: chữ `SERVER ROOM` (11, 5), Mini (18.5, 15.5), Box (55.5, 15.5), Kanji (58, 5).

### Màn 3-5: Control Room
- maxEchoes / par: 4 / 3 (64 × 20 ô). Nối: cửa A ← P và Q (`Logic_And`); cửa B ← R (`Logic_Toggle`).
- Bố cục: phòng đầu (S, terminal, P dưới đất, Q trên gờ cao 6 ở (12, 9)) → cửa A (cột 16) → bệ R (20, 3) chỗ trần cao → hành lang thấp 4 ô (cột 23–42), drone `d` (36, 5) tuần tra 3 ô sâu bên trong → cửa B (cột 43) → phòng cuối: kệ (cột 52–58, mặt 9) có Egg turret `g` (57, 9) canh fragment → cổng (60, 3).
- Lời giải: lượt 1 đứng P, F. Lượt 2 trèo đầu tiếng vọng 1 lên gờ, đứng Q, F (A mở). Lượt 3 qua A, đi qua R (B mở), vào hành lang làm mồi cho drone. Lượt 4 qua A, **nhảy qua R**, theo sau tiếng vọng 3, qua B tới cổng.
- Lời giải vụng 4 tiếng vọng: tiếng vọng thứ 4 đứng sẵn trên R trước khi mồi đi qua.
- Lách thử (không qua): không có mồi (lùi ra thì drone hụt rồi quay về); mồi và Wren cùng dẫm R (B đóng lại); Wren tự đứng Q.
- Memory Fragment FRG_17 "Waiting": trên kệ (53, 9); trứng ngắm ngay khi lên kệ. Từ 4.5 có **bậc cao 3 ô ở cột 49–50**, Wren tự lên kệ được (đi lời giải thì không còn tiếng vọng làm bậc).
- Thoại: `DLG_3-05_Intro` ("I was built not to."), `_Terminal` (cửa đầu cần cả hai bệ; cửa sau đổi mỗi lần nhấn; "Count your steps."), `_Outro` (ARC quyết định giúp: "Today I am choosing to let you arrive.").
- Trang trí: Mini (16.5, 14), chữ `CONTROL ROOM` (34.5, 14), Scroll (27, 11.5), Box (44.5, 14).

### Màn 3-6: Night Watch
- maxEchoes / par: 4 / 3 (146 × 24 ô), lượt tối đa 120 s. Sửa ở 4.5: trần sau cửa A chỉ tới cột 27 (cột 28–29 trống tới hầm); trước đó trần thấp 5 ô kéo tới sát bậc cao 3 ô nên Wren (2.9 ô) cụng đầu, không lên được hầm. Nối: cửa A ← P; laser `i` ← Q. Laser `k` luôn bật. Phà `m` luôn chạy (sang phải 11 ô).
- Bố cục (trái sang phải): **sân**: Q (3, 3) sau chỗ xuất phát, P (19, 3) dưới làn xe `v` (18, 12; làn 12.5–24.5), cửa A (cột 26) → **hầm thấp 3 ô** (mặt 8, cột 32–53), tháp canh `y` (53, 8) bắn trái mỗi 1.5 s, hố rơi cột 49–50 (như 3-1) → **hành lang dưới** có laser `i` (cột 60) → **phà** qua hố 14 ô (cột 65–78) → **sảnh trứng** (như 3-2): tháp O lên mặt 8, hầm dưới tới hố cột 105–106, lối trên (mặt 12) kết thúc ở laser `k` (cột 104), Egg turret `g` (108, 8) → lối ra dưới sảnh → **phố**: gờ (cột 113–114), hai mái tháp O (cột 117–120, 125–128, mặt 6), cop `c` tuần tra phố cột 121–130, drone `d` (122, 10) bay trên mái → mái cổng (cột 132–143), cổng (140, 6).
- Nhịp xe ở P: thả bom ở giây 5, 9, 14, 18 … (lệch xe 1 ô). Người giữ P phải rời trước giây khoảng 4.6.
- Lời giải par 3: lượt 1 tới P (khoảng giây 2), giữ tới khoảng giây 4.5, rời P trước bom, về đứng Q tới hết lượt. Lượt 2 chạy ngay qua A, vào hầm làm lá chắn. Lượt 3 chạy sát sau tiếng vọng 2, qua laser, phà, lên lối trên sảnh trứng làm mồi. Lượt 4 (Wren) đi cùng tiếng vọng 3, vào hầm dưới khi trứng ngắm mồi, ra phố, nhảy mái tháp (cop bên dưới, né drone), tới cổng.
- Lời giải vụng 4 tiếng vọng: một tiếng vọng giữ P, một tiếng vọng khác giữ Q.
- Lách thử (không qua): không lá chắn (trúng đạn trong hầm), không mồi (trúng đạn trước hố), không ai giữ Q (laser chặn), Wren tự đứng P (cửa A đóng khi rời bệ).
- Memory Fragment FRG_18 "Alarms": kệ (89, 17) cao 5 ô trên đầu lối trên; tiếng vọng mồi đứng chờ ở cột 91 cho Wren trèo đầu, rồi mới đi làm mồi.
- Thoại: `DLG_3-06_Intro` ("Every guard in the tower is awake now." / "Because of me. I opened the doors."), `_Terminal` (cửa chỉ cần bệ lúc có người đi qua; rào phía trước nghe bệ phía sau; "A plate does not care who stands on it, or when."), `_Outro` ("She has been waiting at the top for seven years." / "Then I'm late.").
- Trang trí: Mini (1, 12), Kanji (27, 15), chữ `FLOOR 88` (43, 16), Scroll (59.5, 14), chữ `ARCHIVE` (95, 5), Box (137, 4), Mini (145, 12).

### Màn 3-7: The Long Stair
- maxEchoes / par: 4 / 3 (48 × 62 ô, màn dọc), lượt tối đa 120 s. Thang `m` luôn chạy (lên 13 ô); thang `n` ← P, kiểu **GoToEndWhileOn** (lên 20 ô, khoảng 6.7 s, nhả bệ thì về chỗ cũ); laser `j` ← R.
- Bố cục (dưới lên): **tầng trệt** (S, terminal), thang `m` (cột 34–36), tháp canh `y` (44, 3) bắn trái mỗi 2 s ngang chân thang → **tầng 1** (mặt 16): P (11, 16) dưới làn xe `v` (10, 25; làn 4.5–16.5), thang `n` (cột 24–26) → **đỉnh giếng** (mặt 36): sàn B (mặt 41, cột 2–20) cao hơn 5 ô bên trái; hốc L bên phải (mặt 39, cột 27–31, cao 3 ô) có R (29, 39) → **sàn B**: laser `j` (cột 16), drone `d` (11, 44), hai bậc lên → **sàn C** (mặt 49): ba mái tháp O (cột 13–16, 21–24, 29–32, mặt 52), cop `c` (19, 49) tuần tra phố cột 13–31, lối đi (mặt 52) có gai cột 36–38 dưới Egg turret `g` (37, 58) trên gờ cao → cổng (44, 52).
- Nhịp xe ở P: thả bom ở giây 5, 9, 14, 18, 23, 27 … Đứng P ngay sau khi xe đi qua: có mái che thì giữ được khoảng 10 s (bom thứ nhất trúng mái, bom thứ hai trúng người giữ), không mái che chỉ khoảng 5–6 s, ít hơn 6.7 s thang cần.
- Lời giải par 3: lượt 1 lên thang `m`, chờ ở cột 14–15 cho xe qua, đứng P. Lượt 2 nhảy lên đầu tiếng vọng 1 (mái che). Lượt 3 đứng trên thang `n`, tới đỉnh đứng yên khoảng 2 s (bậc), rồi nhảy vào hốc đứng R. Lượt 4 (Wren) trèo lên đầu tiếng vọng 3 trên thang `n`, ở đỉnh nhảy sang sàn B, chờ laser tắt, né drone, lên sàn C, nhảy qua mái tháp (cop bên dưới), chạy qua gai dưới Egg turret, tới cổng.
- Lời giải vụng 4 tiếng vọng: một tiếng vọng làm bậc, một tiếng vọng khác vào hốc giữ R.
- Lách thử (không qua): không mái che (bệ mất trước khi thang tới đỉnh); không bậc (sàn B cao 5 ô); không ai giữ R (laser chặn); từ hốc nhảy sang sàn B (6 ô, cao 2 ô: không tới).
- Memory Fragment FRG_19 "Footsteps": mái hốc (29, 44), cao hơn đỉnh thang 8 ô: hai tiếng vọng chồng nhau trên thang `n`.
- Thoại: `DLG_3-07_Intro` ("The last climb before the core." / "Enough to need all of you."), `_Terminal` (thang thứ hai chạy khi giữ bệ, đỉnh thang thấp hơn tầng trên; "A step does not have to stay a step."), `_Outro` ("Beyond this door is the core. And her.").
- Trang trí: chữ `SERVICE STAIR` (18, 1.5), Mini (1, 30), chữ `FLOOR 199` (17, 15), Kanji (46.5, 22), Scroll (3, 44), chữ `CORE ACCESS` (40, 50).
- Graffiti (3.9): `THIS TIME, DELIVER IT - W.` (26, 47.5) trên tấm sàn dưới ba mái tháp có cop; trả lời câu ở 2-1.

### Màn 3-F: Chronos Core
- maxEchoes / par: 4 / 4 (64 × 42 ô), lượt tối đa 90 s, không Memory Fragment, `Is Finale`. Bố cục trong `/mnt/project-files/task-3.8/design/maps.py` (ảnh `step1/map_3-F.png`, trang trí `step3/map_3-F_decor.png`), sinh bằng `tools/gen_tower_f.py`. Ký tự mới: bệ thứ 4 `W`.
- Ý tưởng: bốn bệ phải giữ **cùng lúc** để mở cửa lõi D (AND P Q R W), và mỗi bệ mở đường tới bệ sau, nên bốn tiếng vọng đi nối tiếp nhau, Wren đi qua chỗ cả bốn đang đứng. Cơ chế và chủ đề trùng nhau: cần mọi phiên bản của mình.
- Bố cục: **tầng 0** (mặt 3): S (4, 3), terminal (6, 3), P (10, 3) ← cửa A (cột 16) → phà `m` (luôn chạy, đi 9 ô) qua hố cột 26–37 → bậc cao 2 ô (cột 38–39) chắn đạn tháp canh `y` (60, 3; bắn trái mỗi 2 s, phát đầu 1 s) → Q (58, 6) trên kệ cột 56–61 (cao hơn làn đạn) ← thang `n` (cột 50–52, LoopWhileOn, lên 10 ô) qua giếng lên **tầng 1** (mặt 13): gai cột 55–56, R (59, 13) ← laser `j` (cột 49) chắn lối sang trái → cầu thang (cột 45–47 mặt 16, cột 41–44 mặt 19), W (42, 19) trên bậc cao nhất → **phòng lõi** (sàn mặt 22, cột 24–40, hở trời): cửa D (cột 38), cổng X (35, 22).
- Lời giải (4 tiếng vọng, cũng là par): lượt 1 đứng P. Lượt 2 qua A, đi phà, núp sau bậc, lên kệ đứng Q. Lượt 3 đi thang `n` lên tầng 1, nhảy qua gai, đứng R. Lượt 4 qua laser đã tắt, lên cầu thang đứng W. Lượt 5 (Wren) đi theo cả bốn, cửa D mở, vào phòng lõi chạm X. Lượt chừng 30–40 s.
- Lách thử (không qua): 3 tiếng vọng rồi Wren tự đứng W: cửa D đóng lại ngay khi Wren rời W, nên không vào kịp phòng lõi. Bậc cao 2 ô (cột 38–39) chắn làn đạn tháp canh, nên người đi phà và người giữ Q an toàn khi núp đúng chỗ.
- Thoại: `DLG_3-F_Intro`, `DLG_3-F_Terminal` (02_Story mục 5). Không có thoại cuối màn: chạm X là đoạn kết.
- Đoạn kết: object `Ending` do builder đặt (03 `EndingSceneBuilder`); Iris đứng X − 5, lõi X − 8.5, đồng hồ trên tường X − 3.5.
- Trang trí (chỉ trên khối đặc): chữ `CHRONOS CORE` (32, 21) dưới sàn phòng lõi, `FLOOR 100` (20, 12), Mini (1, 7), Box (8, 1.5), **Life đỏ** (43, 16) ở cầu thang (biển ấm duy nhất, để bình minh là ánh sáng ấm thật sự đầu tiên), Mini (63, 17), Mini (1, 30) (thấy khi camera lên trời).
- Chơi thử (16/11/2026): người làm chơi được, thấy bố cục ổn, thích đoạn kết; desync / GC / test báo xong, không gửi dòng log.

### Chơi thử Khu 3 (task 3.7)

Người làm chơi 3-1 … 3-5 trong Editor ngày 14/11/2026: giải được, các cách lách không qua, bom ở 3-3 trúng tiếng vọng trên mà không trúng tiếng vọng dưới (tồn đọng #20 đóng); trang trí ổn; đo desync ở 3-3, 3-4, 3-5, GC và EditMode test: người làm báo "mọi thứ đều ổn", không gửi dòng log. Không có góp ý sửa bố cục. Người làm muốn thêm màn dài và khó với đủ kẻ địch: thêm 3-6, 3-7 (task 3.7b) và khu thử thách sau khi phá đảo.

### Chơi thử 3-6, 3-7 (task 3.7b)

Người làm dựng và chơi cả hai màn ngày 15/11/2026. Lần dựng đầu builder báo tháp `O` sai bề rộng vì chữ cop vẽ đè lên ô tháp; đã dời cop ra khoảng trống giữa hai tháp (đường tuần tra giữ nguyên). Sau đó không có góp ý về bố cục. Trang trí, desync ở 3-6 / 3-7, GC và EditMode test: người làm báo xong, không gửi dòng log. **Quy tắc rút ra:** không vẽ chữ kẻ địch lên ô tháp `O` / `U`; đặt ở khoảng trống rồi chỉnh đường tuần tra.

## 4. Mẫu thiết kế chi tiết (điền cho từng màn)

```
## Màn X-Y: <Tên>
- Mục tiêu người chơi:
- Cơ chế giới thiệu / kiểm tra:
- maxEchoes / par / maxRunDuration:
- Lời giải dự kiến (từng lượt):
  - Lượt 1:
  - Lượt 2:
- Lời giải sai thường gặp và cách màn chơi phản hồi:
- Lách thử (phải không qua với ít tiếng vọng hơn):
- Chi tiết cốt truyện:
- Vị trí Memory Fragment (tuỳ chọn, cần khám phá thêm):
- Sơ đồ (ảnh chụp graybox):
- Trạng thái: Graybox / Đã test / Đã trang trí / Hoàn thành
```

## 5. Quy trình làm một màn

1. Phác sơ đồ trên giấy (hoặc sơ đồ chữ), ghi lời giải và các cách lách; tính độ cao / khoảng cách bằng số liệu ở mục 1.
2. Graybox: thêm `LevelDataSO`, `DLG_` và sơ đồ vào `<Khu>Blueprints.cs`, chạy EchoGame → Level → Build Graybox Levels (Khu 1) hoặc Build Skyline Levels (Khu 2, đồ trang trí cũng ghi trong sơ đồ `Props`) hoặc Build Tower Levels (Khu 3, `TowerBlueprints`) (scene + Scene List); thêm level data vào `LevelCatalog`.
3. Tự chơi và nhờ ít nhất một người khác chơi thử, không gợi ý.
4. Điều chỉnh sơ đồ, dựng lại; khi đã chốt mới trang trí bằng Decor, đèn, chữ trên tường, âm thanh (sau đó không chạy lại builder).
5. Cập nhật trạng thái trong file này và trong 07_Progress.
