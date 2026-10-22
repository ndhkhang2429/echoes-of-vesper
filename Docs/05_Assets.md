# 05 — Danh mục asset

> Phiên bản: v0.1 — 22/10/2026
> Trạng thái: ✅ đã có và đã xác nhận · ❓ cần kiểm tra sau khi tải · 🛠️ tự làm · ❌ chưa có
> **[CẦN BỔ SUNG]** Sau khi tải và mở từng bộ asset, cập nhật lại các dòng ❓ với tên file và số frame thật.

---

## 1. Nguồn asset chính

| Bộ | Tác giả | License | Nguồn tải | Ghi chú |
|---|---|---|---|---|
| Warped City | ansimuz | CC0 (art) | itch.io, bản "Name your own price" — tải miễn phí | Dùng cho Khu 1 |
| Warped City 2 | ansimuz | CC0 | itch.io / OpenGameArt | Dùng cho Khu 2 |
| Kenney audio packs | Kenney | CC0 | kenney.nl | SFX bổ sung |
| jsfxr / ChipTone | — | Âm thanh tự tạo | Web | SFX retro tự tạo |

Không dùng: bản Warped City trên Unity Asset Store (trả phí), addon 9 USD (chưa cần). Không trộn với Kenney Pixel Platformer (18x18, khác phong cách).

## 2. Warped City — nội dung bản miễn phí

| Thành phần | Theo mô tả trang | Trạng thái | Chi tiết thực tế |
|---|---|---|---|
| Background parallax | 3 lớp | ❓ | [CẦN BỔ SUNG] tên file, kích thước |
| Tileset | 16x16 đầy đủ | ❓ | [CẦN BỔ SUNG] |
| Props, items, VFX | Có | ❓ | [CẦN BỔ SUNG] liệt kê props dùng được cho giải đố |
| Nhân vật chính | 10 animation | ❓ | [CẦN BỔ SUNG] tên animation + số frame |
| Kẻ địch | 2 loại có animation | ❓ | [CẦN BỔ SUNG] loại nào, bay hay đứng |
| Phương tiện | 4 | ❓ | Dùng làm trang trí nền |
| Nhạc | — | ❓ | [CẦN BỔ SUNG] kiểm tra có file nhạc trong bản tải không |

### Animation nhân vật cần cho game

| Animation cần | Có trong asset? | Thay thế nếu thiếu |
|---|---|---|
| Idle | ❓ | — |
| Run | ❓ | — |
| Jump (lên) | ❓ | — |
| Fall (xuống) | ❓ | Dùng frame cuối của Jump |
| Land | ❓ | Bỏ qua, dùng squash nhẹ bằng code |
| Interact | ❓ | Dùng idle + hiệu ứng tia sáng |
| Death / tan biến | ❓ | 🛠️ Shader dissolve |
| Tạo tiếng vọng | — | 🛠️ Shader + particle |

## 3. Warped City 2 — nội dung

[CẦN BỔ SUNG] toàn bộ sau khi tải. Ghi rõ: tileset, background, props, kẻ địch, có nhạc hay không.

## 4. Thành phần giải đố

| Thành phần | Nguồn | Trạng thái |
|---|---|---|
| Bệ áp lực | Props Warped City hoặc 🛠️ vẽ 16x16 | ❓ |
| Cửa | Props hoặc 🛠️ | ❓ |
| Cần gạt | 🛠️ vẽ 16x16 | ❌ |
| Nút hẹn giờ | 🛠️ bệ áp lực đổi màu + vòng tròn đếm ngược bằng code | 🛠️ |
| Nền di động | Tile có sẵn ghép lại | ❓ |
| Rào laser | 🛠️ LineRenderer + 2D Light | 🛠️ |
| Cổng thoát | Props hoặc 🛠️ cửa phát sáng | ❓ |
| Terminal ARC | Props (màn hình) | ❓ |
| Memory Fragment | 🛠️ sprite nhỏ phát sáng + particle | 🛠️ |
| Gai | Tileset | ❓ |

Khi tự vẽ: dùng đúng bảng màu của Warped City (lấy màu bằng eyedropper từ sprite gốc) để giữ đồng bộ. Công cụ gợi ý: Aseprite hoặc LibreSprite (miễn phí).

## 5. Hiệu ứng tự làm

| Hiệu ứng | Cách làm |
|---|---|
| Tiếng vọng | Shader Graph: tint xanh lơ, alpha 0.6, viền sáng, nhiễu sọc theo thời gian |
| Tan biến / chết | Shader dissolve với noise texture |
| Ánh sáng | URP 2D Light (Spot, Point, Freeform) |
| Bụi khi tiếp đất, tia khi tạo echo | Particle System, sprite 1–2 pixel |
| Chuyển cảnh | Fullscreen shader hoặc UI fade |

## 6. Âm thanh

| Loại | Nguồn | Trạng thái |
|---|---|---|
| Nhạc Khu 1 | Nhạc kèm Warped City (nếu có) hoặc Pixabay | ❓ |
| Nhạc Khu 2 | [CẦN BỔ SUNG] | ❌ |
| Nhạc Khu 3 | [CẦN BỔ SUNG] | ❌ |
| Nhạc menu | [CẦN BỔ SUNG] | ❌ |
| Nhạc kết | [CẦN BỔ SUNG] — nên khác hẳn, nhẹ nhàng | ❌ |
| SFX nhân vật (bước chân, nhảy, tiếp đất) | Kenney / jsfxr | ❌ |
| SFX giải đố (nút, cửa, cần gạt, laser) | Kenney / jsfxr | ❌ |
| SFX tiếng vọng (tạo, tan, phát lại) | jsfxr + reverb trong Audio Mixer | ❌ |
| SFX UI, terminal (gõ chữ) | Kenney UI audio | ❌ |
| Âm thanh môi trường (gió, mưa neon, xe bay xa) | Freesound / Pixabay | ❌ |

Khi chọn nhạc ngoài: kiểm tra license từng bài, ghi ngay vào mục 8.

## 7. Font

Game dùng tiếng Anh nên chỉ cần font pixel hỗ trợ ký tự Latin cơ bản; lựa chọn rất nhiều (Google Fonts, itch.io), chỉ cần kiểm tra license cho phép dùng trong game.
- Tạo TextMeshPro Font Asset với Atlas Render Mode = Raster (không dùng SDF cho font pixel nhỏ).

| Mục đích | Font | License | Trạng thái |
|---|---|---|---|
| Tiêu đề | [CẦN BỔ SUNG] | | ❌ |
| Nội dung, hội thoại | [CẦN BỔ SUNG] | | ❌ |

## 8. Credits (cập nhật liên tục)

```
Art: "Warped City", "Warped City 2" by Luis Zuno (ansimuz) — CC0
Music: [CẦN BỔ SUNG — nếu dùng nhạc của Pascal Belisle kèm Warped City, ghi credit theo yêu cầu]
SFX: Kenney (kenney.nl) — CC0
[Bổ sung từng nguồn khi thêm]
```
