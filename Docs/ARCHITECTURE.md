# Kiến trúc phần mềm đề xuất

> Phần trên mô tả kiến trúc đề xuất cho MVP. T-005–T-008 hiện đã triển khai một lát prototype trong `PrototypeArena`; phần dưới ghi chú khác biệt hiện có để tránh nhầm thiết kế đích với code.

## Nguyên tắc
- Tách luật trận đấu khỏi trình bày/animation; logic gameplay quyết định HP và kết quả.
- Player và Bot phát cùng dạng lệnh; controller fighter kiểm tra trạng thái hợp lệ.
- Bắt đầu với một prefab Fighter có component rõ ràng, không dựng framework tổng quát.
- Thông số đòn/fighter có thể cấu hình qua ScriptableObject khi prototype đầu tiên cho thấy cần thiết.
- Dùng Physics2D cho mặt đất/hitbox/hurtbox; xử lý kết quả theo tick để tránh race khi cả hai cùng về 0 HP.
- Không thêm backend, multiplayer hoặc dịch vụ runtime cho MVP offline.

## Sơ đồ module
```text
PlayerInputController ─┐
                       ├─> FighterCommand -> FighterController
BotController ─────────┘                       ├─ FighterMovement (Rigidbody2D)
                                               ├─ FighterCombat (AttackData)
                                               └─ FighterHealth
                                                      │ combat events
                                                      v
                                               RoundManager
                                           (Ready/Fighting/Paused/Result)
                                                      │ events/state
                                ┌─────────────────────┼────────────────────┐
                                v                     v                    v
                           HUDController          Animator            Audio
```

## Trách nhiệm
| Thành phần | Trách nhiệm |
|---|---|
| `PlayerInputController` | Đọc Input System và phát lệnh di chuyển/nhảy/né/đòn; không sửa HP. |
| `BotController` | Đọc trạng thái quan sát được, FSM chọn lệnh; có độ trễ cấu hình, tuân cùng luật. |
| `FighterController` | Điều phối trạng thái fighter và chặn lệnh không hợp lệ. |
| `FighterMovement` | Vận tốc, tiếp đất, nhảy, biên arena và hướng quay. |
| `FighterCombat` | Startup/Active/Recovery, hitbox, giới hạn một lần trúng mỗi đòn. |
| `FighterHealth` | HP tối đa/hiện tại và thông báo sát thương/defeat. |
| `RoundManager` | Trạng thái trận, đồng hồ, kết quả, reset; gom sát thương của tick trước khi kết luận. |
| `HUDController` | Hiển thị HP, thời gian, kết quả; không chứa luật combat. |
| `FighterData`, `AttackData` | Dữ liệu cấu hình; chỉ tạo khi cần chỉnh trong Inspector. |

## Luồng mô phỏng
1. `Update`: nhận input và lấy quyết định bot.
2. Controller kiểm tra lệnh theo FighterState và MatchState.
3. `FixedUpdate`: cập nhật vật lý và thời gian combat theo timestep.
4. Hitbox chỉ bật trong Active; gửi sự kiện cho combat/health.
5. RoundManager gom sát thương tick hiện tại rồi xác định kết quả.
6. Presentation lắng nghe state/event để cập nhật animation, HUD và âm thanh.

## Scene và cấu trúc asset đề xuất
- Scene mục tiêu theo SRS: `MainMenu`, `Arena` (chưa tồn tại/được xác nhận trong khảo sát).
- Prefab mục tiêu: `Fighter` dùng chung cho người chơi và bot.
- Folder gợi ý khi gameplay bắt đầu: `Assets/_Project/Scripts/{Core,Fighter,Combat,AI,UI}`, `Prefabs`, `Scenes`, `Data`, `Art`, `Audio`. Đây là đề xuất; lập kế hoạch xử lý asset template trước, không đổi/xóa mẫu tự động.
- Collision layers gợi ý SRS: `Ground`, `FighterBody`, `Hurtbox`, `Hitbox`; xác minh ma trận bằng prototype.

## Kiểm tra theo lớp
- Unit/EditMode: quy tắc state, damage, thắng/hòa nếu tách được khỏi physics.
- PlayMode: di chuyển, grounded, hitbox, pause/reset và HUD.
- Manual build: điều khiển, trận hoàn chỉnh, offline, độ phân giải theo NFR.

Cách kiểm tra được chọn theo từng lát; kết quả chạy thực tế được ghi trong `Docs/PROGRESS.md`.

## Hiện thực prototype T-008
- `RoundManager` dùng các state Countdown/Fighting/Paused/Result; tìm fighter người chơi qua `PlayerInputController` và fighter còn lại qua `FighterHealth`.
- Kết quả HP được đánh giá ở `FixedUpdate` sau hai `FighterCombat`; đồng hồ/countdown và phím Esc được xử lý ở `Update`.
- HUD uGUI và EventSystem được dựng runtime từ `RoundManager`, vì vậy không lưu Canvas vào Scene. Đây là UI thử nghiệm; T-009 sẽ thay nó bằng cấu trúc HUD/menu phù hợp thiết kế.
- D-04 vẫn là bộ thông số tạm; countdown mặc định 3 giây là lựa chọn prototype, chưa phải thông số yêu cầu đã duyệt.
