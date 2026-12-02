# Chiến Kê — Đặc tả yêu cầu phần mềm (SRS)

**Phiên bản nguồn:** 0.1 — Dự thảo để thảo luận và triển khai MVP  
**Ngày lập ghi trong nguồn:** 30/11/2026  
**Tên dự án:** Chiến Kê (tên làm việc; Project: Chicken)  
**Nguồn:** [`Chien_Ke_SRS_v0.1.pdf`](Chien_Ke_SRS_v0.1.pdf), bản PDF gốc được giữ nguyên.

> Bản Markdown chuyển nội dung SRS nguồn. Giữ nguyên mã FR/NFR và phân biệt trạng thái xác nhận với đề xuất. Không biến giả định/thông số đề xuất thành yêu cầu đã phê duyệt.

## Tầm nhìn sản phẩm
Một game đối kháng 2D với hai gà trống có hình dáng chân thực, không nhân hóa, trong bối cảnh dân gian làng quê Việt Nam. Người chơi làm chủ di chuyển, bật nhảy, vỗ cánh, né thấp và phối hợp đòn đánh thông qua điều khiển thời gian thực.

| Thuộc tính | Thông tin |
|---|---|
| Phiên bản tài liệu | 0.1 — Dự thảo để thảo luận và triển khai MVP |
| Ngày lập | 30/11/2026 |
| Tên dự án | Chiến Kê (tên làm việc; Project: Chicken) |
| Nền tảng MVP | Windows PC, bàn phím, chơi ngoại tuyến |
| Công nghệ đề xuất | Unity 6 LTS, C#, Unity 2D, AI hỗ trợ phát triển |
| Đối tượng | Chủ dự án, lập trình viên, họa sĩ 2D, người kiểm thử |

Căn cứ trong nguồn: các trao đổi và hình tham chiếu trong Project Chicken. Chi tiết chưa được người dùng xác nhận là đề xuất kỹ thuật của bản dự thảo, không phải đặc tả đã phê duyệt.

## 01 — Giới thiệu và phạm vi

### 1.1 Mục đích và đối tượng
Tài liệu mô tả yêu cầu chức năng, chất lượng và tiêu chí nghiệm thu để nhóm thống nhất phạm vi, chia việc và xây prototype. Người chơi mục tiêu ban đầu là người thích game đối kháng nhanh, dễ tiếp cận; chưa xác định độ tuổi hay thị trường cụ thể.

### 1.2 Định hướng đã xác nhận và giả định
| Trạng thái | Nội dung |
|---|---|
| Đã xác nhận | Game đối kháng 1v1, 2D, Unity/C#; điều khiển hai gà trống; bay nhảy, đá, luồn né và phối hợp kỹ năng. |
| Đã xác nhận | Gà có giải phẫu và dáng tự nhiên như ngoài đời, không tạo dáng võ sĩ người; không khí dân gian làng quê. |
| Đề xuất v0.1 | Sân đình/sân đất Việt Nam, hai mẫu gà Điều và Ô (hoặc một rig đổi màu), PC, Player vs AI, một hiệp 60 giây. |
| Đề xuất v0.1 | Mô phỏng giả tưởng không máu me, không cá cược/giao dịch tiền thật. Không dùng ảnh tham chiếu làm tài sản thương mại nếu chưa có quyền. |

### 1.3 Phạm vi theo phiên bản
| Mốc | Phạm vi theo dự thảo |
|---|---|
| MVP / v0.1 | Một đấu trường, hai gà, trái/phải, bật nhảy có vỗ cánh, né thấp, mổ/đá; va chạm, máu, AI cơ bản, thời gian, kết quả, chơi lại. |
| v0.2 | Thể lực, đòn trên không mở rộng, combo nhiều bước, nhiều hiệp, hiệu ứng và cân bằng nâng cao. |
| v0.3+ | Hai người cùng máy; nhiều gà/sân; bot thích nghi; xem xét mobile/online sau khi gameplay ổn định. |
| Ngoài MVP | Đăng nhập, máy chủ, multiplayer online, cửa hàng, xếp hạng, cá cược, AI tạo sinh trong trận. |

### 1.4 Tác nhân và quy ước
Player điều khiển gà bên trái lúc bắt đầu. Bot điều khiển gà còn lại bằng logic C#. Developer/QA cấu hình, xây dựng và kiểm tra. Trong tài liệu, “phải” chỉ yêu cầu MVP; thông số gắn nhãn “đề xuất” là mốc để kiểm thử và điều chỉnh.

## 02 — Luồng chơi và chức năng

### 2.1 Luồng trải nghiệm chính
Menu chính → Bắt đầu trận → Khởi tạo hai gà và sân → Đếm ngược 3–2–1 → Đối kháng → Hết máu/hết giờ → Thắng/thua/hòa → Chơi lại hoặc về menu.

### 2.2 Danh mục yêu cầu chức năng
Tất cả mã FR dưới đây thuộc MVP.

| Mã | Yêu cầu | Tiêu chí nghiệm thu |
|---|---|---|
| FR-01 | Menu và khởi động trận | Có nút Chơi/Thoát; chọn Chơi tải đúng sân, hai gà ở hai vị trí đối diện. |
| FR-02 | Khởi tạo trận | Máu mỗi bên về 100 (đề xuất); đồng hồ 60 giây; không thể tấn công trước khi bắt đầu. |
| FR-03 | Giới hạn sân và camera | Hai gà luôn trong giới hạn; camera nhìn ngang, cả hai trong vùng hiển thị. |
| FR-04 | HUD trong trận | Hai thanh máu, tên gà, thời gian; cập nhật theo trạng thái; không có thanh thể lực v0.1. |
| FR-05 | Tạm dừng | Esc mở/tắt pause; đồng hồ, bot, vật lý và gameplay dừng; Resume tiếp tục đúng trạng thái. |
| FR-06 | Điều kiện kết thúc | HP một bên = 0 thì bên kia thắng; hết giờ so HP; bằng HP hoặc cả hai về 0 trong cùng bước thì hòa. |
| FR-07 | Màn hình kết quả | Hiện thắng/thua/hòa; ngừng lệnh đánh; có Chơi lại và Về menu. |
| FR-08 | Reset trận | Chơi lại reset HP, vị trí, hướng, đồng hồ, bot, hitbox, bộ đếm đòn và pause. |

### 2.3 Quy tắc trận đấu
Đồng hồ chỉ chạy ở Fighting; dừng ở Paused/Result. Xử lý mọi sát thương trong cùng bước mô phỏng trước khi xác định kết quả. Khi HP về 0, gà phát phản ứng kết thúc không máu me, không mô tả thương tích thực tế.

## 03 — Điều khiển và combat
Thông số và phím dưới đây là đề xuất triển khai, cần playtest trước khi chốt.

### 3.1 Bàn phím và hành động
| Phím | Hành động | Quy tắc MVP |
|---|---|---|
| A / D | Bước trái/phải | Di chuyển trục X; hướng nhìn tự cập nhật theo đối thủ khi không khóa trong đòn. |
| W | Bật nhảy, vỗ cánh | Chỉ bật từ mặt đất; vỗ cánh trong animation, không bay vô hạn. |
| S | Luồn né | Giữ để hạ thân; hurtbox thấp hơn; không miễn nhiễm mọi đòn. |
| J | Mổ nhanh | Chỉ trên mặt đất; dùng vùng hitbox quy định. |
| K | Đá bật | Trên đất hoặc khi nhảy theo dữ liệu đòn; không lặp vô hạn trên không. |
| Esc | Tạm dừng | Không nhận lệnh đánh khi pause. |

### 3.2 Yêu cầu chiến đấu
| Mã | Yêu cầu và tiêu chí nghiệm thu |
|---|---|
| FR-09 | Di chuyển, nhảy, tiếp đất, né thấp hoạt động đúng phím; không xuyên sàn/vượt biên. |
| FR-10 | Mỗi đòn có Startup / Active / Recovery. Chỉ Active có hitbox gây sát thương. |
| FR-11 | Hitbox chạm hurtbox hợp lệ thì trừ HP và phát phản ứng. Mỗi đòn tối đa một lần lên đối thủ; không tự đánh mình. |
| FR-12 | Đòn hụt không trừ HP. Né thấp tránh đòn cao nếu vùng va chạm không giao nhau. Trúng đòn thì khóa thao tác theo Hurt. |
| FR-13 | Chỉ chuyển đòn khi được phép; hết Recovery mới trở lại di chuyển/đánh, hoặc nối qua cửa sổ được cấu hình ở bản mở rộng. |

### 3.3 Thông số cân bằng khởi tạo (đề xuất)
| Đòn | HP trừ | Startup | Active | Recovery |
|---|---:|---:|---:|---:|
| Mổ | 8 | 0,12 s | 0,08 s | 0,22 s |
| Đá bật | 16 | 0,20 s | 0,10 s | 0,35 s |

HP tối đa 100. Đòn trên không tối đa 1 lần/nhịp nhảy (đề xuất). Thời gian khóa, lực đẩy lùi, cửa sổ combo lưu trong AttackData để tinh chỉnh sau prototype. Combo có hệ thống riêng ở v0.2; MVP chỉ cần chuỗi hành động hợp lệ.

## 04 — AI, đồ họa và âm thanh
Giữ bản sắc làng quê và chuyển động tự nhiên; không phụ thuộc dịch vụ AI khi chơi.

### 4.1 AI đối thủ (MVP)
| Mã | Yêu cầu và tiêu chí nghiệm thu |
|---|---|
| FR-14 | Bot dùng cùng di chuyển, sát thương và giới hạn hành động với Player. Không tăng HP bí mật, bỏ qua Recovery hay có đòn riêng không báo trước. |
| FR-15 | Bot đọc khoảng cách, vị trí và trạng thái hai gà; chọn tiến/lùi/chờ/nhảy/né/đánh qua FSM. |
| FR-16 | Có độ trễ phản ứng cấu hình được, ví dụ 0,25–0,45 s; không đọc input chưa thực hiện. Dừng khi pause/kết thúc và reset khi chơi lại. |

Định hướng: bot C# theo luật trạng thái; có thể bổ sung Utility AI, thống kê lối chơi và ML-Agents sau MVP. AI tạo sinh hỗ trợ người làm game; bản chơi không cần API/Internet.

### 4.2 Yêu cầu hình ảnh và animation
| Mã | Yêu cầu và tiêu chí nghiệm thu |
|---|---|
| FR-17 | Gà giữ đặc trưng tự nhiên: mào, mỏ, cổ, cánh, chân, đuôi. Không tay người, quần áo, giáp, dáng boxer. Hai màu lông dễ phân biệt. |
| FR-18 | Sân đất/đình, tre, rơm rạ, cây, cờ hội giản dị; màu nâu đất, đỏ son, xanh tre. Không cá cược, máu me, phép thuật. |
| FR-19 | Tối thiểu Idle, Walk, Jump/Fall, Crouch, Peck, Kick, Hurt, Defeat; chuyển trạng thái đúng và khớp hitbox. Cánh giữ thăng bằng, không như tay người. |
| FR-20 | HUD dễ đọc, có thể mang nền gỗ/tre/giấy cũ. Bụi/lông/rung nhẹ không che vùng giao tranh. |
| FR-21 | Âm thanh di chuyển, vỗ cánh, va chạm và nền mộc mạc; menu chỉnh/tắt âm lượng. Asset có quyền sử dụng phù hợp. |

### 4.3 Pipeline tài nguyên đề xuất
Concept AI → duyệt hình dáng → chỉnh layer trong Krita → rig Unity 2D Animation → bổ sung frame-by-frame nếu cần → import, đặt pivot, kiểm tra animation/hitbox. Tách nền thành lớp, không gộp nhân vật vào background.

## 05 — Kiến trúc và dữ liệu
Thiết kế triển khai đề xuất, không phải hệ thống đã lập trình.

### 5.1 Kiến trúc module
| Module | Trách nhiệm / thành phần gợi ý |
|---|---|
| Input | Unity Input System; PlayerInputController/BotController phát lệnh, không sửa HP trực tiếp. |
| Fighter | FighterController quản lý state; FighterMovement xử lý Rigidbody2D, grounded, biên sân; FighterHealth quản lý HP. |
| Combat | FighterCombat đọc AttackData, điều khiển cửa sổ; Hitbox/Hurtbox va chạm; attack ID ngăn trùng damage. |
| Match | RoundManager: Ready/Fighting/Paused/Result; đồng hồ, thắng/hòa, reset, đổi Scene. |
| Presentation | Animator, SpriteRenderer, HUDController, AudioManager nhận sự kiện; không quyết định sát thương. |
| Configuration | ScriptableObject cho fighter/đòn; cài đặt audio lưu cục bộ; versioning bằng Git. |

### 5.2 Luồng dữ liệu trong một hành động
Input Player/Bot → kiểm tra state → FighterMovement hoặc FighterCombat → vật lý/va chạm → FighterHealth và RoundManager → Animator/HUD/audio. Update nhận input; FixedUpdate xử lý vật lý. Dữ liệu đòn quyết định timing, không phụ thuộc tốc độ khung hình hiển thị.

### 5.3 Dữ liệu chính
| Dữ liệu | Trường gợi ý và ràng buộc |
|---|---|
| FighterData | id, displayName, maxHP, moveSpeed, jumpForce, prefab; maxHP > 0; id duy nhất. |
| AttackData | id, damage, startup, active, recovery, hitboxOffset, hitboxSize, hitstun, knockback, allowedStates; thời gian không âm, damage ≥ 0. |
| FighterState | Idle, Move, Jump, Fall, Crouch, Attack, Hurt, Defeat; hướng ±1; 0 ≤ HP ≤ maxHP. |
| MatchState | status, remainingTime, playerHP, botHP, result; đồng hồ không âm. |
| LocalSettings | masterVolume, musicVolume, sfxVolume; giá trị 0–1; không chứa API key. |

Scene tối thiểu theo SRS: MainMenu và Arena. Fighter prefab dùng cho cả hai gà; collision layer Ground, FighterBody, Hurtbox, Hitbox; loại trừ va chạm tự thân. Không backend/database mạng trong MVP.

## 06 — Chất lượng và nghiệm thu
Các ngưỡng là mục tiêu đề xuất, chưa có số đo/kết quả chạy thử.

### 6.1 Yêu cầu phi chức năng
| Mã | Yêu cầu | Cách xác minh |
|---|---|---|
| NFR-01 | Mục tiêu 60 FPS ở 1920×1080 trên máy chuẩn; cấu hình máy sẽ chốt trước test. | Build Release, đo FPS trong 5 phút chơi đại diện. |
| NFR-02 | Input hợp lệ bắt đầu ở bước mô phỏng kế tiếp; damage vẫn tuân startup. | Log lệnh/tick; thử tại 30/60 FPS. |
| NFR-03 | Chạy offline, không yêu cầu tài khoản/API key. | Ngắt mạng, hoàn thành trận và chơi lại. |
| NFR-04 | Ổn định qua 10 trận; không crash, khóa vĩnh viễn, mất input. | Test thủ công và xem log build. |
| NFR-05 | UI rõ ở 1280×720 và 1920×1080; tiếng Việt đúng dấu. | Kiểm tra HUD, menu, kết quả. |
| NFR-06 | Code module rõ, tune thông số không sửa logic; asset có nguồn/giấy phép. | Review repo, Inspector, bảng asset. |

### 6.2 Kịch bản nghiệm thu trọng yếu
| Test | Liên kết | Kết quả mong đợi |
|---|---|---|
| T-01 | FR-01–04 | Bắt đầu đúng vị trí/HP/thời gian; camera/HUD đúng. |
| T-02 | FR-09 | Đi, nhảy, luồn, tiếp đất và biên đúng. |
| T-03 | FR-10–13 | Đòn trúng ở Active; không đánh trùng; hụt không damage; né cao hoạt động. |
| T-04 | FR-05–08 | Pause/resume, hết HP/giờ, hòa và chơi lại đúng. |
| T-05 | FR-14–16 | Bot hợp lệ, không vượt luật; pause/reset đồng bộ. |
| T-06 | FR-17–21 | Gà, animation, âm thanh, UI nhất quán; asset hợp lệ. |
| T-07 | NFR-01–06 | Build Windows đạt kiểm tra hiệu năng, offline, ổn định, UI và bảo trì. |

Hoàn thành MVP khi mọi FR/NFR được nghiệm thu hoặc có ngoại lệ được nhóm chấp thuận bằng văn bản; không còn lỗi chặn hoàn thành trận.

## 07 — Kế hoạch, rủi ro và quyết định mở
### 7.1 Các mốc triển khai
| Mốc | Nội dung | Tiêu chí ra mốc |
|---|---|---|
| M1 — Nền tảng | Cài Unity/Git, tạo Scene, học GameObject/Component, C# và Input System. | Project chạy; hai hình khối di chuyển. |
| M2 — Prototype | Physics2D, nhảy, né, hitbox/hurtbox, HP, đồng hồ, thắng thua. | Trận hình khối chơi được; luật đúng. |
| M3 — AI & giao diện | Bot FSM, menu, pause, reset, HUD. | Chơi với bot từ menu đến kết quả. |
| M4 — Art & audio | Gà Điều/Ô, sân làng, rig/animation, hiệu ứng, âm thanh. | Thay placeholder, giữ combat. |
| M5 — Build & QA | Playtest, cân bằng, sửa lỗi, build Windows, kiểm tra FR/NFR. | Demo offline đạt nghiệm thu. |

### 7.2 Rủi ro chính
| Rủi ro | Biện pháp |
|---|---|
| Animation gà khó chân thực | Prototype trước; tham khảo dáng tự nhiên; thử rig nhỏ, frame-by-frame khi cần. |
| AI ảnh thiếu nhất quán | Duyệt character sheet; chỉnh layer/pivot/màu; quản lý phiên bản asset. |
| Combat mất cân bằng | Giữ 2 đòn MVP, dùng AttackData; test né, đòn hụt, phản ứng. |
| Phạm vi vượt khả năng | Không online, nhiều nhân vật, ML trong MVP; chỉ thêm khi gameplay ổn định. |
| Quyền tài nguyên | Ghi nguồn, giấy phép, quyền thương mại; thay ảnh tham chiếu không rõ nguồn. |

### 7.3 Quyết định cần chủ dự án duyệt
D-01: tên chính thức; D-02: vùng quê (Bắc/Trung/Nam) và mức bán hiện thực; D-03: sân đình hay sân nhà; D-04: luật 60 giây, HP và bộ phím; D-05: máy thử; D-06: animation, ngân sách asset và lịch; D-07: ưu tiên combo, thể lực, nhiều hiệp sau MVP.

Trạng thái nguồn: chưa có prototype, asset hoàn chỉnh, số liệu hiệu năng hay nghiệm thu. SRS v0.1 là cơ sở thống nhất yêu cầu và phân công; cập nhật sau quyết định thiết kế/playtest.
