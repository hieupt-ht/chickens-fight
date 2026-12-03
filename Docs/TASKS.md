# Backlog và thứ tự ưu tiên

Trạng thái được cập nhật theo kết quả thực tế. Thứ tự triển khai dựa trên các phụ thuộc của từng nhiệm vụ.

| ID | Ưu tiên | Nhiệm vụ | Phụ thuộc / điều kiện hoàn thành |
|---|---|---|---|
| T-001 | P0 | A — Ghi quyết định D-01…D-07 trong `DECISIONS.md`. | D-04 đã duyệt tạm để làm prototype. Các quyết định còn lại vẫn mở. |
| T-002 | P0 | Xác minh Git, nhánh `main` và remote GitHub. | Đã xác minh `main` theo dõi `origin/main` và GitHub có commit khởi tạo. |
| T-003 | P0 | A — Xác minh Unity `6000.3.29f1`, Console, scene khởi động và Coplay MCP handshake. | Đã xác minh Editor mở `PrototypeArena`, Coplay kết nối và truy vấn Console trả về 0 lỗi sau lượt thử. |
| T-013 | P0 | A — Xác minh Unity Agent Plugin và MCP trong Editor. | Đã đọc hướng dẫn Unity của plugin. Đã gọi Coplay MCP và đọc được trạng thái Editor. |
| T-014 | P0 | B — Kiểm kê asset Ga Xam, frame, loop, baseline, animation prototype và nguồn/quyền sử dụng. | Có bảng nhóm animation, rủi ro và câu hỏi cho người bàn giao; không sửa/xóa/ghi đè asset gốc. |
| T-004 | P1 | A — Lập kế hoạch template sample: asset giữ/lưu trữ/loại khỏi build. | Chỉ đổi/xóa sau duyệt; bảo toàn `.meta`/GUID. Không chặn prototype nếu dùng scene mới riêng. |
| T-005 | P1 | A — Tạo scene arena prototype riêng và hai fighter placeholder. | Hoàn tất lát dựng sân. Play Mode xác nhận camera thấy hai gà, cả hai chạm sàn và vách trái/phải chặn được gà tương ứng. |
| T-006 | P1 | A — Điều khiển trái/phải, nhảy, tiếp đất, né thấp và biên sân. | Phần điều khiển FR-09 đã qua Play Mode với A/D, W, S, sàn và hai vách. Hình ảnh vỗ cánh thuộc phần tích hợp animation T-016. |
| T-015 | P1 | B — Kiểm chứng importer/builder hiện có, lập hợp đồng Animator và tạo preview cô lập. | Các frame đúng thứ tự, pivot/baseline chấp nhận được; chưa sửa asset nguồn; hợp đồng tham số được A duyệt. |
| T-007 | P1 | A — Combat mổ/đá, ba pha đòn, vùng va chạm, HP và khóa thao tác trong Hurt. | Đã kiểm tra trong Play Mode cả hai đòn trúng, hụt, mỗi đòn trừ máu một lần và mổ chỉ từ mặt đất. Còn kiểm tra né thấp trước đòn cao và giới hạn đá trên không trong ca thử riêng. |
| T-008 | P1 | A — RoundManager: countdown, clock, kết quả, pause/reset. | Hoàn tất prototype. MCP Play Mode đã kiểm tra countdown, timeout, hết HP, hòa khi hai hitbox cùng trúng, Esc qua Input System và chơi lại. Nút Về menu thuộc T-009. |
| T-009 | P1 | A — Thay HUD runtime tạm bằng HUD/menu tối thiểu theo luồng giao diện. | T-008; FR-01, FR-04, FR-07. Giữ hành vi kết quả/reset đã có. |
| T-016 | P1 | B — Tạo Animator Controller và prefab trình bày Ga Xam; nối sau khi hợp đồng gameplay/animation được chốt. | Clip cần thiết chạy đúng loop/trigger; không sửa scene gameplay hay luật hit. |
| T-010 | P1 | A — Bot FSM dùng chung luật fighter. | T-006…T-008; FR-14–16; có thể đấu trọn trận và pause/reset đúng. |
| T-011 | P2 | B — Tích hợp art/animation/audio và xác nhận nguồn/quyền asset. | Placeholder combat ổn định, asset bàn giao đủ; FR-17–21. |
| T-012 | P2 | A + B — Nghiệm thu FR/NFR, cân bằng và Windows build offline. | MVP hoàn tất; ghi cấu hình, kết quả chạy và ngoại lệ. |

## Quy tắc backlog
- Cập nhật ưu tiên/trạng thái theo bằng chứng.
- Mỗi task triển khai cần tiêu chí nghiệm thu, file sở hữu và bước xác minh.
- Không đánh dấu xong chỉ vì tài liệu thiết kế đã viết; cần hiện thực và kiểm tra.
- Phân vai, phụ thuộc và cách tránh xung đột được mô tả đầy đủ trong `Docs/TEAM_PLAN.md`.
