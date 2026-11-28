# 05 — Danh mục asset

> Phiên bản: v0.18 — 28/11/2026 (5.1: icon game `tex_app_icon` ghép từ asset có sẵn, không thêm asset ngoài). Trước đó v0.17 — 25/11/2026 (4.4d: 8 sprite phụ kiện tự vẽ `spr_acc_*`, không thêm asset ngoài). Trước đó v0.16 — 24/11/2026 (4.4c: 6 bộ màu Wren tô lại tự động, `Art/Sprites/Wardrobe`, không thêm asset ngoài). Trước đó v0.15 — 23/11/2026 (4.4b: `spr_ui_star`, 4 SFX sao `sfx_star_get_01..03`, `sfx_star_lost_01`). Trước đó v0.14 — 23/11/2026 (4.4: mục 8 là nội dung màn Credits trong game, `Data/UI/Credits`). Trước đó v0.13 — 23/11/2026 (4.2: nhạc phân lớp bằng hiệu ứng mixer, không thêm file nhạc). Trước đó v0.12 — 23/11/2026 (4.1c: `spr_exit` vẽ lại 28 × 56, thêm 4 frame cửa cuốn `spr_exit_closed`, `spr_exit_open_1..3`). Trước đó v0.11 — 19/11/2026 (4.1: `mat_Dust`, `sg_RunRewind` / `mat_RunRewind`, co giãn và bụi). Trước đó v0.10 — 17/11/2026 (3.10: nhạc Khu 2, Khu 3, menu, kết; nguồn Robot Meadows, Eric Matyas). Trước đó v0.9 — 16/11/2026 (3.8: sprite đoạn kết (Iris, lõi, thư, mặt trời), `vol_Dawn`, âm thanh và nhạc kết tự tổng hợp; gói Super Grotto Escape cho Chương 2)
> Trạng thái: ✅ đã có · 🛠️ tự làm · ❌ chưa có
> Mọi asset ngoài nằm trong `Assets/ThirdParty/`, không chỉnh sửa ảnh gốc.

---

## 1. Nguồn asset

| Bộ | Tác giả | License | Ghi chú |
|---|---|---|---|
| Warped City | Luis Zuno (ansimuz) | CC0, không bắt buộc ghi credit | Khu 1; nhân vật chính Wren |
| Warped City 2 | Luis Zuno (ansimuz) | CC0, không bắt buộc ghi credit | Khu 2; kèm 2 bản nhạc |
| Warped: Super Grotto Escape | Ansimuz | CC0 (name-your-price, miễn phí) | Dự kiến cho Chương 2 (mốc M6, sau khi Chương 1 phát hành): tileset hang 16 × 16, nền, nhân vật, kẻ địch (có cua), đồ vật, nhạc. Chưa tải vào project; kiểm tra file giấy phép trong gói ở task 6.1 |
| Ambient Synths | Robot Meadows (itch.io `robotmeadows`) | Miễn phí (name-your-price); tác giả ghi "free to use this music however you like, no credits in any form are necessary" | Nhạc menu (`Observation`) và nhạc kết (`Reunion`), task 3.10. Lưu ảnh trang itch làm bằng chứng giấy phép |
| Lost and Faltering | Eric Matyas (soundimage.org), tải ở OpenGameArt | CC-BY, **bắt buộc ghi credit** (mục 8) | Nhạc Khu 3, task 3.10. Lưu ảnh trang OpenGameArt |
| Kenney audio packs | Kenney | CC0 | Dự phòng, chưa dùng (SFX hiện tại tự tổng hợp, xem mục 6) |

Không dùng: bản trả phí trên Unity Asset Store, các bộ sưu tập trả phí, Kenney Pixel Platformer (khác kích thước tile).

## 2. Warped City — `ThirdParty/WarpedCity/`

### Môi trường (`ENVIRONMENT/`)
| File | Kích thước | Ghi chú |
|---|---|---|
| `tileset.png` | 384 × 256 | 24 × 16 ô 16×16; cắt Multiple, Grid 16×16 (107 ô). **Không có bộ tile mặt đất có viền/góc**, chỉ có mảnh mặt tiền (cửa sổ, cửa cuốn, ống, thang, terminal, cửa phát sáng, bục nổi 3 ô). Mặt đất dùng `tileset_2` (tối đặc, ruột) + `tileset_13` (phiến viền xanh lơ, mặt trên) qua Rule Tile `tile_undercity_ground` |
| `background/skyline-a.png`, `skyline-b.png` | 128 × 240 | Lớp xa nhất |
| `background/buildings-bg.png` | 144 × 124 | Lớp giữa |
| `background/near-buildings-bg.png` | 493 × 209 | Lớp gần |
| `props/` tĩnh | — | antenna, banner-arrow, banner-floor, banner-open, banner-small, banners, control-box-1/2/3, hotel-sign |
| `props/` động | — | banner-big (4), banner-coke (3), banner-neon (4), banner-scroll (4), banner-side (4), banner-sushi (3), monitorface (4). Từ 2.17, mỗi banner là một prefab `NeonSign_Big / Coke / Kanji / Scroll / Side / Sushi` (monitorface dùng cho terminal) |

Nền parallax Khu 1 (prefab `Background_Undercity`, Mesh Type của 3 ảnh = Full Rect để dùng Draw Mode Tiled):

| Lớp | Ảnh | Follow | Màu |
|---|---|---|---|
| `BG_Far` | `skyline-a` | 0.9 | `FFFFFF` |
| `BG_Mid` | `buildings-bg` | 0.7 | `9696B9` |
| `BG_Near` | `near-buildings-bg` | 0.45 | `696987` (làm tối để mặt đất nổi rõ) |

### Nhân vật chính — Wren (`SPRITES/player/`)
Mỗi frame là một file riêng, kích thước **71 × 67**.

| Animation | Số frame | Dùng cho |
|---|---|---|
| idle | 4 | Idle |
| run | 8 | Run |
| walk | 16 | Dự phòng (đi chậm, cutscene kết) |
| jump | 4 | Jump; frame cuối dùng cho Fall |
| back-jump | 7 | Dự phòng |
| climb | 6 | Dự phòng |
| crouch | 1 | Dự phòng |
| hurt | 1 | Khoảnh khắc chết, trước khi dissolve |

Không có animation chết, tương tác, tiếp đất → xử lý bằng shader và code (mục 5).

Đã dựng (task 2.1, `Art/Animations/Wren/`, controller `ac_Wren` dùng chung cho Wren và echo):

| Clip | Frame | Samples | Loop |
|---|---|---|---|
| `anim_Wren_Idle` | idle-1 … 4 | 8 | Có |
| `anim_Wren_Run` | run-1 … 8 | 12 | Có |
| `anim_Wren_Jump` | jump-1 … 3 | 12 | Không |
| `anim_Wren_Fall` | jump-4 | — | Không |
| `anim_Wren_Hurt` | hurt | — | Không |

Thân Wren cao khoảng 46–51 px (≈3 ô), nên collider là 0.75 × 2.875 ô.

**Bảng màu gốc của Wren** (13 màu, đo ở 17 khung đang dùng; dùng cho bộ màu 4.4c): áo `ffd800` / bóng áo `ec7809`; tóc sáng `c51aea` / tóc `93278f`; `442b61` (quần, tất, bóng tóc); viền giày `a096d1`; mắt kính `ff2245`. Giữ nguyên: da `ffb164` / `b15c51`, viền `050912`, trắng `fcfcfc`, kính `323751` / `81709a`.

**Bộ màu** ✅ (4.4c, `Art/Sprites/Wardrobe/<Bộ>/`, 17 ảnh mỗi bộ, clip + `aoc_Wren_<Bộ>` ở `Art/Animations/Wardrobe/<Bộ>/`): tự tô từ khung WC (CC0) bằng menu EchoGame → Wardrobe → Build Colour Sets, đổi đúng 7 màu trên, import giống hệt khung gốc. Thứ tự màu mới (áo, bóng áo, tóc sáng, tóc, quần/tất, viền giày, mắt kính):

| Bộ | Giá | Màu mới |
|---|---|---|
| COURIER | 0 | bộ gốc (không tạo ảnh) |
| EMBER | 3 | `e8423c` `a3202f` `4a4660` `2b2b3a` `1e1b2a` `ffb000` `ffd800` |
| MINT | 4 | `5fe0b0` `2e9c7c` `ff8ec4` `c84a8a` `2c3e50` `e8eef6` `ff2245` |
| NEON | 4 | `ff4fa3` `c21f74` `5ff4ff` `1fa3c2` `2b2150` `ffe14f` `5ff4ff` |
| SKY | 5 | `58a8ff` `2f5fc2` `ffc04a` `d9701e` `1f2d4a` `fcfcfc` `ff2245` |
| MOSS | 6 | `9cc94a` `5a8226` `b8743f` `7a4526` `3a2e24` `e0d090` `ffd800` |
| SHADOW | 10 | `4c5274` `2f3350` `e8eef6` `a8b0c8` `15151f` `78dcff` `78dcff` |

**Phụ kiện** ✅ (4.4d, `Art/Sprites/Wardrobe/Accessories/spr_acc_<tên>.png`, tự vẽ bằng script `task-4.4d/tools/make_png.py` từ `items.py`, của dự án): pivot Bottom Left, 16 PPU, Point, không nén. Vẽ theo không gian đầu Wren; một sprite cho cả 17 khung.

| Món | Nhóm | Giá | Cỡ (px) | Màu chính |
|---|---|---|---|---|
| BEANIE | HEAD | 2 | 11 × 6 | `2ec4b6` |
| CAP | HEAD | 3 | 12 × 4 | `e8423c` |
| ANTENNA | HEAD | 3 | 4 × 6 | `ff2245` |
| HEADPHONES | HEAD | 4 | 9 × 8 | `78dcff` |
| HALO | HEAD | 5 | 7 × 3 | `ffe14f` |
| SCARF | NECK | 2 | 11 × 6 | `ff4fa3` |
| BANDANA | NECK | 3 | 8 × 5 | `58a8ff` |
| LED COLLAR | NECK | 4 | 7 × 2 | `5ff4ff` |

### Kẻ địch và hiệu ứng (`SPRITES/misc/`)
| Thư mục | Frame | Kích thước | Dùng cho |
|---|---|---|---|
| drone | 4 | 55 × 52 | Drone tuần tra (ra mắt 2-4). ✅ 3.2: chỉ dùng **drone-1** (nhìn trái, lật theo hướng bay) và cho hình nhấp nhô 2 px; 4 frame gốc là cảnh drone tự xoay, người làm thấy rối |
| turret | 6 | 25 × 23 | Tháp canh (ra mắt 2-2). ✅ 3.3: 6 frame là cái đầu quay một vòng (1 nhìn phải, 2–4 đang quay, 5 nhìn trái, 6 như 1 nhưng tắt mắt); chỉ dùng **turret-5**, lật khi bắn sang phải; chân ở hàng dưới cùng, nòng cách chân (−0.5, 1.25) ô |
| shot, shot-hit | 3 + 3 | 15 × 11 | Đạn tháp canh. ✅ 3.3: `TurretShot`, Unlit, 12 hình/s, vệt `shot` nhìn sang **phải**. `shot-hit` dùng từ 3.2 cho đạn trúng tường / nhân vật |
| enemy-explosion | 6 | 55 × 52 | Kẻ địch bị phá. ✅ 3.2: drone nổ (con `Explosion`, Unlit, 14 hình/s). 3.3b: bản nửa cỡ 28 × 26 `Art/Sprites/Enemies/spr_bomb_blast_1..6` cho bom Patrol Cruiser nổ (16 hình/s) |

### Phương tiện (`SPRITES/vehicles/`)
- `v-red` (96 × 61), `v-truck` (257 × 104), `v-yellow` (93 × 60): xe bay chạy ngang phía sau màn, chỉ trang trí (✅ task 2.17, `AmbientTraffic_Undercity`; xe tải tỉ lệ 0.5 vì rất dài). Một ảnh tĩnh, mặt xe quay sang **trái**; bay sang phải thì lật.
- `v-police` (163 × 60): kẻ địch **Patrol Cruiser** (bay theo làn, thả bom theo nhịp; ra mắt 3-3), cũng có thể bay ở nền như xe khác. ✅ 3.3b: bản gốc rộng ~10 ô, người làm thấy quá to, nên vẽ lại **nửa cỡ** `Art/Sprites/Enemies/spr_cruiser` (82 × 30, gộp 2 × 2 pixel giữ màu gốc, chữ POLICE thay bằng một đường viền); mũi xe quay trái, lật khi bay phải; đèn còi ở (0.9375, 0.875) ô từ tâm.

Sprite chó robot, cua máy đỏ, robot bay trắng thấy trong video demo của Ansimuz **không có** trong hai bộ đang dùng. Muốn dùng thì mua gói đầy đủ, kiểm tra giấy phép rồi ghi vào mục 8.

### Nhạc
Bộ này **không có nhạc**.

## 3. Warped City 2 — `ThirdParty/WarpedCity2/`

### Môi trường (`Environmet/` — tên gốc của tác giả, giữ nguyên)
| File | Kích thước | Ghi chú |
|---|---|---|
| `tileset.png` | 720 × 128 | 45 × 8 ô 16×16; cắt Multiple, Grid 16×16 (chỉ số ô = hàng × 45 + cột; tên sprite `tileset_N` đánh số liên tiếp, **không** trùng chỉ số ô). **Không có đất có viền.** Phiến mái 3 hàng: mặt mái 45–48, mặt tiền 90–93 (92 lỗ thông gió, 93 cửa), giàn thép 135–138 (đáy ~7 px trong suốt); đá 249 / 250 / 294 / 295; cột thép x 32–47. Đất Khu 2 dùng sprite tự cắt (mục 4) |
| `background/back.png` | 96 × 160 | Lớp xa: thành phố đỏ. `BG_Far` của `Background_Skyline` |
| `background/middle.png` | 144 × 160 | Lớp giữa: tháp tím. `BG_Mid` (tô `EBE1F0`) |
| `background/front.png` | 272 × 160 | Ba tòa gạch đỏ. **Không dùng làm nền** (3.4): tòa giữa thành đất `=`, hai tòa tròn hai bên thành tháp `O` / `U` |
| `props/trafic-light.png` | 48 × 208 | Tĩnh, chỉ có một bảng đèn đỏ. Cột cao 13 ô (hơn cả màn) nên 2.17 dùng bản cắt ngắn tự làm `spr_traffic_light` (xem mục 4) |
| `props/` động | — | banner-a … banner-e (mỗi cái 4 frame), lights (4). Từ 2.17: banner-a = `NeonSign_Screen`, b = `Life`, c = `Box`, d = `Bars`, e = `Mini`; lights chưa dùng |

### Kẻ địch (`Sprites/`)
| Thư mục | Frame | Dùng cho |
|---|---|---|
| cop/idle, cop/run | 3 + 10 | Cop tuần tra (ra mắt 2-5). ✅ 3.2: 61 × 64, nhìn trái, chân ở hàng dưới cùng. idle 1–2 = đứng (nhìn thẳng), **idle 3 = giơ súng** (ngắm, nghỉ giữa hai phát), run 1–10 = đi; nòng súng cách chân (−1, 2.125) ô |
| egg turret/Idle, Shoot | 2 + 4 | Egg turret (ra mắt 3-2). ✅ 3.3: 44 × 62, nhìn trái, chân ở hàng dưới cùng. Idle 1–2 = vỏ đóng (3 hình/s); Shoot 1–4 = vỏ mở ra, chạy một lần (10 hình/s) rồi giữ Shoot 4 khi ngắm và bắn; lỗ nòng cách chân (−0.6875, 1.8125) ô |
| enemy-shoot | 3 | Đạn cop và egg turret (12 × 12, chấm xanh tròn). ✅ 3.2: `EnemyBullet`, Unlit, 12 hình/s; 3.3: egg turret dùng lại vì viên tròn bay chéo không cần xoay |

Nhân vật chính riêng của bộ này **không dùng** (game chỉ có Wren).

### Hiệu ứng (`Fx/Explosion/`)
9 frame — có thể dùng khi echo tan biến hoặc khi kẻ địch bị phá.

### Nhạc (`Music/`, chỉ giữ bản .ogg)
| File | Dùng cho (đề xuất) |
|---|---|
| `cyberpunk city 2.ogg` | Khu 1 |
| `cyber city 2-b.ogg` | Khu 2 (✅ 3.10, cue `Cue_Music_Skyline`) |

## 4. Thành phần giải đố

| Thành phần | Nguồn | Trạng thái |
|---|---|---|
| Bệ áp lực | `Art/Sprites/Puzzle/spr_plate` (16 × 4) tự vẽ (2.16) | ✅ |
| Cửa | `spr_door` (16 × 16, 9-slice viền 4 px, Tiled theo chiều cao cửa) tự vẽ (2.16) | ✅ |
| Cần gạt | `spr_lever_base` (12 × 4) + `spr_lever_stick` (2 × 12) tự vẽ (2.16) | ✅ |
| Nút hẹn giờ | `spr_button` (16 × 4) tự vẽ (2.16), đổi màu khi đếm giờ bằng code | ✅ |
| Nền di động | `Art/Sprites/Puzzle/spr_moving_platform` (16 × 8, tấm thép có vạch đèn cyan, 9-slice 3 px hai đầu, Tiled theo scale) tự vẽ (3.1) | ✅ |
| Rào laser | `spr_laser_housing_v` / `_h` (đầu phát, 16 × 16, 9-slice 4 px) + `spr_laser_beam_v` / `_h` (tia đỏ 4 px, lõi hồng trắng, vật liệu Unlit) tự vẽ (3.1) + Light 2D đỏ (bản sao `NeonLight`) | ✅ |
| Cổng thoát | `spr_exit` tự vẽ: 16 × 32 ở 2.16, vẽ lại **28 × 56** (1.75 × 3.5 ô, cao hơn Wren 46 px) ở 4.1c: khung tối, nắp có đèn nhỏ, vòm bo góc, lõi xanh phát sáng (frame mở hẳn); 4 frame cửa cuốn kéo lên `spr_exit_closed`, `spr_exit_open_1..3` (cùng cỡ, tự vẽ ở 4.1c), xếp trong `ExitGateStyle_Vesper`; chữ E dùng lại hình `Prompt` của Terminal; + `Gate Light` (45 % khi đóng) | ✅ |
| Terminal ARC | `control-box-1` (thân) + `monitorface` (4 frame, màn hình nổi phía trên, vật liệu Unlit; cũng là chân dung ARC trong hộp thoại). Phím E `Art/Sprites/Narrative/spr_prompt_e` (9 × 10) tự vẽ | ✅ |
| Memory Fragment | `Art/Sprites/Narrative/spr_fragment_0…3` (tinh thể tím 16 × 16, frame 1–3 có vệt sáng chạy chéo) + `spr_fragment_spark` (2 × 2 trắng, hạt) + Light 2D + Particle System, tự vẽ bằng script (task 2.12), CC0 của dự án | ✅ |
| Gai | `spr_spike` (16 × 8) tự vẽ (2.16); tileset không có gai | ✅ |
| Mặt đất Khu 1 | `Art/Sprites/Environment/spr_ground_top` (viền xanh lơ `6FE6FF` / `2F9CC0`) + `spr_ground_body` (gạch `1C1B36`), dùng trong Rule Tile `tile_undercity_ground` (2.16, thay `tileset_13` / `tileset_2` vì lẫn với nền) | ✅ |
| Mặt đất Khu 2 | `Art/Sprites/Environment/spr_skyline_ground` (mái tím, cắt nửa ô từ phiến mái + giàn + đá WC2) và `spr_skyline_tower` (mái gạch đỏ, cắt từ tòa giữa `front.png`), mỗi sheet 256 × 192 = 192 sprite cho `LayeredGroundTile` (3.4) | ✅ |
| Trang trí Khu 2 | `Art/Sprites/Environment/spr_skyline_decor`: 11 mảnh cột thép (đầu / thân / chân) và giàn chéo, cắt từ tileset WC2 và làm sạch cho nối được (3.4) | ✅ |
| Tháp tròn Khu 2 | `Art/Sprites/Environment/spr_skyline_landmark`: hai tòa tròn của `front.png` giữ nguyên hình, mỗi tháp = mái + một đoạn thân lặp (trụ: 14 px × 2, mái vòm: 18 px), rộng 80 px (4 ô + nửa ô mỗi bên) (3.4) | ✅ |
| Nền trơn | `Art/Sprites/Environment/spr_bg_fill` (16 × 16 trắng, Full Rect): mảng trời / mảng nối dài của `Background_Skyline` (3.4) | ✅ |
| Đèn giao thông | `Art/Sprites/Environment/spr_traffic_light` (48 × 64, cắt 64 px trên cùng của `trafic-light.png` WC2, gốc ở chân cột) + `spr_traffic_panel` (bảng đèn đỏ đổi thành trắng giữ độ sáng, tô xanh / vàng / đỏ bằng code) (2.17) | ✅ |

| Đoạn kết 3-F | `Art/Sprites/Narrative/`: `spr_iris_idle_1..4` (Iris = Wren idle tô lại: áo khoác trắng, tóc bạch kim, pivot tuỳ chỉnh 0.5211, 0 cho khớp chân), `spr_core_on` / `spr_core_off` (lõi Chronos 32 × 80, ống kính cyan / tối, gốc giữa chân), `spr_letter` (8 × 6), `spr_dawn_sun` (64 × 64, đĩa vàng cam có quầng) — tự làm bằng script (task 3.8), dựa trên WC CC0 | ✅ |

Khi tự vẽ: lấy màu bằng eyedropper từ sprite gốc để giữ cùng bảng màu. Công cụ: Aseprite hoặc LibreSprite.

## 5. Hiệu ứng tự làm

| Hiệu ứng | Cách làm |
|---|---|
| Echo | ✅ `sg_EchoGlitch` + `mat_EchoGlitch` (task 2.4): tint xanh lơ, alpha 0.6, viền sáng, sọc nhiễu + giật ngang |
| Chết / tan biến | Echo: ✅ dissolve theo pixel trong `sg_EchoGlitch` (không cần noise texture). Wren: frame `hurt` (chưa dissolve) |
| Tương tác | Idle + tia sáng / particle nhỏ |
| Tiếp đất | ✅ (4.1) `CharacterSquash` co giãn con `Visual`; bụi là Particle System `Dust` trên Wren / Echo (người làm tự dựng): hạt `spr_fragment_spark` (Texture Sheet Animation, Sprites), material `mat_Dust` (Sprite-Unlit-Default, không bị đèn 2D làm tối), World space, Edge + Velocity X ±2.5 + Drag; bụi tiếng vọng xanh lơ `78DCFF` |
| Hết lượt (tua lại) | ✅ (4.1) `sg_RunRewind` Fullscreen Shader Graph (người làm tự dựng): dải ngang lệch theo pixel, sọc quét, ánh xanh lơ; cùng lúc với `vol_RunEnd` |
| Ánh sáng | ✅ URP 2D Light (task 2.5): Global Light ×2, Spot Light 2D cho Wren / echo / cổng / neon (prefab `NeonLight`); Freeform để sau cho laser. 2.17: mỗi biển neon và đèn giao thông có đèn `Glow` (copy `NeonLight`) bật / tắt theo nhấp nháy hoặc pha đèn |
| Hậu kỳ | ✅ Volume: Bloom + Vignette (`vol_Undercity`, Khu 1–2), Bloom + Color Adjustments + Split Toning + Vignette (`vol_Tower`, Khu 3, task 3.6), Chromatic Aberration khi hết lượt (`vol_RunEnd`), bình minh ấm `vol_Dawn` (đoạn kết 3-F, weight 0 → 1, task 3.8) |
| Chuyển cảnh | Fullscreen shader hoặc UI fade |

## 6. Âm thanh

| Loại | Nguồn | Trạng thái |
|---|---|---|
| Nhạc Khu 1 | `cyberpunk city 2.ogg` (WC2) | ✅ |
| Nhạc Khu 2 | `cyber city 2-b.ogg` (WC2, CC0); cue `Cue_Music_Skyline` 0.357, màn 2-1 … 2-7 (3.10) | ✅ |
| Nhạc Khu 3 | `Audio/Music/mus_tower_lost_and_faltering.mp3` = "Lost and Faltering" của Eric Matyas (CC-BY); cue `Cue_Music_Tower` 0.357, màn 3-1 … 3-7 và 3-F (3.10) | ✅ |
| Nhạc menu | `Audio/Music/mus_menu_observation.ogg` = "Observation" trong Ambient Synths của Robot Meadows; cue `Cue_Music_Menu` 0.357, gán ở `MainMenuPresenter` (3.10) | ✅ |
| Nhạc kết | **Từ 3.10:** `Audio/Music/mus_ending_reunion.ogg` = "Reunion" trong Ambient Synths của Robot Meadows (cue `Cue_Music_Ending` 0.4, bắt đầu lúc bình minh, chạy qua THE END). Bản cũ vẫn giữ trong project làm dự phòng: `Audio/Music/mus_ending_01.wav` (53 s, lặp; hộp nhạc + pad + bass, 72 bpm, C – G/B – Am – F; cue `Cue_Music_Ending` 0.4), tự tổng hợp (task 3.8, `synth_ending.py` ở thư mục task-3.8), CC0 của dự án. Bắt đầu lúc bình minh, chạy qua màn THE END. | ✅ |
| Nhạc phân lớp theo số tiếng vọng | Không có stem trong các bản nhạc trên, nên dùng hiệu ứng Lowpass Simple + Echo trên nhóm `Music` của `mx_Main`, cấu hình ở `Data/Settings/MusicLayers` (4.2); không thêm file | ✅ |
| SFX đoạn kết (`sfx_core_off_01` lõi tắt: tiếng ù trầm dần + lách tách 2.2 s, `sfx_clock_chime_01` hai tiếng chuông quãng năm 3 s, `sfx_dawn_swell_01` hợp âm trưởng mở dần 6 s; cue `Cue_CoreOff`, `Cue_ClockChime`, `Cue_DawnSwell`) | Tự tổng hợp (task 3.8, `synth_ending.py`), CC0 của dự án | ✅ |
| Giọng Iris | `Cue_VoiceIris` = `sfx_voice_blip_01`, cao độ 0.6 (3.8) | ✅ |
| SFX nhân vật, giải đố, cấp màn (18 file `Audio/SFX/sfx_*`) | Tự tổng hợp bằng script (kiểu jsfxr), CC0 của dự án; script `synth_sfx.py` lưu ở thư mục task-2.9 | ✅ |
| SFX hội thoại (`sfx_dialogue_open_01`, `sfx_voice_blip_01`; cue `Cue_DialogueOpen`, `Cue_VoiceArc`, `Cue_VoiceWren` = cùng blip, cao độ 0.72) | Tự tổng hợp (task 2.11), CC0 của dự án | ✅ |
| SFX Memory Fragment, nhật ký (`sfx_fragment_collect_01` chuông 4 nốt, `sfx_journal_page_01` tiếng lật trang; cue `Cue_FragmentCollect`, `Cue_JournalOpen`, `Cue_JournalClose` = cùng file cao độ 0.85, `Cue_JournalSelect` = `sfx_voice_blip_01` cao độ 1.5) | Tự tổng hợp (task 2.12), CC0 của dự án | ✅ |
| SFX UI menu (`sfx_ui_move_01` tick 1320 Hz, `sfx_ui_confirm_01` 2 nốt lên, `sfx_ui_back_01` 2 nốt xuống, `sfx_ui_locked_01` tiếng ù trầm; cue `Cue_UiMove`, `Cue_UiConfirm`, `Cue_UiBack`, `Cue_UiLocked`) | Tự tổng hợp (task 2.13, script `synth_ui.py` lưu ở thư mục task-2.13), CC0 của dự án | ✅ |
| SFX kẻ địch (`sfx_enemy_alert_01` 2 tiếng bíp lên, `sfx_enemy_shoot_01` tiếng laser ngắn, `sfx_enemy_explode_01` tiếng nổ; cue `Cue_EnemyAlert`, `Cue_EnemyShoot`, `Cue_EnemyExplode`) | Tự tổng hợp (task 3.2, script `synth_enemy.py` lưu ở thư mục task-3.2), CC0 của dự án | ✅ |
| SFX tháp canh (`sfx_turret_charge_01` tiếng ù tăng dần 0.36 s, `sfx_turret_shoot_01` tiếng bắn trầm; cue `Cue_TurretCharge`, `Cue_TurretShoot`) | Tự tổng hợp (task 3.3, script `synth_turret.py` lưu ở thư mục task-3.3), CC0 của dự án | ✅ |
| Sprite vật giải đố (`Art/Sprites/Puzzle/spr_*`), mặt đất Khu 1 (`Art/Sprites/Environment/spr_ground_*`) và đèn giao thông (`spr_traffic_*`, cắt từ WC2 CC0 ở 2.17), đất / trang trí / tháp Khu 2 (`spr_skyline_*`, cắt từ WC2 CC0 ở 3.4) | Tự vẽ bằng script (task 2.16), CC0 của dự án | ✅ |
| Sprite kẻ địch tự làm (`Art/Sprites/Enemies`): `spr_cruiser` (vẽ lại từ `v-police`), `spr_cruiser_bomb_1..2` (bom 12 × 16 px, bảng màu tím của xe, dải đèn đỏ nhấp nháy 6 hình/s), `spr_bomb_blast_1..6` (thu nhỏ từ `enemy-explosion`) | Tự làm bằng script (task 3.3b), dựa trên WC CC0 | ✅ |
| SFX sao (`sfx_star_get_01..03` tiếng "ting" chuông Mi6 / Son#6 / Si6 có tiếng trầm 150 Hz bên dưới, 1.2–1.6 s; `sfx_star_lost_01` 2 nốt đi xuống 0.45 s; cue `Cue_StarGet1..3`, `Cue_StarLost`, kênh UI) | Tự tổng hợp (task 4.4b, script `synth_stars.py` ở thư mục task-4.4b), CC0 của dự án | ✅ |
| Sprite sao `Art/Sprites/UI/spr_ui_star` (7 × 7, trắng, tô màu bằng code: sáng `FFD65C`, tối `343A5C`) | Tự vẽ (task 4.4b), CC0 của dự án | ✅ |
| Icon game `Art/Sprites/UI/tex_app_icon` (256 × 256, vẽ ở 128 × 128 rồi phóng ×2): bầu trời `skyline-b` của Warped City, Wren chạy (`run-5`, ×2, viền trắng) với 2 tiếng vọng xanh lơ có sọc quét (`run-1`, `run-3`), đồng hồ neon chỉ 19:48, khung bo góc `78DCFF` | Ghép bằng script (task 5.1, `/mnt/project-files/task-5.1/tools/gen.py` + `v2.py`, ngoài repo) từ asset CC0 có sẵn | ✅ |
| SFX echo | Dùng lại SFX nhân vật, qua nhóm `Echo` của mixer (lọc + vang) | ✅ |
| Âm thanh môi trường | Freesound / Pixabay | ❌ |

Khi thêm nhạc từ nguồn khác: kiểm tra license từng bài và ghi vào mục 8.

Nhạc lấy từ nguồn ngoài (3.10) được **đổi tên theo quy ước `mus_*`** và đặt ở `Audio/Music/` thay vì `ThirdParty/` (ngoại lệ của quy tắc đầu file), vì mỗi bản chỉ là một file lẻ, không phải cả bộ; tên gốc và tác giả ghi ở bảng trên. Mọi file nhạc: Load Type = Streaming, Vorbis, không Preload, 2D.

## 7. Font

Game dùng tiếng Anh: chỉ cần font pixel hỗ trợ Latin cơ bản. Tạo TextMeshPro Font Asset với Atlas Render Mode = Raster.

| Mục đích | Font | License | Trạng thái |
|---|---|---|---|
| Tiêu đề, HUD | Silkscreen (Jason Kottke, Google Fonts) — `Fonts/Silkscreen`, Font Asset `fnt_Silkscreen`: Sampling 8, Padding 2, 256 × 256, ASCII, RASTER_HINTED. Chỉ có chữ in hoa; lưới 8 px nên dùng cỡ 8 hoặc 16 | SIL Open Font License 1.1 (kèm `OFL.txt`; dùng thương mại được, không bán riêng font) | ✅ |
| Nội dung, hội thoại | Tiny5 (Gissio, Google Fonts) — `Fonts/Tiny5`, Font Asset `fnt_Tiny5`: Sampling 8, Padding 2, 256 × 256, Unicode Range `20-7E,2014,2026,2018,2019,201C,201D,25BC` (ASCII + — … ‘ ’ “ ” ▼), RASTER_HINTED. Có chữ thường; chữ hoa cao 5 px như Silkscreen; dòng 9 px | SIL Open Font License 1.1 (kèm `OFL.txt`) | ✅ |

## 8. Credits

Nội dung màn `CREDITS` trong game (task 4.4) nằm ở asset `Data/UI/Credits` (`CreditsSO`, mỗi mục một tiêu đề + các dòng). Bảng dưới là bản chép lại; khi đổi thì sửa **cả hai** và `ThirdParty/LICENSES.md` (quy tắc ở 04_Conventions). Chữ trong game chỉ dùng ASCII và `—` (font Tiny5), nên tên người làm viết không dấu.

```
ECHOES OF VESPER
A game by Hoang Khang

DESIGN, CODE AND LEVELS
Hoang Khang

ART
"Warped City" and "Warped City 2"
by Luis Zuno (ansimuz) — CC0
Extra sprites and effects made for this game

MUSIC
"Lost and Faltering" by Eric Matyas
www.soundimage.org — CC BY

"Observation" and "Reunion"
from "Ambient Synths" by Robot Meadows

Music from "Warped City 2"
by Luis Zuno (ansimuz) — CC0

SOUND EFFECTS
Made for this game

FONTS
"Silkscreen" by Jason Kottke
"Tiny5" by Gissio
SIL Open Font License 1.1

MADE WITH
Unity

Thank you for playing.
```

Bản đầy đủ có năm bản quyền của font (`Copyright 2001 The Silkscreen Project Authors`, `Copyright 2026 The Tiny5 Project Authors`) nằm trong `OFL.txt` cạnh mỗi font và `ThirdParty/LICENSES.md`. Robot Meadows không bắt buộc ghi credit nhưng vẫn ghi để cảm ơn; Eric Matyas (CC BY) **bắt buộc**.
