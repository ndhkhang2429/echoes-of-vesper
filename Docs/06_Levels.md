# 06 — Thiết kế màn chơi

> Phiên bản: v0.1 (dàn ý) — 22/10/2026
> Tên màn hiển thị trong game bằng tiếng Anh.
> Bố cục chi tiết từng màn **[CẦN BỔ SUNG]** khi thiết kế trên graybox.

---

## 1. Nguyên tắc thiết kế

1. **Mỗi màn một ý tưởng.** Một cơ chế mới hoặc một cách dùng mới của cơ chế cũ.
2. **Giới thiệu → kiểm tra → biến tấu.** Màn đầu dạy an toàn, màn sau kiểm tra, màn sau nữa thêm một biến số.
3. **Nhìn là hiểu.** Người chơi thấy được toàn bộ câu đố (hoặc gần hết) ngay khi vào màn.
4. **Par hợp lý.** Par = số tiếng vọng tối thiểu. Thiết kế để giải được với par, và vẫn giải được (vụng hơn) với số tiếng vọng tối đa.
5. **Kích thước nhỏ.** Một màn rộng 1–3 màn hình (1 màn hình = 24 × 13.5 tile ở 384 × 216; màn nhỏ nhất 24 × 14 tile để camera không lộ ra ngoài).
6. **Kể chuyện qua môi trường.** Mỗi màn có ít nhất một chi tiết cốt truyện: terminal, chữ trên tường, hoặc Memory Fragment.

## 2. Danh sách màn

### Khu 1 — The Undercity (Warped City)

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 1-1 | Post Office 9 | Di chuyển, nhảy, terminal | 0 | 0 | Đường ngắn dạy điều khiển | ARC giao nhiệm vụ, Memory Fragment 1 |
| 1-2 | First Echo | Bệ áp lực, cửa, phím F | 1 | 1 | Một bệ giữ một cửa; đứng lên bệ, bấm F, rồi đi qua khi tiếng vọng giữ bệ | ARC giải thích Echo Recorder; Memory Fragment 2 "My Sister" (tạm đặt giữa phòng trên cao, chọn chỗ thật ở 2.15) |
| 1-3 | Stepping Stone | Tiếng vọng làm bệ đứng | 1 | 1 | Bức tường cao 5 ô (Wren nhảy tối đa 3.5 ô; echo cao ≈2.9 ô nên đứng trên đầu echo thì với tới ≈6.4 ô), phải đứng lên đầu tiếng vọng | Thấy tiếng vọng lạ chạy qua nền |
| 1-4 | Two Hands | Cần gạt, 2 tiếng vọng | 2 | 2 | Hai cửa nối tiếp cần hai nguồn giữ cùng lúc | Chữ trên tường: 19:47 |
| 1-5 | Countdown | Nút hẹn giờ, logic AND | 2 | 2 | Cửa cuối cần nút hẹn giờ và bệ áp lực cùng bật; phải căn thời điểm | Kết hồi: tiếng vọng mang túi thư |

### Khu 2 — The Skyline (Warped City 2)

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 2-1 | Rooftops | Nền di động | 2 | 1 | Tiếng vọng giữ bệ để nền di động chạy | Graffiti "DON'T LET HER READ THE LETTER — W." |
| 2-2 | Light Fence | Rào laser | 2 | 2 | Laser chỉ tắt khi bệ được giữ; tiếng vọng phải giữ đúng lúc Wren đi qua | Nhật ký Iris chuyển giọng |
| 2-3 | Decoy | Kẻ địch tuần tra | 2 | 1 | Tiếng vọng đi trước dụ drone, Wren đi đường khác | ARC lỡ lời "You're faster this time." |
| 2-4 | Drift | Tiếng vọng bị lệch khi môi trường đổi | 3 | 2 | Câu đố dựa trên việc tiếng vọng bị chặn và đi lệch có chủ đích | — |
| 2-5 | Skyline | Tổng hợp Khu 2 | 3 | 3 | Laser + nền di động + kẻ địch | Kết hồi: hàng trăm tiếng vọng hướng về tháp |

### Khu 3 — Chronos Tower (tái dùng tileset, đổi ánh sáng)

| Màn | Tên (in-game) | Cơ chế mới | Max echo | Par | Ý tưởng câu đố | Cốt truyện |
|---|---|---|---|---|---|---|
| 3-1 | Tower Lobby | Kết hợp, tháp canh | 3 | 2 | Tháp canh bắn theo chu kỳ, tiếng vọng làm lá chắn | Nhật ký cuối của Iris |
| 3-2 | Elevator Shaft | Câu đố dọc | 3 | 3 | Leo lên nhờ nền di động nối tiếp | ARC thừa nhận sự thật |
| 3-3 | Control Room | Logic phức tạp | 4 | 3 | Nhiều bộ nhận AND / OR / TOGGLE | ARC quyết định giúp Wren |
| 3-F | Chronos Core | Dùng tất cả | 4 | 4 | Bốn bệ phải giữ cùng lúc để mở lõi; Wren cần mọi phiên bản của mình | Gặp Iris, trao thư, kết thúc |

Tổng: 14 màn.

## 3. Mẫu thiết kế chi tiết (điền cho từng màn)

```
## Màn X-Y: <Tên>
- Mục tiêu người chơi:
- Cơ chế giới thiệu / kiểm tra:
- maxEchoes / par / maxRunDuration:
- Lời giải dự kiến (từng lượt):
  - Lượt 1:
  - Lượt 2:
- Lời giải sai thường gặp và cách màn chơi phản hồi:
- Chi tiết cốt truyện:
- Vị trí Memory Fragment (tuỳ chọn, cần khám phá thêm):
- Sơ đồ (ảnh chụp graybox):
- Trạng thái: Graybox / Đã test / Đã trang trí / Hoàn thành
```

## 4. Quy trình làm một màn

1. Phác sơ đồ trên giấy, ghi lời giải.
2. Graybox bằng tile đơn sắc trong scene Sandbox.
3. Tự chơi và nhờ ít nhất một người khác chơi thử, không gợi ý.
4. Điều chỉnh, rồi mới trang trí bằng tileset thật, ánh sáng, âm thanh.
5. Cập nhật trạng thái trong file này và trong 07_Progress.
