# Backlog và thứ tự ưu tiên

Trạng thái ban đầu: **Chưa bắt đầu**. Thứ tự dưới đây là đề xuất; chưa có thay đổi gameplay.

| ID | Ưu tiên | Nhiệm vụ | Phụ thuộc / điều kiện hoàn thành |
|---|---|---|---|
| T-001 | P0 | Chủ dự án duyệt câu hỏi nền tảng D-01…D-07 trong `DECISIONS.md`. | Có câu trả lời hoặc ghi mục còn mở. |
| T-002 | P0 | Thiết lập Git và nhánh `main`, kết nối remote GitHub, đẩy commit khởi tạo. | Đang thực hiện theo yêu cầu chủ dự án; không force-push. |
| T-003 | P0 | Mở project bằng Unity `6000.3.29f1`, xác nhận scene startup và console. | Không đổi cấu hình; ghi kết quả Editor thực tế. |
| T-004 | P1 | Lập kế hoạch template sample: asset giữ/lưu trữ/loại khỏi build. | Chỉ đổi/xóa sau duyệt; bảo toàn `.meta`/GUID. |
| T-005 | P1 | Tạo arena prototype và hai fighter placeholder. | Sau nền tảng; hiện rõ trong camera, nằm trong sân. |
| T-006 | P1 | Điều khiển: trái/phải, nhảy, tiếp đất, crouch. | FR-09; dùng input hiện có nếu phù hợp. |
| T-007 | P1 | Combat: mổ/đá, startup-active-recovery, hitbox/hurtbox, HP. | T-006; FR-10–13; kiểm tra trúng/hụt/né/mỗi đòn một hit. |
| T-008 | P1 | RoundManager: countdown, clock, kết quả, pause/reset. | T-005…T-007; FR-02, FR-05–08. |
| T-009 | P1 | HUD/menu tối thiểu. | T-008; FR-01, FR-04, FR-07. |
| T-010 | P1 | Bot FSM dùng chung luật fighter. | T-006…T-008; FR-14–16. |
| T-011 | P2 | Tích hợp art/animation/audio và giấy phép. | Placeholder combat ổn định, asset bàn giao; FR-17–21. |
| T-012 | P2 | Nghiệm thu FR/NFR, cân bằng và Windows build offline. | MVP hoàn tất; ngoại lệ ghi nhận bằng quyết định. |

## Quy tắc backlog
- Cập nhật ưu tiên/trạng thái theo bằng chứng.
- Mỗi task triển khai cần tiêu chí nghiệm thu, file sở hữu và bước xác minh.
- Không đánh dấu xong chỉ vì tài liệu thiết kế đã viết; cần hiện thực và kiểm tra.

