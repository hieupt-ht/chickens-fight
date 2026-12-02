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

## Chờ chủ dự án xác nhận — theo SRS
| ID | Câu hỏi | Ảnh hưởng |
|---|---|---|
| D-01 | “Chiến Kê” là tên chính thức hay tên làm việc? | Branding, title/menu, build. |
| D-02 | Chọn vùng Bắc/Trung/Nam Bộ và mức hiện thực hình ảnh nào? | Art, bối cảnh, âm thanh. |
| D-03 | Chọn sân đình hay sân nhà/sân đất? | Bố cục arena và nền. |
| D-04 | Duyệt thông số dự thảo 60 giây, HP 100, phím A/D/W/S/J/K, sát thương/timing mổ và đá? | Cân bằng, điều khiển, test. |
| D-05 | Cấu hình máy Windows chuẩn cho NFR-01? | Mục tiêu 60 FPS. |
| D-06 | Cách làm animation, ngân sách/quyền asset và lịch? | Kế hoạch art và mốc. |
| D-07 | Sau MVP ưu tiên combo, thể lực hay nhiều hiệp? | Roadmap sau MVP. |
| D-13 | Workspace này được quản lý Git trên nhánh `main`, remote `origin` là repo GitHub do chủ dự án cung cấp. | Đã thực hiện theo yêu cầu ngày 2026-12-02; không force-push. |
| D-14 | Unity Hub có Editor `6000.3.29f1` tại đường dẫn khác không? | Mở project và kiểm tra thực tế. |

Cập nhật khi chủ dự án quyết định; ghi ngày/tác động nếu phù hợp.

