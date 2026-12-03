# Quyết định kỹ thuật và câu hỏi mở

**Đã xác nhận** = chủ dự án đã nêu rõ; **Đề xuất** = hướng kỹ thuật chưa duyệt; **Cần xác nhận** = câu hỏi chủ dự án. Thông số trong SRS v0.1 không mặc nhiên là cam kết.

## Đã xác nhận
| ID | Quyết định | Nguồn |
|---|---|---|
| C-01 | Game đối kháng 2D 1v1 bằng Unity/C#; gà dáng tự nhiên, không nhân hóa; phong cách làng quê Việt Nam. | Yêu cầu chủ dự án và SRS 1.2 |
| C-02 | Phiên đầu chỉ tạo tài liệu/kế hoạch; không gameplay, scene, package hay Unity config. | Yêu cầu chủ dự án |
| C-03 | Không tự cài package, đổi Unity, xóa file, ghi đè tài nguyên, sửa GUID hoặc push GitHub. | Yêu cầu chủ dự án |

## Đề xuất triển khai (chưa chốt)
| ID | Đề xuất | Lý do / xem lại |
|---|---|---|
| D-08 | Fighter gồm component nhỏ controller, movement, combat, health; Player/Bot cùng phát lệnh. | Dễ học; xem lại sau prototype. |
| D-09 | Rigidbody2D/Physics2D cho sàn và hit/hurt; dữ liệu mô tả startup/active/recovery. | Phù hợp 2D/SRS; xác minh bằng prototype. |
| D-10 | Tách scene menu và arena nếu xác nhận flow SRS; giữ template đến khi rà tác động. | Giảm coupling và tránh xóa nhầm. |
| D-11 | Không thêm package MVP khi Input System, URP, Test Framework đã có. | Hạn chế thay đổi; xem lại theo nhu cầu cụ thể. |
| D-12 | Chạy agent song song chỉ cho việc độc lập, file riêng; dùng branch/worktree riêng khi cần. | Tránh xung đột; remote đã được kết nối. |
| D-20 | T-008 dùng countdown 3 giây và tạo HUD uGUI tạm lúc chạy trong `PrototypeArena`; chưa tạo menu hoặc prefab UI. | Đủ thử vòng đời trận mà không thêm package/đụng flow animation. T-009 sẽ thay giao diện thử bằng HUD/menu được thiết kế; thời lượng countdown có thể chỉnh sau playtest. |

## Đã cài theo yêu cầu chủ dự án
| ID | Quyết định/cấu hình | Trạng thái |
|---|---|---|
| D-15 | Cài Unity Technologies Codex plugin `unity@unity-agent-plugin` phiên bản `0.1.10-beta` toàn cục. | Đã cài; có thể cần session Codex mới để nạp skill. |
| D-16 | Dùng Coplay MCP for Unity, package Unity ghim `v10.3.0`; Codex server `unityMCP` dùng stdio qua uvx. | Cấu hình đã ghi; package đã resolve vào lock/cache; handshake trong Editor còn chờ xác nhận. Không cài thêm Unity MCP thứ hai. |
| D-17 | Dùng `uv`/`uvx` bản `0.13.12` cài qua WinGet làm runtime cho MCP. | Đã cài; server `--help` xác nhận chạy được. |
## Chờ chủ dự án xác nhận — theo SRS
| ID | Câu hỏi | Ảnh hưởng |
|---|---|---|
| D-01 | “Chiến Kê” là tên chính thức hay tên làm việc? | Branding, title/menu, build. |
| D-02 | Chọn vùng Bắc/Trung/Nam Bộ và mức hiện thực hình ảnh nào? | Art, bối cảnh, âm thanh. |
| D-03 | Chọn sân đình hay sân nhà/sân đất? | Bố cục arena và nền. |
| D-05 | Cấu hình máy Windows chuẩn cho NFR-01? | Mục tiêu 60 FPS. |
| D-06 | Cách làm animation, ngân sách/quyền asset và lịch? | Kế hoạch art và mốc. |
| D-07 | Sau MVP ưu tiên combo, thể lực hay nhiều hiệp? | Roadmap sau MVP. |
| D-13 | Workspace này được quản lý Git trên nhánh `main`, remote `origin` là repo GitHub do chủ dự án cung cấp. | Đã thực hiện theo yêu cầu ngày 2026-12-02; không force-push. |
| D-14 | Trạng thái Editor và kết nối MCP | Editor `6000.3.29f1` nhận giấy phép qua Hub. Đã xác minh Coplay MCP qua HTTP cục bộ bằng trạng thái Editor và Console ngày 2026-12-03. |

## Đã duyệt dùng tạm cho prototype

| ID | Phạm vi | Giá trị |
|---|---|---|
| D-04 | Chủ dự án duyệt dùng thông số SRS v0.1 cho prototype ngày 2026-12-02. Chốt thông số phát hành sau khi chơi thử. | 60 giây, 100 HP mỗi bên. A/D: di chuyển, W: nhảy/vỗ cánh, S: né thấp, J: mổ, K: đá, Esc: tạm dừng. Mổ: 8 HP, 0,12 / 0,08 / 0,22 giây. Đá bật: 16 HP, 0,20 / 0,10 / 0,35 giây. Ba khoảng thời gian lần lượt là chuẩn bị, hiệu lực và hồi đòn. |
| D-18 | Giá trị thử cho di chuyển T-006 trong `PrototypeArena`, sẽ chỉnh theo cảm giác khi chơi thử. | Tốc độ ngang 4,5 đơn vị/giây, tốc độ bật ban đầu 7,4 đơn vị/giây, chiều cao collider lúc né bằng 65% chiều cao đứng. Lớp hiển thị dùng hai sprite tĩnh để giữ phần thử điều khiển độc lập với Animator. |
| D-19 | Hitbox và thời gian Hurt tạm cho T-007, chỉnh trong Inspector khi cân bằng. | Hurt sau mổ 0,18 giây và sau đá 0,28 giây. Tạm dùng Box Collider của thân gà làm hurtbox để dáng né ảnh hưởng trực tiếp đến vùng trúng đòn. |

Cập nhật khi chủ dự án quyết định; ghi ngày/tác động nếu phù hợp.
