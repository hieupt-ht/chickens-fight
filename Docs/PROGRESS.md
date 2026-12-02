# Tiến độ thực tế

**Cập nhật:** 2026-12-02 (ngày môi trường Codex hiển thị).  
**Giai đoạn:** Khởi tạo tài liệu; chưa triển khai gameplay.

## Đã kiểm chứng
- SRS PDF gốc đọc được, có 8 trang; bản gốc được lưu tại `Docs/Chien_Ke_SRS_v0.1.pdf`.
- `ProjectSettings/ProjectVersion.txt`: Unity `6000.3.29f1`, revision `96d2fe17529c`.
- `Packages/manifest.json` khai báo URP `17.3.0`, Input System `1.20.1`, 2D Feature `2.0.2`, Test Framework `1.6.0`, Cinemachine `3.1.5`, Timeline `1.8.13`, UGUI `2.0.0` và các package khác.
- Có `Assets/Scenes/SampleScene.unity` (~7,157,081 byte), nhiều thư mục/asset/template Platformer, scripts, tutorials, audio và character sample. Project không trống về asset; gameplay Chiến Kê chưa được xác nhận/triển khai.
- Git repository được khởi tạo trong workspace trên nhánh `main`; remote `origin` trỏ tới `https://github.com/hieupt-ht/chickens-fight.git`. Commit đầu tiên đang được chuẩn bị để push.
- PDF được trích xuất bằng thư viện `pypdf` có sẵn trong runtime Codex; không cài package.
- Tool inventory có image generation, web search, GitHub, PDF/document, plugin-management và Codex tools. Danh mục runtime không xác nhận quyền kết nối tài khoản/plugin cụ thể.

## Chưa kiểm chứng
- Chưa mở Unity Editor; chưa xác nhận compile, scene startup, console hoặc Play Mode.
- Không tìm thấy Unity Hub Editor tại `C:\Program Files\Unity\Hub\Editor`; Editor có thể ở nơi khác hoặc chưa cài.
- Chưa rà soát toàn bộ scripts/sample để xác định khả năng tái sử dụng.
- Chưa xác nhận skill/plugin đã cài vào project. Skills đọc được từ cache Codex, không phải project dependency.

## Thay đổi trong phiên đầu
- Tạo tài liệu khởi tạo và bản Markdown SRS; sao chép PDF gốc.
- Không sửa code gameplay, Scene, manifest/package lock, ProjectSettings hoặc Unity metadata.
- Chưa chạy test/build; không có tuyên bố kiểm thử thành công.

## Việc kế tiếp
Theo `Docs/TASKS.md`: xác nhận quyết định nền tảng, mở project đúng phiên bản trong Unity Hub và kiểm tra scene/console trước prototype.

