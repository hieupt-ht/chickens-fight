# Kiến trúc phần mềm đề xuất

> Đây là kiến trúc đích cho MVP, không mô tả code đã tồn tại. Giữ module nhỏ và học được với người mới Unity/C#. Chưa triển khai trong phiên khởi tạo.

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

Chỉ áp dụng kiểm tra phù hợp từng lát; chưa có test nào chạy trong phiên này.
