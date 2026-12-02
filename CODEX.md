# Ngữ cảnh Codex — Chiến Kê

## Mục tiêu
Xây dựng game đối kháng 2D 1v1 bằng Unity/C#, lấy SRS v0.1 làm nguồn yêu cầu chính. Nhân vật là gà trống với dáng và giải phẫu tự nhiên, không nhân hóa/không tạo dáng võ sĩ người; không khí dân gian làng quê Việt Nam. Người chơi điều khiển di chuyển, nhảy/vỗ cánh, né thấp và đòn mổ/đá. Đồ họa/animation do nhóm riêng cung cấp sau.

## Thứ tự ưu tiên nguồn
1. Yêu cầu trực tiếp mới nhất của chủ dự án.
2. `Docs/SRS.md`, giữ nguyên mã yêu cầu; các mục gắn nhãn đề xuất phải được duyệt trước khi coi là yêu cầu đã chốt.
3. Quyết định được chủ dự án duyệt và ghi ở `Docs/DECISIONS.md`.
4. Kiến trúc/kế hoạch là đề xuất triển khai, không được ghi đè SRS.

Tệp tham chiếu gốc: `Docs/Chien_Ke_SRS_v0.1.pdf`.

## Quy trình nhận nhiệm vụ
- Mở đầu bằng `AGENTS.md`, `Docs/PROGRESS.md`, sau đó đọc tài liệu đặc thù.
- Chốt phạm vi và liên kết mã SRS, làm lát nhỏ, không dựng framework tổng quát.
- Với thay đổi nhiều file hoặc có tác động gameplay, nêu cách làm và tiêu chí nghiệm thu trước khi code.
- Có thể đề xuất agent chuyên biệt (gameplay, UI, art integration, QA, tài liệu) khi việc độc lập. Chỉ phân công khi điều phối viên bật tác vụ song song; mỗi agent cần phạm vi file, đầu vào/đầu ra và cách kiểm tra rõ ràng. Không cho hai agent sửa chung file; tích hợp tại worktree/branch riêng nếu Git đã sẵn sàng.
- Với người mới Unity, giải thích GameObject, Component, Inspector, prefab, scene và thao tác Editor khi xuất hiện.
- Không tự thêm package/đổi Unity, không sửa Scene/config ngoài phạm vi, không xóa/ghi đè asset hay push.
- Kiểm tra theo phạm vi; nếu không chạy được, ghi chính xác lý do.
- Cập nhật tiến độ, nhiệm vụ và quyết định khi có thay đổi thực tế.

## Tài liệu phối hợp
- `AGENTS.md`: quy tắc cho mọi agent/session.
- `Docs/PROGRESS.md`: hiện trạng đã khảo sát và kết quả công việc.
- `Docs/TASKS.md`: backlog và phụ thuộc.
- `Docs/ROADMAP.md`: giai đoạn và điều kiện chuyển tiếp.
- `Docs/DECISIONS.md`: quyết định đã xác nhận hoặc đang chờ chủ dự án.
- `Docs/ARCHITECTURE.md`: mô hình đích, không có nghĩa code đã tồn tại.

## Git và môi trường
Khảo sát ban đầu không tìm thấy `.git`; `git rev-parse` báo “not a git repository”. Unity version/package được đọc từ `ProjectSettings/ProjectVersion.txt` và `Packages/manifest.json`. Không khởi tạo Git, cài công cụ hoặc thay đổi project setting trong phiên chỉ viết tài liệu.

## Quy trình phát triển
Nền tảng → prototype hình khối → điều khiển/di chuyển → chiến đấu → kỹ năng/combo → art/animation → AI → UI/âm thanh/hiệu ứng → QA/tối ưu/build. Mỗi lát có tiêu chí nghiệm thu, xác minh và cập nhật tiến độ.
