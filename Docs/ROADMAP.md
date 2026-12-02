# Lộ trình phát triển

Lộ trình giữ các giai đoạn người dùng yêu cầu và căn chỉnh với mốc M1–M5 trong SRS. Chưa đặt ngày vì lịch, ngân sách và nhịp học chưa xác nhận.

| Giai đoạn | Phạm vi | Điều kiện hoàn thành |
|---|---|---|
| 1. Nền tảng dự án | Nhận diện template, chuẩn bị cấu trúc, xác nhận Git workflow/công cụ; học GameObject/Component/C# cơ bản. | Unity mở project sạch; workflow được xác nhận. Không cài package/đổi Unity nếu chưa duyệt. |
| 2. Prototype hình khối | Arena tối giản, hai hình placeholder, camera và biên sân. | Hai fighter hiện rõ trong vùng chơi, không ra ngoài sân. |
| 3. Điều khiển và di chuyển | Input, trái/phải, nhảy, tiếp đất, né thấp, hướng mặt. | FR-09 đạt với placeholder; input được kiểm tra. |
| 4. Hệ thống chiến đấu | State fighter, startup/active/recovery, hitbox/hurtbox, HP, hurt/knockback. | FR-10–13 đạt; trúng/hụt/né/không đánh lặp được kiểm tra. |
| 5. Kỹ năng và chuỗi hành động | Mổ/đá theo SRS; cấu hình thông số; xác định phạm vi combo MVP. | Hành động SRS hoạt động; combo v0.2 không lấn MVP nếu chưa duyệt. |
| 6. Tích hợp art/animation | Nhận asset, ghi nguồn/license, thiết lập pivot/rig/controller và đồng bộ hitbox. | Art thay placeholder mà không đổi luật combat; FR-17–20 được kiểm tra. |
| 7. AI đối thủ | FSM dùng chung lệnh/luật fighter, reaction delay, reset/pause. | FR-14–16 đạt ở tình huống cơ bản. |
| 8. UI, âm thanh và hiệu ứng | Menu, HUD, pause/result, audio settings, hiệu ứng hỗ trợ đọc trận. | FR-01–08, FR-20–21 đạt; kiểm tra tiếng Việt/độ phân giải. |
| 9. QA, tối ưu và đóng gói | Test FR/NFR, cân bằng, Windows build offline. | Không lỗi chặn trận; NFR đạt hoặc ngoại lệ được duyệt bằng văn bản. |

## Cổng chuyển giai đoạn
- Chưa tích hợp art trước khi điều khiển/combat placeholder ổn định.
- Chưa tăng độ phức tạp AI trước khi luật fighter dùng chung hoạt động.
- Mỗi giai đoạn cần kiểm tra phù hợp và cập nhật `PROGRESS.md`.
- Thông số “đề xuất” cần được chủ dự án duyệt trước khi cân bằng cuối.
