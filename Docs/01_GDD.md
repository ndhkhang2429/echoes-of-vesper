# 01 — Game Design Document: Echoes of Vesper

> Phiên bản: v0.3.13 — 25/11/2026 (task 4.4d: 8 phụ kiện HEAD / NECK). Trước đó v0.3.12 — 24/11/2026 (task 4.4c: token, màn WARDROBE, 7 bộ màu). Trước đó v0.3.11 — 23/11/2026 (task 4.4: màn Credits ở màn hình chính và sau đoạn kết). Trước đó v0.3.10 — 23/11/2026 (task 4.3: cài đặt Screen Shake, VSync). Trước đó v0.3.9 — 23/11/2026 (task 4.2: nhạc phân lớp theo số tiếng vọng). Trước đó v0.3.8 — 23/11/2026 (task 4.1c: cổng thoát cao hơn, bấm E để đi vào cổng). Trước đó v0.3.7 — 20/11/2026 (task 4.1b: cảnh quay xem trước màn). Trước đó v0.3.6 — 19/11/2026 (task 4.1: juice — co giãn, bụi, rung màn hình, hiệu ứng tua lại khi hết lượt). Trước đó v0.3.5 — 16/11/2026 (task 3.8: màn kết 3-F và đoạn kết; game chia chương, Chương 2 là mốc M6)
> Mục đánh dấu **[CẦN QUYẾT ĐỊNH]** sẽ được chốt sau khi có prototype.

---

## 1. Tổng quan

| Mục | Nội dung |
|---|---|
| Tên (tạm) | Echoes of Vesper |
| Ngôn ngữ trong game | Tiếng Anh (UI, thoại, tên nhân vật, tên màn) |
| Thể loại | 2D puzzle platformer, có cốt truyện |
| Góc nhìn | Side-view, pixel art 16x16 |
| Nền tảng | PC (Windows), bàn phím + tay cầm |
| Engine | Unity 6.3 LTS, URP 2D |
| Thời lượng | 2.5–3 giờ, 20 màn chính (chốt 14/11/2026: thêm 3-6, 3-7 khó trước màn kết; trước là 18, và 13–14 trước 31/10/2026) + khu thử thách khoảng 5 màn mở sau khi phá đảo |
| Người làm | 1 người (lập trình + thiết kế), asset có sẵn |

**Tagline:** *Every time you fall, you leave a version of yourself behind. You'll need all of them to reach the top.*

**Thuật ngữ:** trong tài liệu, "tiếng vọng" là cơ chế; trong game luôn gọi là **Echo**.

**Tóm tắt:** Wren, người đưa thư cuối cùng của một thành phố bị mắc kẹt trong vòng lặp thời gian, phải giao một lá thư đến đỉnh Chronos Tower. Mỗi lượt chơi của cô được ghi lại; khi lượt kết thúc, nó trở thành một "tiếng vọng" lặp lại chính xác những gì cô đã làm. Người chơi phối hợp nhiều tiếng vọng với chính mình để giải đố.

## 2. Trụ cột thiết kế

1. **Cơ chế chính là cốt truyện.** Tiếng vọng không chỉ là công cụ giải đố mà là sự thật của thế giới. Khoảnh khắc cao trào của câu chuyện cũng là màn chơi dùng cơ chế mạnh nhất.
2. **Giải đố bằng tư duy, không bằng phản xạ.** Thử thách nằm ở việc lên kế hoạch thứ tự hành động, không nằm ở thao tác nhảy chính xác từng pixel.
3. **Nhỏ nhưng chỉn chu.** Ít màn, mỗi màn có một ý tưởng rõ ràng; ánh sáng, âm thanh và hiệu ứng được đầu tư kỹ.

## 3. Core loop

```
Quan sát màn chơi (cảnh quay xem trước khi vào màn, 4.1b)
   → Chơi một lượt (lượt này đang được ghi lại)
   → Kết thúc lượt (chết hoặc chủ động bấm F)
   → Màn đặt lại, lượt cũ thành tiếng vọng phát lại song song
   → Chơi lượt mới, phối hợp với các tiếng vọng
   → Lặp lại cho đến khi Wren (không phải tiếng vọng) đứng trong cổng thoát và bấm E
```

## 4. Cơ chế tiếng vọng — luật chính xác

### 4.1 Lượt (run)
- Một lượt bắt đầu khi màn được đặt lại và Wren đứng ở điểm xuất phát.
- Mọi hành động của người chơi trong lượt được ghi lại theo tick vật lý (FixedUpdate).
- Lượt kết thúc khi: (a) Wren chết, (b) người chơi bấm **F**, hoặc (c) hết thời gian lượt tối đa (`LevelData.maxRunDuration`, mặc định 60 giây).

### 4.2 Khi lượt kết thúc
- Lượt vừa xong được chuyển thành một tiếng vọng mới.
- Toàn bộ màn đặt lại trạng thái ban đầu: cửa, nút, cần gạt, nền di động, kẻ địch.
- Wren quay về điểm xuất phát. **Tất cả** tiếng vọng bắt đầu phát lại từ đầu, cùng lúc với lượt mới.

### 4.3 Giới hạn số tiếng vọng
- Mỗi màn có `LevelData.maxEchoes` (0–4). 0 chỉ dùng cho màn hướng dẫn 1-1 (Echo Recorder chưa được giới thiệu): F không có tác dụng, lượt không bao giờ hết giờ, chết thì chơi lại mà không tạo tiếng vọng, HUD không hiện ô tiếng vọng và thanh thời gian.
- Khi đã đủ số lượng, tiếng vọng mới sẽ thay thế tiếng vọng **cũ nhất** (FIFO), kèm hiệu ứng tan biến.
- Bấm **Q** để xoá tiếng vọng gần nhất; lượt đang chơi bị bỏ (không thành tiếng vọng) và một lượt mới bắt đầu ngay. Khi chưa có tiếng vọng thì Q không làm gì.
- Bấm **R** để xoá tất cả và chơi lại màn từ đầu (lượt hiện tại cũng bị bỏ, đếm lại từ lượt 1).
- Q và R dùng được cả lúc Wren đang chết; khi đó lượt chết không tạo tiếng vọng.

### 4.4 Phát lại
- Tiếng vọng lặp lại chính xác chuỗi input đã ghi, bao gồm cả thao tác tương tác (E).
- Khi hết input, tiếng vọng **đứng yên tại vị trí cuối** và vẫn tồn tại đến hết lượt: vẫn đè nút, vẫn làm bệ đứng.
- Nếu môi trường thay đổi khiến đường đi bị chặn, tiếng vọng vẫn tiếp tục thực hiện input cũ và có thể đi lệch. Đây là một phần của giải đố, người chơi phải tính đến.

### 4.5 Tương tác vật lý
- Tiếng vọng kích hoạt bệ áp lực, nút, cần gạt giống như Wren.
- Tiếng vọng **rắn từ phía trên** (chốt ở task 1.13): Wren đứng được lên đầu tiếng vọng và được chở theo khi nó di chuyển, nhưng đi xuyên qua nó từ hai bên và từ dưới lên. Wren không đẩy được tiếng vọng, nên đứng lên đầu không làm nó lệch đường.
- Đầu tiếng vọng chỉ rắn khi tiếng vọng **đang đứng trên mặt đất** (chốt 06/11/2026 sau chơi thử 2.16). Khi nó nhảy hoặc rơi, Wren và tiếng vọng khác rơi xuyên qua. Nhờ vậy không thể nhảy tiếp từ đầu một tiếng vọng đang nhảy để lên cao gấp đôi (cách lách 1-4 bằng 1 tiếng vọng).
- Chồng tiếng vọng (một tiếng vọng đứng trên đầu tiếng vọng cũ hơn, Wren leo lên cả hai) được dạy ở màn 1-4.
- Tiếng vọng chỉ đứng được lên đầu tiếng vọng **cũ hơn** nó (những tiếng vọng đã có khi Wren chơi lượt đó), nên luôn lặp lại đúng việc Wren đã làm, kể cả khi Wren từng đứng lên tiếng vọng khác.
- Các tiếng vọng không va chạm với nhau, để giảm rủi ro lệch đồng bộ.
- Tiếng vọng chạm nguy hiểm (laser, gai, kẻ địch) sẽ tan biến trong lượt hiện tại và xuất hiện lại ở lượt sau.
- Kẻ địch nhắm vào mục tiêu gần nhất, dù là Wren hay tiếng vọng, nên tiếng vọng có thể làm mồi nhử.

### 4.6 Hoàn thành màn
- **Từ 4.1c:** cổng thoát tự mở (cửa cuốn kéo lên, đèn sáng dần) khi Wren lại gần khoảng 2.5 ô, đóng lại khi cô đi xa; không mở cho tiếng vọng. Wren đứng trong cổng thì hiện chữ **E**; bấm E thì hoàn thành màn. Chỉ Wren bấm mới tính; tiếng vọng lặp lại E ở cổng không có tác dụng. (Trước 4.1c: chạm cổng là xong.)
- Lượt hoàn thành kết thúc ngay ở tick bấm E và không thành tiếng vọng. Sau đó Wren tự đi vào giữa cổng, mờ dần vào trong, cửa đóng lại; các tiếng vọng vẫn tiếp tục phát lại phía sau.
- Khoảng 1 giây sau khi bấm E (tiếng vọng vẫn chạy), hiện đoạn thoại cuối màn nếu màn có, rồi tới màn hình kết quả: số tiếng vọng đã dùng so với "par" (số tối thiểu do người thiết kế đặt). Từ lúc bấm E ở cổng, các phím gameplay (R, Esc, J...) không còn tác dụng; chơi lại bằng nút Replay (Wren hiện lại ở chỗ xuất phát, cửa đóng).
- **Màn kết (3-F, task 3.8):** màn đánh dấu *Is Finale* không có màn hình kết quả. Bấm E ở cổng phòng lõi thì phát **đoạn kết** (cửa mở nhưng Wren ở lại bên ngoài, không đi vào) dựng bằng chính cảnh trong màn (không phải video): camera vào phòng lõi, gặp Iris, trao thư, Iris đọc, lõi tắt, đồng hồ 19:47 → 19:48, camera lên trời xem bình minh (màu ấm đầu tiên của Khu 3), thoại cuối, Wren và mọi tiếng vọng mờ dần, màn hình tối với dòng terminal `ARC: Post Office 9 — Delivered.` rồi `THE END`; bấm E về menu chính. Thoại bấm E như thường; cả đoạn khoảng 1,5–2 phút. Màn vẫn được lưu là đã qua (kỷ lục tiếng vọng như màn thường).

## 5. Điều khiển

| Hành động | Bàn phím | Tay cầm |
|---|---|---|
| Di chuyển | A / D hoặc ← / → | Cần trái |
| Nhảy (giữ để nhảy cao hơn) | Space | Nút South (A) |
| Tương tác (terminal, cần gạt, cổng thoát) | E | Nút West (X) |
| Đọc tiếp hội thoại (hiện hết dòng / sang dòng sau) | E, Space hoặc Enter | Nút South (A) hoặc West (X) |
| Kết thúc lượt → tạo tiếng vọng | F | Nút North (Y) |
| Xoá tiếng vọng gần nhất | Q | LB |
| Chơi lại màn (xoá hết) | R | Select / Back |
| Tạm dừng (mở menu tạm dừng) | Esc | Start |
| Mở nhật ký (Memory Fragments) | J hoặc Tab | RB |
| Trong nhật ký: chọn trang / đóng | W / S hoặc ↑ / ↓; J, Tab hoặc Esc | D-pad lên / xuống; B hoặc RB |
| Trong menu: chọn / xác nhận / quay lại | W / S hoặc ↑ / ↓ (chuột rê); Enter, Space hoặc click; Esc hoặc Backspace | D-pad / cần trái; South (A); East (B) hoặc Start |
| Trong menu cài đặt: chỉnh thanh âm lượng | A / D hoặc ← / → (hoặc kéo chuột) | D-pad trái / phải |

Di chuyển là kỹ thuật số: cần analog được làm tròn về trái / đứng yên / phải, giống bàn phím.

Cảm giác điều khiển: có coyote time và jump buffer (thông số trong `PlayerMovementSO`).

## 6. Thành phần giải đố

| Thành phần | Hành vi | Giới thiệu ở |
|---|---|---|
| Bệ áp lực | Kích hoạt khi có Wren hoặc tiếng vọng đứng trên | Khu 1 |
| Cửa | Mở khi nhận tín hiệu, đóng khi mất tín hiệu | Khu 1 |
| Cần gạt | Bật/tắt khi Wren hoặc tiếng vọng bấm E trong vùng của nó (mỗi lần E chỉ dùng vật gần nhất) | Khu 1 |
| Nút hẹn giờ | Bật đúng N giây kể từ lúc được chạm (chạm thêm không cộng giờ); hết giờ thì tắt, phải rời ra rồi chạm lại mới bật lại | Khu 1 |
| Nền di động | Chạy giữa các điểm dừng khi nhận tín hiệu, chở Wren và tiếng vọng đứng trên. Hai kiểu: **chạy vòng** (có tín hiệu thì đi qua lại, dừng chốc lát ở mỗi điểm; mất tín hiệu thì đứng yên tại chỗ) và **đi tới cuối** (có tín hiệu thì đi tới điểm cuối; mất tín hiệu thì quay về điểm đầu). Có thể chạy luôn không cần tín hiệu. Đầu mỗi lượt về điểm đầu | Khu 2 |
| Rào laser | Đang bật thì giết Wren khi chạm (tiếng vọng tan biến); tắt khi nhận tín hiệu. Có thể đảo: nhận tín hiệu thì bật (bẫy). Dọc hoặc ngang, cao từ 4 ô trở lên để không nhảy qua được | Khu 2 |
| Cổng thoát | Mở khi Wren lại gần; Wren đứng trong cổng bấm E thì đi vào và hoàn thành màn (4.1c). Tiếng vọng không mở được, bấm E cũng không có tác dụng. Hình cổng theo từng thế giới (`ExitGateStyleSO`: Chương 1 cửa cuốn, sau này có thể là cửa hang) | Khu 1 |
| Terminal ARC | Wren bấm E thì hiện đoạn hội thoại của ARC; cả màn tạm dừng khi đọc. Tiếng vọng lặp lại E ở terminal không có tác dụng | Khu 1 |
| Memory Fragment | Vật phẩm tuỳ chọn (mỗi màn một mảnh), Wren chạm vào thì nhặt một trang nhật ký của Dr. Iris Vale; tiếng vọng đi qua không nhặt. Nhặt rồi thì không hiện lại khi đặt lại lượt; lần sau vào màn hiện mờ, không nhặt lại | Khu 1 |

Một vật nhận tín hiệu có thể nghe nhiều nguồn với logic **AND / OR / TOGGLE**:
- **AND:** bật khi mọi nguồn cùng bật.
- **OR:** bật khi có ít nhất một nguồn bật.
- **TOGGLE:** đổi trạng thái mỗi lần một nguồn bật lên (rời bệ không đổi gì); đầu mỗi lượt luôn tắt.

## 7. Kẻ địch và nguy hiểm

Wren **không tấn công**, chỉ né, dụ hoặc lợi dụng. Kẻ địch thì **có tấn công** tuỳ loại (lao vào, bắn đạn), chạm vào hoặc trúng đạn là chết (Wren) hoặc tan biến (tiếng vọng). Quyết định 06/11/2026: chỉ giải đố thì nhàm, kẻ địch làm màn sống động hơn.

Để giữ trụ cột 2 (tư duy, không phản xạ) và để tiếng vọng không lệch:
- Mọi kẻ địch chạy theo **tick** như phần còn lại của màn, có nhịp cố định đọc được (bắn mỗi N giây, đi một đoạn rồi quay lại), và **đặt lại về trạng thái đầu** mỗi lượt.
- Kẻ địch nhắm vào **mục tiêu gần nhất**, dù là Wren hay tiếng vọng, nên tiếng vọng là mồi nhử (mục 4.5).
- Mỗi màn Khu 2–3 giới thiệu **tối đa một** thứ mới (kẻ địch hoặc cơ chế), để không màn nào lặp lại màn trước; màn cuối khu mới ghép lại. Phân bổ ở 06_Levels.

| Loại | Hành vi | Tấn công | Sprite |
|---|---|---|---|
| Tháp canh | Đứng yên, bắn một viên thẳng theo hướng mặt (trái hoặc phải) theo **nhịp cố định**, không cần thấy ai: mặc định 2 s một phát, mỗi tháp chỉnh được chu kỳ và thời điểm phát đầu để các tháp bắn so le. **Nháy đỏ và kêu ù 0.4 s** trước mỗi phát. Đạn trúng tiếng vọng thì mất, nên tiếng vọng đứng chắn đỡ được một phát cho Wren. Không chết | Chạm + đạn bay thẳng | `turret` (WC), đạn `shot` / `shot-hit` |
| Drone tuần tra | Bay lơ lửng theo đường định sẵn; thấy mục tiêu trong tầm 6 ô (không bị tường chắn) thì dừng, **nháy đỏ 0.5 s**, rồi lao thẳng tới chỗ mục tiêu đứng lúc đó. **Nổ khi chạm** Wren, tiếng vọng hoặc tường, nên tiếng vọng đi trước làm drone nổ và Wren đi qua an toàn. Trượt mà không đâm gì thì bay về tuyến | Lao vào | `drone` (WC), nổ `enemy-explosion` |
| Cop tuần tra | Đi qua lại trên mặt đất, dừng ở hai đầu; thấy mục tiêu cùng tầng phía trước (8 ô) hoặc sát sau lưng (1.5 ô) thì đứng lại, **giơ súng nháy đỏ 0.5 s**, bắn một viên, nghỉ 0.8 s rồi bắn tiếp nếu còn thấy. Viên đạn trúng tiếng vọng thì mất, nên tiếng vọng đứng trước che được Wren. Không chết | Chạm + đạn | `cop` (WC2), đạn `enemy-shoot`, trúng `shot-hit` |
| Egg turret | Đứng yên, nhìn mọi hướng trong 8 ô (tường chắn thì không thấy). Thấy mục tiêu gần nhất thì quay mặt về phía đó, **mở vỏ, nháy đỏ 0.6 s** và bám theo; hết lúc đó **khoá hướng** vào chỗ mục tiêu đang đứng rồi bắn **loạt 3 viên** theo đường thẳng ấy, nghỉ 1.2 s. Tiếng vọng đứng gần hơn kéo hướng ngắm khỏi Wren; một tiếng vọng chỉ chắn được một viên, các viên sau bay tiếp. Không chết | Chạm + đạn ngắm | `egg turret` (WC2), đạn `enemy-shoot` |
| Patrol Cruiser | Xe cảnh sát bay qua lại theo **một làn cố định** trên cao (mặc định 3 ô/s, dừng 0.5 s ở mỗi đầu rồi quay đầu); đường bay không phụ thuộc ai. Giữ **nhịp cố định** (mặc định 1 s, chỉnh từng xe); đến nhịp, **chỉ thả bom khi có Wren hoặc tiếng vọng ngay bên dưới** (lệch ≤ 1 ô, trong 12 ô, không bị tường chắn). **Nháy đỏ và kêu ù 0.4 s** trước nhịp, chỉ khi có người bên dưới. Bom rơi thẳng 8 ô/s, nổ khi chạm sàn; trúng tiếng vọng thì mất, nên tiếng vọng đứng cao hơn hứng bom cho Wren bên dưới. Đèn còi đỏ / xanh trên nóc. Không chết | Chạm + bom rơi | `v-police` (WC) vẽ lại nửa cỡ, bom tự vẽ, nổ `enemy-explosion` nửa cỡ |
| Gai / vực | Chết ngay khi chạm | — | Sprite tự vẽ / tileset |

Kẻ địch bị phá dùng hiệu ứng `enemy-explosion` / `Explosion` (3.2: drone nổ khi chạm; kẻ địch đi vào laser chưa bị phá, 07 tồn đọng). Các sprite chó robot, cua máy, robot bay trắng trong video demo của Ansimuz **không có** trong Warped City 1 và 2 đang dùng; muốn dùng thì phải mua gói đầy đủ và kiểm tra giấy phép trước (05_Assets).

## 8. Cấu trúc game

| Khu vực | Số màn | Tileset | Chủ đề cơ chế |
|---|---|---|---|
| Khu 1 — The Undercity | 5 | Warped City | Làm quen tiếng vọng, bệ áp lực, cửa, cần gạt, nút hẹn giờ, chồng tiếng vọng |
| Khu 2 — The Skyline | 7 | Warped City 2 | Nền di động, laser, kẻ địch, tiếng vọng làm mồi nhử |
| Khu 3 — Chronos Tower | 7 + màn kết | Tái sử dụng cả hai, đổi ánh sáng và màu | Kết hợp mọi cơ chế, cao trào cốt truyện; 3-6, 3-7 dài và khó, đủ mọi loại kẻ địch |
| Chương 2, khu 1 (sau khi phá đảo, mốc M6 ở 08) | khoảng 5 | Warped: Super Grotto Escape (miễn phí, CC0) | Thế giới và kẻ địch mới, cùng cơ chế tiếng vọng; thay cho "khu thử thách" cũ |

**Chương (chốt 16/11/2026):** 20 màn trên (Khu 1–3, kết ở 3-F) là **Chương 1**. Người làm muốn game có vài chương: mỗi chương là một thế giới mới (tileset, nền, kẻ địch riêng) nhưng giữ nguyên cơ chế tiếng vọng. Chương 2 (mốc M6, làm sau khi Chương 1 phát hành `v1.0`) dùng gói miễn phí cùng tác giả Ansimuz (Super Grotto Escape); chương sau chọn gói khi tới (ngân sách asset vài USD, không mua gói 50 USD). Cốt truyện chương sau quyết khi thiết kế, không đổi kết Chương 1.

Tổng 20 màn chính (chốt 14/11/2026; 18 từ 31/10/2026) + khu thử thách mở sau khi qua 3-F. Người làm muốn có màn dài, khó, "gây ức chế" và game dài hơn: 3-6, 3-7 là cao trào trước màn kết, khu thử thách dành cho ai muốn chơi tiếp. Mỗi cơ chế mới đi theo nhịp: màn giới thiệu → màn kiểm tra → màn ghép; độ khó tăng theo số tiếng vọng phải dùng cùng lúc (Khu 1 par 0–2, Khu 2 par 1–3, Khu 3 par 2–4).

Chi tiết từng màn ở 06_Levels.md.

## 9. Tiến trình và lưu game

- Màn mở khoá tuần tự: màn đầu luôn mở, các màn sau mở khi màn ngay trước đã qua (màn đã qua thì luôn mở). Màn hình chọn màn liệt kê mọi màn; màn chưa mở hiện `? ? ?` và không vào được.
- Lưu tự động: Memory Fragment lưu **ngay khi nhặt** (thoát màn giữa chừng không mất); màn đã qua và số tiếng vọng ít nhất từng dùng (kỷ lục) lưu khi Wren chạm cổng thoát; cài đặt áp dụng ngay và lưu khi đóng màn cài đặt.
- **Continue** ở màn hình chính vào màn đã mở đầu tiên chưa qua (qua hết thì màn cuối đã mở). Save trống thì nút này là **New Game**.
- Một slot lưu duy nhất.
- **Sao theo thời gian (task 4.4b):** mỗi màn 0–3 sao theo **thời gian giải**: đồng hồ chạy từ lượt 1 tới khi bấm E ở cổng, cộng mọi lượt (chết, Q, R vẫn tính), không tính lúc tạm dừng, hộp thoại, nhật ký và cảnh xem trước. ≤ mốc vàng = 3 sao, ≤ mốc bạc = 2, ≤ mốc đồng = 1, chậm hơn = **0 sao** (vẫn qua màn). Mỗi màn có 3 mốc trong `LevelData`, tỉ lệ vàng : bạc : đồng ≈ 1 : 2 : 3.4 (mốc thật đặt ở 4.5). Replay từ bảng kết quả là lần thử mới, đồng hồ về 0. Save giữ riêng từng kỷ lục, chỉ tốt lên: ít tiếng vọng nhất, thời gian nhanh nhất, nhiều sao nhất (3-F cũng lưu sao dù không có bảng kết quả).
- **Phần thưởng sao (task 4.4c, 4.4d):** mỗi sao *mới* đạt được cho 1 token; token mua bộ màu và phụ kiện cho Wren trong màn **WARDROBE** (menu chính). Mua đồ không làm mất sao của màn. Đồ gắn với từng nhân vật để Chương 2 có thể thêm nhân vật chọn được như trang phục, mỗi nhân vật một bộ phụ kiện riêng (M6).
  - **Token** (4.4c) = tổng sao tốt nhất của mọi màn − token đã tiêu. Sao tốt nhất chỉ tăng nên mỗi sao trả token đúng một lần; chơi lại cùng số sao không được thêm gì. Tối đa 60 token (20 màn × 3 sao), dùng chung cho cả game.
  - **7 bộ màu** (4.4c, nhóm COLOURS): COURIER (vàng, bộ gốc, miễn phí), EMBER 3, MINT 4, NEON 4, SKY 5, MOSS 6, SHADOW 10 token (cộng 32). Chỉ đổi màu áo, tóc, quần / tất, viền giày, mắt kính; da, viền đen, kính giữ nguyên. Phần còn lại trong 60 token dành cho phụ kiện 4.4d, nên đủ 60 sao thì mua được hết.
  - **8 phụ kiện** (4.4d): nhóm HEAD: BEANIE 2, CAP 3, ANTENNA 3, HEADPHONES 4, HALO 5; nhóm NECK: SCARF 2, BANDANA 3, LED COLLAR 4 (cộng 26; với 32 của bộ màu là 58 / 60 token). Sprite nhỏ vẽ theo pixel của đầu Wren, bám đầu / cổ ở mọi khung hình (idle, run, jump kể cả khi lộn ngược, fall, hurt), lật theo hướng, đeo được cùng mọi bộ màu. Phụ kiện có thể tháo (Enter trên món đang đeo); bộ màu thì luôn mặc một bộ.
  - Món mua xong được mặc ngay; mỗi nhóm mặc một món. Wren và mọi tiếng vọng mặc bộ đã chọn khi chơi (tiếng vọng vẫn nhuộm xanh lơ, nên chỉ thấy khác ở độ sáng tối: cố ý, để echo dễ nhận ra). Lưu ngay khi mua / mặc.

## 10. Giao diện

- **HUD:** biểu tượng số tiếng vọng hiện có / tối đa (góc trên trái, mỗi ô một viên kim cương; khi đã đầy, ô của tiếng vọng cũ nhất nhấp nháy vì lượt này kết thúc sẽ thay nó); thanh thời gian lượt (giữa phía trên, chuyển đỏ và nhấp nháy ở 10 giây cuối); tên màn (hiện khi vào màn rồi mờ dần, không hiện lại khi đặt lại lượt). Màn không có tiếng vọng (1-1) không hiện ô tiếng vọng và thanh thời gian. **Thanh sao** (góc trên phải, 4.4b, mọi màn kể cả 1-1): đồng hồ thời gian giải đếm lên từ `0:00`, bên phải là thanh vơi liên tục (đầy lúc bắt đầu, cạn ở 1.7 × mốc đồng, nên phần trái sau vạch đồng là vùng 0 sao); 3 vạch ở mốc đồng / bạc / vàng, trên mỗi vạch một ngôi sao vàng; thanh vơi qua vạch nào thì sao đó nhấp nháy rồi tắt (xám) kèm tiếng "bíp" nhỏ; màu thanh vàng → bạc → đồng → xám theo số sao còn lại. Góc dưới phải có dòng nhắc phím `F END RUN   Q UNDO ECHO   R RESTART` (ẩn ở màn không có tiếng vọng), thêm sau chơi thử 2.16. Trong lúc cảnh quay xem trước màn chạy, chỗ đó hiện `PRESS ANY KEY TO SKIP` thay cho dòng nhắc phím (4.1b).
- **Hộp thoại:** khung ở đáy màn hình, tên người nói (màu riêng), chân dung nhỏ nếu có (ARC: mặt trên màn hình), tối đa 3 dòng chữ chạy từng chữ kèm tiếng "blip"; bấm một lần hiện hết dòng, bấm nữa sang dòng sau. Khi hộp mở, cả màn tạm dừng (Wren, tiếng vọng, thời gian lượt). Gần terminal hiện phím **E**; terminal chưa đọc thì màn hình nhấp nháy.
- **Nhật ký (Memory Fragments):** phím J mở; cả màn tạm dừng như hộp thoại. Danh sách mọi trang (đã nhặt hiện tên, chưa nhặt hiện `? ? ?`), số trang đã nhặt / tổng, trang đang chọn hiện tiêu đề, màn tìm thấy và nội dung. Nhặt một mảnh thì góc trên phải hiện thông báo "MEMORY FRAGMENT" + tên trang vài giây. Menu chính và menu tạm dừng (2.13) cũng mở được nhật ký.
- **Màn hình chính:** nền Undercity 3 lớp trôi chậm, tên game, câu tagline; New Game / Continue, Levels, Wardrobe (4.4c), Journal, Settings, Controls, Credits, Quit. Nhạc Khu 1 bắt đầu từ đây và chạy liền vào màn.
- **Chọn màn:** danh sách màn (đã qua: 3 ngôi sao nhỏ, sáng theo sao tốt nhất; chưa mở: `? ? ?` `LOCKED`), dòng đầu `x/20 CLEAR  y/60 STARS`; bên phải: khu, tên màn, kỷ lục tiếng vọng / par, Memory Fragment của màn đã nhặt chưa, `BEST TIME`, `STARS` (3 mốc vàng / bạc / đồng). Màn qua trước 4.4b chưa có thời gian: 0 sao, `-:--.-` tới khi chơi lại.
- **Wardrobe** (4.4c): khung `WARDROBE` 264 × 192 trên lớp tối, `TOKENS x` màu vàng góc trên phải. Bên trái danh sách món của nhóm đang xem: ô màu nhỏ, tên, cột phải `WORN` (xanh) / `OWNED` / giá (vàng nếu đủ token, mờ nếu thiếu). Bên phải Wren chạy tại chỗ (cỡ 2×), **mặc thử ngay** món đang chọn kể cả chưa mua; dưới là tên, giá và `ENTER  BUY` / `ENTER  WEAR` / `WEARING NOW` / `NEED x MORE TOKENS`. Enter mua (tiếng "ting" như sao) rồi mặc luôn; thiếu token thì tiếng báo khoá. Dòng nhóm `< COLOURS >` chỉ hiện khi có từ 2 nhóm, Enter để sang nhóm sau (`< COLOURS >` → `< HEAD >` → `< NECK >`, từ 4.4d). Hình xem trước đội mũ / đeo khăn đang mặc, món đang chọn thay vào nhóm của nó; món phụ kiện đang đeo có gợi ý `ENTER  TAKE OFF`. Esc / BACK về màn hình chính.
- **Controls** (2.16): bảng liệt kê mọi phím và tác dụng (di chuyển, nhảy, E, F, Q, R, J / Tab, Esc), mở từ màn hình chính và menu tạm dừng; Esc hoặc BACK để đóng.
- **Menu tạm dừng** (Esc): Resume, Journal, Settings, Controls, Main Menu; cả màn đứng yên như khi mở hộp thoại. Không có nút chơi lại (phím R).
- **Cài đặt:** Music và Sound (10 nấc, 100% = mix gốc), Fullscreen bật / tắt (tắt = cửa sổ bội số nguyên của 384 × 216), Screen Shake bật / tắt (tắt mọi rung màn hình, cho người dễ chóng mặt), VSync bật / tắt (tắt = tối đa 240 FPS; chỉ đổi hình, không đổi gameplay vì logic chạy theo tick). Mặc định bật hết. Dùng chung cho màn hình chính và menu tạm dừng (task 4.3).
- Menu dùng được bằng chuột, bàn phím, tay cầm; rê chuột lên dòng nào là chọn dòng đó; có tiếng tick khi chọn, tiếng xác nhận, tiếng quay lại, tiếng báo khi chọn màn bị khoá.
- **Credits** (4.4): khung `CREDITS` trên lớp tối, chữ căn giữa cuộn chậm lên (đứng yên 2 s rồi 14 px/s, hết thì cuộn lại từ đầu): tên game, người làm, nguồn art / nhạc / font kèm license (05_Assets mục 8), "Thank you for playing.". Mở từ dòng CREDITS ở màn hình chính; Esc hoặc BACK để đóng. Sau `THE END` của 3-F, game về màn hình chính và **mở credits trước**, nhạc kết vẫn chạy; đóng credits thì về menu và đổi sang nhạc menu. Không có trong menu tạm dừng.
- **Màn hình kết quả** (2.14): bảng `LEVEL CLEAR` trên lớp tối, tiếng vọng vẫn phát lại phía sau. Tên màn + khu; 3 ngôi sao (4.4b) sáng lần lượt sau 0.7 s, cách nhau 0.65 s, mỗi sao nảy to rồi co lại kèm tiếng "ting" chuông (cao dần sao 1 → 3); `TIME` (thời gian giải, kèm `NEW BEST` khi phá kỷ lục cũ hoặc `BEST …` khi chậm hơn kỷ lục); `STAR TIMES` (3 mốc); `ECHOES USED x / PAR y` kèm nhãn `UNDER PAR!` / `ON PAR` / `OVER PAR`; `BEST` (kỷ lục ít echo nhất, kèm `NEW BEST` khi vừa phá kỷ lục cũ); `FRAGMENT`: tên trang hoặc `NOT FOUND` (chỉ hiện khi màn có Memory Fragment). Nút: Next Level (ẩn ở màn cuối), Replay (chơi lại từ lượt 1, xoá hết tiếng vọng, không tải lại màn), Main Menu.

## 11. Hình ảnh và âm thanh (juice)

- URP 2D Lights: đèn neon, đèn đường, Wren có ánh sáng nhẹ quanh người; tiếng vọng phát sáng màu xanh lơ.
- Shader tiếng vọng: viền phát sáng, trong suốt nhẹ, nhiễu sọc kiểu glitch.
- Post-processing: bloom, vignette; chromatic aberration ngắn khi kết thúc lượt.
- **Hiệu ứng tua lại** (4.1): khi kết thúc lượt, cả màn hình giật như băng video đang tua trong 0.35 s (dải ngang lệch từng pixel, sọc quét, ánh xanh lơ màu tiếng vọng), cùng lúc với chromatic aberration.
- **Cảnh quay xem trước màn** (4.1b): mỗi lần vào màn (từ menu hoặc Next Level), màn hiện dần ở chỗ cổng ra, đứng khoảng 1 giây, rồi camera lướt ngược về Wren, đi qua cửa, bệ, cần gạt, nút, laser, nền di động và kẻ địch (không chiếu Memory Fragment), dừng ở Wren nửa giây rồi vào lượt 1. Lướt tối thiểu 1.5 s, tối đa 7 s (màn dài lướt nhanh hơn). Trong lúc đó cả màn đứng yên (kẻ địch, nền, đồng hồ lượt; nhạc vẫn chạy), nên không gì xảy ra với Wren và lượt 1 bắt đầu y như mọi lượt sau. Bấm bất kỳ phím, nút chuột hay nút tay cầm để bỏ qua: camera cắt thẳng về Wren. Không chạy lại khi bấm R, chết hay Replay. Màn có cổng ra nằm ngay trong màn hình đầu thì không có cảnh quay.
- **Đi vào cổng** (4.1c): cửa cuốn kéo lên trong 0.3 s khi Wren lại gần, chữ E phía trên cổng; sau khi bấm E, Wren đi vào giữa, mờ dần trong 0.35 s, cửa hạ xuống.
- Cinemachine: camera mượt, screen shake nhẹ khi chết; rung nhẹ khi Wren rơi từ cao hơn 6 ô, và khi drone nổ (yếu dần theo khoảng cách, nổ xa ngoài màn hình gần như không rung). Tiếng vọng tiếp đất không làm rung.
- **Co giãn và bụi** (4.1): Wren và tiếng vọng dài ra khi bật nhảy, bẹp xuống khi tiếp đất rồi trở lại trong khoảng 0.15 s; bụi tạt ra hai bên chân khi tiếp đất và phả nhẹ khi bật nhảy (bụi tiếng vọng màu xanh lơ). Chỉ là hình: collider không đổi, tiếng vọng không lệch.
- Âm nhạc: nhạc nền theo khu vực.
- **Nhạc phân lớp theo số tiếng vọng** (4.2): nhạc là bản trộn sẵn (không có từng lớp nhạc cụ), nên mỗi tiếng vọng đang hiện trên màn "thêm một lớp" bằng hiệu ứng trên nhóm Music. Wren đi một mình: nhạc bị lọc đục như vọng từ phòng bên (cắt ở 1200 Hz). 1 tiếng vọng: mở tới 3000 Hz và có tiếng dội (vang 450 ms). 2 tiếng vọng: 7000 Hz, dội mạnh hơn. Từ 3 tiếng vọng: nhạc đủ dải, dội rõ nhất. Đổi mượt trong khoảng 0.8 s. Tiếng vọng chạm bẫy biến mất thì nhạc tụt một lớp tới lượt sau. Menu, đoạn kết và sau khi qua cổng không đổi theo. Chỉ là âm thanh, không ảnh hưởng gameplay.
- Âm thanh: bước chân, nhảy, tiếp đất, kích hoạt nút, cửa, tạo/tan tiếng vọng, terminal.
- **Thế giới sống** (task 2.17, xong 07/11/2026): khoảng 6–15 giây một xe bay (`v-red`, `v-truck`, `v-yellow`) chạy ngang phía sau màn, hai chiều, hai lớp độ sâu (xa thì nhỏ, tối, chậm); mỗi màn 2–3 biển neon có hình động, thỉnh thoảng chập chờn như bóng sắp hỏng; đèn giao thông đổi xanh → vàng → đỏ. Có ở mọi màn Khu 1 (xe bay có cả ở màn hình chính). Chỉ để nhìn: không ảnh hưởng gameplay hay echo, không reset khi đặt lại lượt, dừng khi tạm dừng, không cần lặp lại giống nhau giữa các lần chơi.

## 12. Phạm vi

**Trong phạm vi:** mọi thứ ở mục 4–11.

**Ngoài phạm vi (không làm):**
- Tua ngược thời gian tự do
- Wren chiến đấu, vũ khí, máu (kẻ địch thì có tấn công, mục 7)
- Nhiều kết thúc
- Trình tạo màn cho người chơi
- Multiplayer, mobile
- Lồng tiếng, cutscene hoạt hình (đoạn kết 3-F dựng bằng cảnh trong màn, camera và thoại, không phải phim vẽ riêng)
- Đổi phím tuỳ chỉnh (keybinding) — có thể xem xét nếu dư thời gian

## 13. Câu hỏi mở

- ~~Tiếng vọng có rắn với Wren không~~ — đã chốt 25/10/2026: rắn từ phía trên (mục 4.5).
- ~~Có cần snapshot vị trí để chống lệch không~~ — đã chốt 25/10/2026: không cần (03_Architecture mục 6).
- **[CẦN QUYẾT ĐỊNH]** Có hiển thị thanh thời gian lượt hay không, hay chỉ cảnh báo khi gần hết.
- **[CẦN BỔ SUNG]** Hạn nộp đồ án và yêu cầu chấm điểm (ghi vào 07_Progress).
