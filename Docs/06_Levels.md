# 06 — Thiết kế màn chơi

> Phiên bản: v0.3.2 — 10/11/2026 (Khu 1 thiết kế ở task 2.15, chơi thử, sửa và trang trí ở 2.16; tổng 18 màn; phân bổ kẻ địch Khu 2–3; quy tắc đặt drone và cop (3.2), tháp canh và egg turret (3.3), Patrol Cruiser (3.3b))
> Tên màn hiển thị trong game bằng tiếng Anh.
> Bố cục chi tiết màn Khu 2–3 **[CẦN BỔ SUNG]** khi thiết kế trên graybox (task 3.5, 3.7).

---

## 1. Nguyên tắc thiết kế

1. **Mỗi màn một ý tưởng.** Một cơ chế mới hoặc một cách dùng mới của cơ chế cũ.
2. **Giới thiệu → kiểm tra → biến tấu.** Màn đầu dạy an toàn, màn sau kiểm tra, màn sau nữa thêm một biến số.
3. **Nhìn là hiểu.** Người chơi thấy được toàn bộ câu đố (hoặc gần hết) ngay khi vào màn.
4. **Par hợp lý.** Par = số tiếng vọng tối thiểu. Thiết kế để giải được với par, và vẫn giải được (vụng hơn) với số tiếng vọng tối đa. Mỗi màn ghi rõ các cách "lách" với ít tiếng vọng hơn và kiểm tra chúng không qua được.
5. **Kích thước nhỏ.** Một màn rộng 1–3 màn hình (1 màn hình = 24 × 13.5 tile ở 384 × 216; màn nhỏ nhất 24 × 14 tile để camera không lộ ra ngoài).
6. **Kể chuyện qua môi trường.** Mỗi màn có ít nhất một chi tiết cốt truyện: terminal, chữ trên tường, hoặc Memory Fragment.
7. **Memory Fragment là thử thách phụ.** Đặt ở chỗ phải khám phá hoặc phải dùng cơ chế theo cách khác đường chính (vd. tiếng vọng đứng trên chỗ cao hơn), không chặn đường chính.

**Số liệu dùng khi thiết kế** (`PlayerMovement`, prefab Wren): Wren rộng 0.75, cao 2.875 ô (lối đi cao ≥ 3 ô); nhảy cao nhất 3.5 ô (bậc 3 ô leo được, 4 ô thì không); nhảy xa khoảng 5 ô khi chạy hết tốc (hố 4 ô dễ, cách ≥ 7 ô là không qua); đứng trên đầu tiếng vọng +2.875 ô (với tới khoảng 6.4 ô so với chân tiếng vọng, hai tiếng vọng chồng nhau khoảng 9.25 ô); chạy 7 ô/giây; nút hẹn giờ mặc định 3 giây.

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

### Khu 2 — The Skyline (Warped City 2) — 7 màn

**Khối dựng Khu 2 (3.4)** trong sơ đồ chữ: `#` mái tím (phiến lơ lửng tự có cột đỡ), `=` mái gạch đỏ (tường, khối, đáy hố), `O` / `U` tháp tròn rộng 4 ô (tháp trụ / mái vòm), vẽ từ hàng mái xuống chân. Tháp đứng sau đường đi: Wren đi xuyên thân, đứng dưới nhảy lên được mái (mái là bệ một chiều, cao ≤ 3 ô so với chỗ đứng thì nhảy tới). Mỗi màn 1–2 tháp, đặt ở chỗ cần thêm độ cao hoặc cho đẹp; phần còn lại dùng `#` / `=`. Thử khối mới trong `Sandbox_Skyline`.

Các màn đánh dấu *(mới)* được thêm ngày 31/10/2026 để độ khó trải dài; dùng lại cơ chế của khu, không thêm cơ chế mới. Tên, số tiếng vọng và ý tưởng của màn mới là **[CẦN BỔ SUNG]** (đề xuất, chốt ở task 3.5).

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 2-1 | Rooftops | Nền di động | 2 | 1 | Tiếng vọng giữ bệ để nền di động chạy | Graffiti "DON'T LET HER READ THE LETTER — W." |
| 2-2 | *(mới)* Cargo Lift | Kiểm tra: nền di động + chồng tiếng vọng | 2 | 2 | **[CẦN BỔ SUNG]** Đề xuất: tiếng vọng đứng trên nền di động làm bậc ở độ cao khác nhau | — |
| 2-3 | Light Fence | Rào laser | 2 | 2 | Laser chỉ tắt khi bệ được giữ; tiếng vọng phải giữ đúng lúc Wren đi qua | Nhật ký Iris chuyển giọng |
| 2-4 | Decoy | Kẻ địch tuần tra | 2 | 1 | Tiếng vọng đi trước dụ drone, Wren đi đường khác | ARC lỡ lời "You're faster this time." |
| 2-5 | *(mới)* Patrol Route | Kiểm tra: drone + laser + nút hẹn giờ | 3 | 2 | **[CẦN BỔ SUNG]** Đề xuất: một tiếng vọng dụ drone trong lúc tiếng vọng khác bấm nút tắt laser | — |
| 2-6 | Drift ⭐ | Tiếng vọng bị lệch khi môi trường đổi | 3 | 2 | Câu đố dựa trên việc tiếng vọng bị chặn và đi lệch có chủ đích | — |
| 2-7 | Skyline | Tổng hợp Khu 2 | 3 | 3 | Laser + nền di động + kẻ địch | Kết hồi: hàng trăm tiếng vọng hướng về tháp |

### Khu 3 — Chronos Tower (tái dùng tileset, đổi ánh sáng) — 5 màn + màn kết

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 3-1 | Tower Lobby | Kết hợp, tháp canh | 3 | 2 | Tháp canh bắn theo chu kỳ, tiếng vọng làm lá chắn | Nhật ký cuối của Iris |
| 3-2 | *(mới)* Turret Hall | Kiểm tra: tháp canh + chồng tiếng vọng | 3 | 3 | **[CẦN BỔ SUNG]** Đề xuất: lá chắn bằng tiếng vọng ở nhiều độ cao | — |
| 3-3 | Elevator Shaft ⭐ | Câu đố dọc | 3 | 3 | Leo lên nhờ nền di động nối tiếp | ARC thừa nhận sự thật |
| 3-4 | *(mới)* Server Room | Kiểm tra: logic TOGGLE | 4 | 3 | **[CẦN BỔ SUNG]** Đề xuất: cửa TOGGLE, thứ tự các tiếng vọng chạm bệ quyết định cửa mở hay đóng | — |
| 3-5 | Control Room | Logic phức tạp | 4 | 3 | Nhiều bộ nhận AND / OR / TOGGLE | ARC quyết định giúp Wren |
| 3-F | Chronos Core | Dùng tất cả | 4 | 4 | Bốn bệ phải giữ cùng lúc để mở lõi; Wren cần mọi phiên bản của mình | Gặp Iris, trao thư, kết thúc |

Tổng: 18 màn (5 + 7 + 6).

### Phân bổ kẻ địch và điểm nhấn Khu 2–3 (đề xuất 06/11/2026, chốt ở 3.5 / 3.7)

Mỗi màn có **tối đa một** thứ mới (cơ chế hoặc kẻ địch, xem 01_GDD mục 7) để không màn nào giống màn trước; màn cuối khu ghép lại. Xe bay chạy ngang nền (task 2.17) có ở mọi màn Khu 1 và menu chính. Mỗi màn Khu 1 có 2–3 biển neon nhấp nháy và 1 đèn giao thông trong object `Props` (toạ độ ở từng màn bên dưới, quy tắc đặt ở 04_Conventions).

| Màn | Thứ mới | Kẻ địch có mặt | Vai trò của tiếng vọng với kẻ địch |
|---|---|---|---|
| 2-1 Rooftops | Nền di động | — | — |
| 2-2 Cargo Lift | Tháp canh (bắn theo nhịp) | Tháp canh | Chưa cần; học đọc nhịp bắn và né |
| 2-3 Light Fence | Rào laser | Tháp canh | — |
| 2-4 Decoy | Drone tuần tra | Drone | Mồi nhử: tiếng vọng đi trước, drone lao theo |
| 2-5 Patrol Route | Cop tuần tra | Cop, drone | Tiếng vọng đứng chắn đạn cop hoặc dụ cop quay đầu |
| 2-6 Drift ⭐ | Tiếng vọng đi lệch có chủ đích | Drone | Tiếng vọng bị drone làm tan biến giữa đường là một phần câu đố |
| 2-7 Skyline | Ghép Khu 2 | Tháp canh, drone, cop | Mọi cách trên |
| 3-1 Tower Lobby | Lá chắn bằng tiếng vọng | Tháp canh | Tiếng vọng đứng chắn đạn cho Wren đi qua |
| 3-2 Turret Hall | Egg turret (ngắm mục tiêu gần nhất) | Egg turret, tháp canh | Tiếng vọng kéo hướng ngắm ra xa Wren |
| 3-3 Elevator Shaft ⭐ | Patrol Cruiser (xe cảnh sát bay thả đạn) | Patrol Cruiser | Tiếng vọng đứng dưới làn bay để hút đạn rơi |
| 3-4 Server Room | Logic TOGGLE | Cop | — |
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
- **Lá chắn (3-1):** một tiếng vọng đứng giữa tháp và Wren nuốt **một** phát rồi tan biến, cho Wren đúng một chu kỳ để đi qua. Muốn qua đoạn dài cần nhiều tiếng vọng hoặc chồng ở nhiều độ cao (3-2 đề xuất).
- **Egg turret** ngắm mục tiêu gần nhất trong 8 ô mọi hướng, báo trước 0.6 s, rồi bắn loạt 3 viên theo hướng **đã khoá**: chạy khỏi chỗ đứng sau khi thấy nháy đỏ là né được. Tường, cửa đóng chắn tầm nhìn: nấp sau khối là an toàn.
- **Mồi nhử (3-2):** tiếng vọng đi vào gần trứng hơn Wren thì trứng ngắm tiếng vọng. Viên đầu trúng tiếng vọng, hai viên sau **bay tiếp** theo đường đó, nên Wren không được đứng sau tiếng vọng trên cùng đường đạn; đứng lệch độ cao hoặc ngoài tầm 12 ô.
- Egg turret cao 3.25 ô: Wren nhảy qua được (nhảy 3.5 ô) nhưng sát; chạm thân là chết.

**Quy tắc thiết kế với Patrol Cruiser (task 3.3b):**
- Xe bay theo làn và nhịp **không phụ thuộc ai**, nên mỗi lượt xe ở đúng chỗ đó vào đúng giây đó: người chơi học được "giây thứ mấy xe ở trên đầu chỗ nào". Ghi vị trí xe ở từng nhịp vào thiết kế màn (làn 12 ô, 3 ô/s, dừng 0.5 s mỗi đầu: vòng lặp 9 s).
- Xe chỉ thả khi có người trong cột rộng 2 ô dưới cửa thả, nên đứng ngoài cột lúc nhịp tới là an toàn. Bom rơi thẳng từ giữa xe: lệch 1 ô vẫn bị thả nhưng bom rơi cạnh. Báo trước 0.4 s (nháy đỏ) chỉ khi có người bên dưới.
- Tường, sàn, cửa đóng, nền di động nằm giữa xe và mục tiêu chắn cả tầm nhìn lẫn bom: đứng dưới mái che là an toàn.
- **Hứng bom (3-3):** tiếng vọng đứng **cao hơn** Wren trong cùng cột (trên nền di động, bậc thang của giếng) nuốt quả bom rồi tan biến, cho Wren bên dưới một nhịp an toàn. Tiếng vọng và Wren đứng cùng độ cao, cùng chỗ thì bom trúng cả hai. Chưa thử được trong Sandbox phẳng, thử khi dựng 3-3 (07 tồn đọng #20).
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
2. Graybox: thêm `LevelDataSO`, `DLG_` và sơ đồ vào `<Khu>Blueprints.cs`, chạy EchoGame → Level → Build Graybox Levels (Khu 1) hoặc Build Skyline Levels (Khu 2) (scene + Scene List); thêm level data vào `LevelCatalog`.
3. Tự chơi và nhờ ít nhất một người khác chơi thử, không gợi ý.
4. Điều chỉnh sơ đồ, dựng lại; khi đã chốt mới trang trí bằng Decor, đèn, chữ trên tường, âm thanh (sau đó không chạy lại builder).
5. Cập nhật trạng thái trong file này và trong 07_Progress.
