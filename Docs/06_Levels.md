# 06 — Thiết kế màn chơi

> Phiên bản: v0.2.1 — 02/11/2026 (Khu 1 thiết kế ở task 2.15, chơi thử và chốt ở 2.16; tổng 18 màn)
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

## 2. Danh sách màn

### Khu 1 — The Undercity (Warped City) — đã chốt (task 2.15)

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 1-1 | Post Office 9 | Di chuyển, nhảy giữ phím, terminal, chết = đặt lại | 0 | 0 | Bậc 2 ô, hố gai 4 ô, gờ 3 ô phải giữ Space | ARC giao nhiệm vụ; Memory Fragment 1 |
| 1-2 | First Echo | Bệ áp lực, cửa, phím F | 1 | 1 | Một bệ giữ một cửa; đứng lên bệ, bấm F, rồi đi qua khi tiếng vọng giữ bệ | ARC giải thích Echo Recorder; Memory Fragment 2 |
| 1-3 | Stepping Stone | Tiếng vọng làm bệ đứng | 1 | 1 | Tường cao 5 ô, đứng lên đầu tiếng vọng để leo | Thoại cuối: tiếng vọng lạ chạy ngang qua |
| 1-4 | Two Hands | Cần gạt, chồng 2 tiếng vọng, thứ tự lượt | 2 | 2 | Cần gạt mở cửa A; bệ ở chân gờ 8 ô giữ cửa B; leo lên 2 tiếng vọng chồng nhau | Chữ trên tường: 19:47 |
| 1-5 | Countdown | Nút hẹn giờ, logic AND, căn thời điểm | 2 | 2 | Một lần bấm nút mở cả cửa D lẫn cửa C (C = nút AND bệ trong hố); tiếng vọng phải chờ rồi mới bấm | Kết hồi: tiếng vọng mang túi thư |

### Khu 2 — The Skyline (Warped City 2) — 7 màn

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

## 3. Thiết kế chi tiết Khu 1

Bố cục chính thức nằm trong `Scripts/Editor/Level/UndercityBlueprints.cs` (sơ đồ chữ, toạ độ ô = cột / hàng tính từ góc dưới trái). Ảnh sơ đồ: `/mnt/project-files/task-2.15/map_1-X.png` (ngoài repo).

### Màn 1-1: Post Office 9
- Mục tiêu người chơi: rời bưu cục, tới cổng.
- Cơ chế giới thiệu / kiểm tra: chạy, nhảy, giữ Space để nhảy cao, terminal (E), chết thì được đặt lại.
- maxEchoes / par / maxRunDuration: 0 / 0 / không giới hạn (52 × 16 ô).
- Lời giải dự kiến: bậc 2 ô → nhảy qua hố gai 4 ô → giữ Space lên gờ 3 ô → xuống, tới cổng.
- Lời giải sai thường gặp và cách màn chơi phản hồi: nhấp Space không lên được gờ 3 ô → học giữ phím; rơi xuống gai → chết, về đầu màn ngay, không mất gì.
- Chi tiết cốt truyện: `DLG_1-01_Intro` (02_Story mục 8), `DLG_1-01_Terminal` (cách nhảy, rơi thì được đặt lại), `DLG_1-01_Outro` (ARC glitch "Only ever yo— only you").
- Vị trí Memory Fragment: FRG_01 "Day One" trên bệ lơ lửng (cột 26–28, mặt hàng 10); từ đỉnh gờ 3 ô nhảy ngược sang trái.
- Trạng thái: Đã test (graybox dùng tile thật, 31/10/2026). Trang trí sau chơi thử 2.16.

### Màn 1-2: First Echo
- Bố cục M1 (giữ nguyên). Memory Fragment FRG_02 dời ra sau lưng điểm xuất phát: gờ 1 ô sát tường trái (ô (-21, -2)), fragment ở (-20.5, 0.5).
- Trạng thái: Hoàn thành.

### Màn 1-3: Stepping Stone
- Mục tiêu: lên tường cao 5 ô tới cổng.
- maxEchoes / par / maxRunDuration: 1 / 1 / 60 s (40 × 16 ô).
- Lời giải: lượt 1 chạy tới chân tường, F. Lượt 2 nhảy lên đầu tiếng vọng (4.9) rồi lên tường (7).
- Lách thử (không qua): nhảy thẳng lên tường; nhảy từ thùng (cách tường 7 ô).
- Chi tiết cốt truyện: `DLG_1-03_Intro`, `_Terminal` ("Higher ground makes a higher step."), `_Outro` (tiếng vọng lạ). **Đề xuất (chưa làm):** sprite tiếng vọng lạ chạy ở nền.
- Memory Fragment FRG_03 "Warning": kệ cao (cột 2–9, mặt hàng 9). Phải cho tiếng vọng đứng **trên thùng** (cao 2) rồi leo lên đầu nó (với tới 10.4); tiếng vọng đứng dưới sàn thì chỉ tới 8.4.
- Trạng thái: Đã test (graybox dùng tile thật, 31/10/2026). Trang trí sau chơi thử 2.16.

### Màn 1-4: Two Hands
- Mục tiêu: qua cửa A, lên gờ cao 8 ô, qua cửa B.
- Nối tín hiệu: A ← cần gạt L (OR); B ← bệ P (OR).
- maxEchoes / par / maxRunDuration: 2 / 2 / 60 s (50 × 18 ô).
- Lời giải: lượt 1 gạt cần, qua A, đứng lên bệ P sát chân gờ, F. Lượt 2 theo sau, nhảy lên đầu tiếng vọng 1, F. Lượt 3 leo tiếng vọng 1 → tiếng vọng 2 → gờ (với tới 11.25, gờ cao 10), qua B.
- Lời giải sai: ghi lượt đứng bệ mà không gạt cần → cửa A đóng, tiếng vọng không tới bệ (Q để xoá).
- Lách thử (không qua với 1 tiếng vọng): một tiếng vọng gạt cần + đứng bệ, Wren leo lên đầu nó → thiếu 1.6 ô.
- Chi tiết cốt truyện: chữ "19:47" trên tường; `DLG_1-04_Intro` (chồng tiếng vọng, thứ tự lượt), `_Terminal`, `_Outro` (19:47, "Seven years? It felt like one night.").
- Memory Fragment FRG_04 "Override": bệ lơ lửng (cột 28–29, mặt hàng 11); từ trên gờ nhảy xa 4 ô sang trái.
- Lịch sử: bản 1 (giếng + cần gạt, bệ giữ cửa), bản 2 (thêm gờ 5 ô) bị đánh giá dễ; bản 3 chồng tiếng vọng (31/10/2026).
- Trạng thái: Đã test (graybox dùng tile thật, 31/10/2026). Trang trí sau chơi thử 2.16.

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
- Trạng thái: Đã test (graybox dùng tile thật, 31/10/2026). Trang trí sau chơi thử 2.16.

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
2. Graybox: thêm `LevelDataSO`, `DLG_` và sơ đồ vào `<Khu>Blueprints.cs`, chạy EchoGame → Level → Build Graybox Levels (scene + Scene List); thêm level data vào `LevelCatalog`.
3. Tự chơi và nhờ ít nhất một người khác chơi thử, không gợi ý.
4. Điều chỉnh sơ đồ, dựng lại; khi đã chốt mới trang trí bằng Decor, đèn, chữ trên tường, âm thanh (sau đó không chạy lại builder).
5. Cập nhật trạng thái trong file này và trong 07_Progress.
