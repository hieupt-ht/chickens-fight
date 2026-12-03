# Tiến độ thực tế

**Cập nhật:** 2026-12-03.

**Giai đoạn:** Đã triển khai và kiểm tra T-008 ở mức prototype; T-006/T-007 đã được kiểm tra trước đó.

## Mốc chia sẻ prototype (2026-12-03)

- Bản prototype T-005–T-008 gồm scene `PrototypeArena`, mã gameplay, hai sprite Ga Xam mà scene dùng (`Idle_00` và `CrouchHold_00`), metadata Unity tương ứng và tài liệu. Mở scene qua `Assets/_Project/Scenes/PrototypeArena.unity`, sau đó bấm Play.
- Bộ animation còn lại thuộc luồng kiểm kê của thành viên B. Coplay MCP là công cụ của máy kiểm thử; project chạy prototype với các package Unity vốn có.
- Đã kiểm tra tĩnh bản xuất từ Git index. Cả 13 GUID trong scene đều có đích hợp lệ trong project, URP hoặc tài nguyên tích hợp của Unity. Manifest của bản chia sẻ có Input System và uGUI.

## Round lifecycle T-008 (2026-12-03)

- `RoundManager` trong `Assets/_Project/Scripts/` điều khiển bốn trạng thái Countdown, Fighting, Paused và Result. Trận bắt đầu sau countdown 3 giây (giá trị prototype), mỗi bên có 100 HP và đồng hồ 60 giây theo D-04. Input người chơi bị khóa trong countdown, pause và màn hình kết quả.
- `Esc` được đọc qua Input System để gọi Pause/Resume. Khi pause, `Time.timeScale` về 0; countdown dùng thời gian unscaled nên có thể tạm dừng trước lúc bắt đầu mà vẫn giữ nguyên thời gian đếm. Đồng hồ chỉ giảm trong Fighting.
- Kết quả xử lý theo SRS: HP về 0 thì đối thủ thắng; nếu cả hai về 0 cùng bước vật lý thì hòa; hết giờ so HP và bằng nhau thì hòa. `RoundManager.FixedUpdate` chạy sau hai `FighterCombat` để gom kết quả knock-out của cùng bước.
- Chơi lại đặt lại HP, vị trí và rotation gốc, vận tốc, né thấp, input, phase/hit state/hướng của đòn, kết quả và đồng hồ; sau đó bắt đầu lại countdown. Có HUD prototype uGUI dựng lúc chạy với HP, đồng hồ, overlay pause/kết quả và nút Resume/Chơi lại. Chưa có nút về menu; giao diện hoàn chỉnh/menu thuộc T-009.
- Xác minh qua Coplay MCP trên Unity `6000.3.29f1`, scene `PrototypeArena`: đã chạy Play Mode và để một hiệp tự đếm hết 60 giây khi HP hai bên bằng nhau; kết quả thực tế là hòa với đồng hồ 00. Capture kiểm tra bố cục hiển thị hai gà, HP, đồng hồ, thông báo hòa và nút chơi lại.
- MCP `execute_code` trong Play Mode kiểm tra thêm: knockout người chơi → đối thủ thắng; knockout đối thủ → người chơi thắng; cả hai HP về 0 trước cùng lần `RoundManager.FixedUpdate` → hòa; hết giờ với HP người chơi cao hơn/thấp hơn/bằng nhau → người chơi thắng/đối thủ thắng/hòa. Kết quả trả về lần lượt `OpponentWin`, `PlayerWin`, `Draw`; `PlayerWin`, `OpponentWin`, `Draw`.
- Pause giữ thời gian ở 25 giây trong lần cập nhật khi đang Paused; sau Resume, lần cập nhật kế tiếp giảm thời gian. Đã gọi TogglePause hai chiều, kiểm tra nút Resume và nút Chơi lại; mỗi nút có một listener sau khi chuyển trạng thái. Chơi lại trả về Countdown/None, 60 giây, 100/100 HP, vị trí người chơi gốc (-2.60, 0.00), phase Idle và hướng ban đầu.
- Qua MCP, một coroutine chạy trong Play Mode gửi hai lần nhấn Esc từ bàn phím ảo vào Unity Input System. Lần đầu chuyển sang Paused, giữ đồng hồ ở 57,426 giây và dừng mô phỏng. Lần thứ hai tiếp tục ở Fighting và đồng hồ giảm còn 57,025 giây. Unity tự xử lý cả hai sự kiện ở các frame bình thường.
- Thử hòa qua hitbox: gắn tạm FighterCombat cho đối thủ trong Play Mode, đặt hai bên ở 8 HP và ra lệnh mổ đồng thời. Cả hai đang chạm đất. Hai đòn trúng trong cùng bước vật lý, hai bên về 0 HP và kết quả là Draw.
- Console qua MCP sau biên dịch và lượt chạy cuối trả về 0 lỗi/cảnh báo. Đã thoát Play Mode; hierarchy sau khi thoát chỉ còn GameObject `RoundManager`, HUD/EventSystem dựng runtime đã được Unity loại khỏi scene. Không thêm package hoặc chỉnh `ProjectSettings`.
- Hai phép thử bổ sung chạy bằng mã trong bộ nhớ qua MCP. Thiết bị bàn phím ảo, component đối thủ và giá trị `Application.runInBackground` được dọn hoặc phục hồi sau phép thử.
- Các file thử và ảnh chụp trong `Temp/T008` cùng bản sao phục hồi `Temp/restore/T008` được dọn sau xác minh.

## Combat T-007 (2026-12-03)

- Gà người chơi dùng J để mổ và K để đá. Mỗi bên bắt đầu ở 100 HP. Mổ trừ 8 HP và đá trừ 16 HP theo D-04. Mỗi đòn có pha chuẩn bị, hiệu lực và hồi đòn. Chỉ khi hitbox giao với collider của đối thủ trong pha hiệu lực thì đòn mới trừ HP. Gà bị trúng đổi màu trong trạng thái Hurt.
- Qua MCP, đã chạy Play Mode với tín hiệu bàn phím từ Input System. J đánh gần giảm HP từ 100 xuống 92, K đánh gần giảm từ 92 xuống 76. Đối thủ ở trong vùng đòn suốt pha hiệu lực và giữ phím cũng chỉ trừ HP một lần mỗi đòn. J và K ngoài tầm giữ nguyên 76 HP. Đã kiểm tra thêm J bị từ chối khi đang ở trên không và lần mổ mới sau khi tiếp đất giảm HP xuống 68.
- Phép thử dùng đối thủ đứng yên. Đã thoát Play Mode và dọn mã thử tạm. Tích hợp clip đòn đánh, phản ứng của bot và luật thắng thua là các việc tiếp theo.

## Điều khiển gà người chơi T-006 (2026-12-03)

- A/D đi trái/phải, W bật nhảy từ mặt đất, giữ S để hạ thân và thả S để đứng lại. Phần vật lý chạy theo bước mô phỏng và dùng collider sàn để xác định tiếp đất.
- Gà người chơi dùng trực tiếp hai ảnh đã bàn giao `Idle_00` và `CrouchHold_00`, với cùng điểm neo chân. Sprite quay về phía đối thủ. Gà đối thủ vẫn hiển thị hình tạm màu xanh. Việc nối bộ animation thuộc T-015 và T-016.
- Phép thử tạm trong Play Mode gửi sự kiện bàn phím qua Unity Input System. Trước triển khai, phép thử thất bại đúng ở bước A. Sau triển khai, đã kiểm tra A/D, thả phím để dừng, W để nhảy và tiếp đất, từ chối lần nhấn W trên không, S hạ collider và đổi dáng, thả S khôi phục dáng đứng, cùng va chạm cả hai vách. Ca kiểm tra vách phải tạm tắt vật lý đối thủ trong Play Mode để kiểm tra riêng va chạm với vách.
- Đã thoát Play Mode và dọn mã dùng để thử. Không có thay đổi nguồn sprite hoặc clip animation.

## Kết quả Play Mode và MCP (2026-12-03)

- Coplay MCP `10.3.0` kết nối qua HTTP cục bộ. Đã thực hiện `initialize`, đọc trạng thái Editor với scene `PrototypeArena` và đọc Console qua MCP. Truy vấn lỗi Console sau lượt kiểm tra trả về 0 mục.
- Game view hiển thị hai gà placeholder màu cam và xanh. Phép thử trong Play Mode xác nhận cả hai sprite có hình và nằm trong khung camera.
- Phép thử vật lý tạm thả cả hai gà từ độ cao 1,25 đơn vị. Cả hai tiếp xúc sàn. Sau khi đẩy gà cam sang trái và gà xanh sang phải ở 8 đơn vị/giây, cả hai tiếp xúc vách và dừng phía trong sân. Khoảng cách đo từ mép collider tới sàn và tới vách khi tiếp xúc là 0,015 đơn vị.
- Đã thoát Play Mode. Mã dùng để thử đã được dọn khỏi project. Lượt thử xác minh bố cục sân và va chạm cơ bản. Điều khiển và hành vi khi nhảy thuộc T-006.

## Kiểm tra giấy phép (2026-12-03)

- Unity Hub hiển thị giấy phép Personal kích hoạt ngày 2026-11-30. Editor `6000.3.29f1` mở từ Hub trên đúng project và log xác nhận đã đọc được quyền sử dụng. Cần đợi Editor hoàn tất tải để kiểm tra scene và Play Mode.
- Kiểm tra HTTP tại `127.0.0.1:8080/mcp` trong lúc Editor tải project chưa kết nối được.

## Sân thử và kiểm tra Unity/MCP (2026-12-02)

- Chủ dự án đã duyệt dùng tạm D-04 cho prototype. Giá trị được ghi tại `Docs/DECISIONS.md` để dùng khi triển khai điều khiển, combat và đồng hồ trận.
- `Assets/_Project/Scenes/PrototypeArena.unity` có camera trực giao, sàn, hai vách biên và hai gà placeholder khác màu quay vào nhau. Sàn và vách có Box Collider 2D. Hai gà có Rigidbody 2D, collider riêng và sprite con để sau này thay lớp hình ảnh.
- Đã kiểm tra tĩnh bằng Python/PyYAML: scene đọc được, ID và liên kết nội bộ hợp lệ, tham chiếu sprite khớp metadata, camera có cấu hình trực giao và hai nhân vật đặt trên mặt sàn. Phần điều khiển và luật trận thuộc các task sau.
- Đã thử mở project bằng Editor `6000.3.29f1` ở chế độ dòng lệnh và mở scene bằng Editor có giao diện. Cả hai báo `No valid Unity Editor license found`. Cần giấy phép hợp lệ để xác nhận Console, Game view và Play Mode.
- Codex hiện cấu hình Coplay MCP qua HTTP tại `127.0.0.1:8080/mcp`. Yêu cầu MCP `initialize` bị từ chối kết nối. Thử máy chủ stdio riêng cũng hết thời gian chờ. Log Editor từ lần chạy trước ghi wizard đã hoàn tất. Kết nối Codex tới Editor vẫn chưa xác minh.
- T-014 tiếp tục do thành viên B phụ trách song song.

## Cập nhật kiểm kê asset (2026-12-02)
- Trong workspace có asset mới chưa được Git theo dõi: `Assets/Resources/GaXam/`, `Assets/GaXamAnimations/` và hai script Editor `GaXamAnimationBuilder.cs`/`GaXamSpriteImporter.cs`; coi là tài sản người dùng bàn giao, không sửa/xóa/ghi đè nếu chưa được giao.
- Kiểm kê 23 nhóm animation: tất cả PNG đo được là 512×512 px và mỗi PNG hiện có `.meta`; số frame mỗi nhóm từ 1 đến 8. Có các clip `.anim` tương ứng trong `Assets/GaXamAnimations/`.
- Builder chỉ tạo clip khi đường dẫn clip chưa tồn tại và giữ clip cũ; cần thử nghiệm hành vi này trước khi dựa vào việc chạy lại builder để cập nhật animation.
- Importer đặt PPU 160 và pivot tùy chỉnh `(0.5, 48/512)` đồng nhất. Chưa xác nhận bằng mắt toàn bộ frame rằng chân/baseline khớp khi phát clip.
- Hai Animator Controller Player/Enemy đang có thuộc template; chưa tìm thấy tham chiếu tới clip Ga Xam trong lần tìm source hiện tại. Chưa kiểm tra trực tiếp Play Mode.
- Chưa kiểm tra nguồn và quyền sử dụng asset, cũng chưa xác nhận các nhóm một-frame/nhóm prototype có phải bản cuối hay không.
- Chưa thay đổi Scene, code gameplay, asset hoặc cấu hình trong lượt phân tích này. Kế hoạch chia việc và tiêu chí bàn giao nằm ở `Docs/TEAM_PLAN.md`.

## Đã kiểm chứng
- SRS PDF gốc đọc được, có 8 trang; bản gốc được lưu tại `Docs/Chien_Ke_SRS_v0.1.pdf`.
- `ProjectSettings/ProjectVersion.txt`: Unity `6000.3.29f1`, revision `96d2fe17529c`.
- `Packages/manifest.json` khai báo URP `17.3.0`, Input System `1.20.1`, 2D Feature `2.0.2`, Test Framework `1.6.0`, Cinemachine `3.1.5`, Timeline `1.8.13`, UGUI `2.0.0` và các package khác.
- Có `Assets/Scenes/SampleScene.unity` (~7,157,081 byte), nhiều thư mục/asset/template Platformer, scripts, tutorials, audio và character sample. Project không trống về asset; gameplay Chiến Kê chưa được xác nhận/triển khai.
- Git repository được khởi tạo trên nhánh `main`; remote `origin` trỏ tới `https://github.com/hieupt-ht/chickens-fight.git`. Đã xác minh commit khởi tạo `9a85901` có trên GitHub.
- PDF được trích xuất bằng thư viện `pypdf` có sẵn trong runtime Codex; không cài package.
- Tool inventory có image generation, web search, GitHub, PDF/document, plugin-management và Codex tools. Danh mục runtime không xác nhận quyền kết nối tài khoản/plugin cụ thể.

## Tooling Unity đã cài (2026-12-02)
- Codex Unity Agent Plugin `0.1.10-beta` đã cài toàn cục qua marketplace chính thức `Unity-Technologies/unity-agent-plugin`; plugin nằm trong `D:\CodexData\plugins\cache\unity-agent-plugin\unity\0.1.10-beta`.
- `uv`/`uvx` `0.13.12` đã cài qua WinGet; server `mcp-for-unity --help` chạy được và uvx đã tạo môi trường với 72 package Python.
- Đã thêm MCP for Unity `10.3.0` từ Coplay vào `Packages/manifest.json`, ghim tag `v10.3.0`; thêm server toàn cục Codex `unityMCP` dùng stdio và đường dẫn `C:\Users\HIEU\.local\bin\uvx.exe`.
- Unity Package Manager đã resolve MCP `10.3.0`: `Packages/packages-lock.json` ghi source Git/tag và commit hash, `Library/PackageCache/com.coplaydev.unity-mcp@da7b9ae4aeeb` đã xuất hiện. Chưa xác minh setup wizard hoặc Editor handshake do CUA không đọc được accessibility state của cửa sổ Unity.
- Cờ `rmcp_client` không được Codex CLI phiên bản này nhận; không giữ cấu hình HTTP thất bại, dùng phương án stdio được tài liệu MCP hỗ trợ.
- Unity skill sẽ hiển thị sau khi Codex nạp plugin (có thể cần mở session mới).
## Chưa kiểm chứng
- CUA không đọc được accessibility state của cửa sổ Unity/Hub; chưa xác nhận Console hoặc Play Mode.
- Chưa thao tác được package setup wizard qua UI và chưa xác nhận MCP handshake.
- Chưa rà soát toàn bộ scripts/sample để xác định khả năng tái sử dụng.
- Chưa xác nhận skill/plugin đã cài vào project. Skills đọc được từ cache Codex, không phải project dependency.

## Thay đổi trong phiên đầu
- Tạo tài liệu khởi tạo và bản Markdown SRS; sao chép PDF gốc.
- Không sửa code gameplay, Scene, manifest/package lock, ProjectSettings hoặc Unity metadata.
- Chưa chạy test/build; không có tuyên bố kiểm thử thành công.

## Việc kế tiếp
T-009 tiếp theo sẽ làm HUD và luồng menu tối thiểu. T-015 và T-016 tiếp tục theo luồng animation.
