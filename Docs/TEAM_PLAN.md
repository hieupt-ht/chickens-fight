# Kế hoạch triển khai cho hai thành viên

**Cập nhật:** 2026-12-02  
**Trạng thái:** Kế hoạch phân công. Xem `Docs/PROGRESS.md` để biết kết quả triển khai và kiểm tra.

## Mục tiêu gần nhất

Tạo vertical slice MVP có thể chơi và kiểm chứng: một gà do người chơi điều khiển đấu với bot trong một sân đơn giản; di chuyển, nhảy/né thấp, mổ/đá, HP và kết quả trận hoạt động; asset gà được nối vào animation sau khi kiểm tra. Các thông số được SRS gắn nhãn đề xuất vẫn cần chủ dự án duyệt ở `Docs/DECISIONS.md`.

## Phân vai

| Người phụ trách | Phạm vi chính | Quyền sở hữu file dự kiến |
|---|---|---|
| A — Chủ dự án | Chốt yêu cầu/gameplay; kiểm tra Unity Editor; gameplay, scene prototype, tích hợp trận; duyệt kết quả và ưu tiên. | `Assets/_Project/Scripts/**`, `Assets/_Project/Scenes/PrototypeArena.unity` và `.meta`, `Docs/DECISIONS.md`. Không sửa thư mục sprite/animation của B khi chưa phối hợp. |
| B — Thành viên sẵn sàng | Kiểm kê asset đã bàn giao; kiểm tra pivot, frame, loop và clip; dựng lớp trình bày gà sau khi thống nhất hợp đồng animation. | Báo cáo kiểm kê trong tài liệu; sau khi được giao triển khai thì sở hữu controller/prefab trình bày trong `Assets/_Project/Art/GaXam/**` và `.meta`. Không sửa scene gameplay hoặc script gameplay của A. |
| Thành viên thứ ba | Chưa tính vào đường găng khi chưa sẵn sàng; có thể nhận QA, audio hoặc nội dung sau. | Chưa phân công. |

Codex hỗ trợ cả hai: giải thích Unity/C#, rà yêu cầu, triển khai lát nhỏ theo task được chủ dự án giao, review và ghi bằng chứng kiểm thử. Phân vai trên không giả định B đã có kinh nghiệm Unity; phần kiểm kê có thể bắt đầu bằng checklist và hỗ trợ từng bước.

## Làm song song và tránh xung đột

- Hai người có thể làm song song ở giai đoạn đầu nếu B chỉ kiểm kê sprite/clip và ghi nhận vấn đề, còn A đọc SRS/chốt đầu vào; không cùng sửa một file.
- Không mở cùng một Unity project trong hai Unity Editor hoặc cùng sửa Scene/prefab/asset ở hai máy. Nếu chỉ có một workspace/Editor, đặt lịch bàn giao theo lượt: người đang sở hữu Unity đóng Editor hoặc báo trạng thái trước khi người kia thao tác.
- Sau giai đoạn khảo sát, A sở hữu Scene gameplay và script; B sở hữu asset trình bày gà. Thống nhất tham số Animator và điểm gắn animation bằng một hợp đồng ngắn trước khi tích hợp.
- Kiểm tra trạng thái Git trước khi tạo worktree/nhánh hoặc chia sẻ thay đổi. Phối hợp phần asset của mỗi người trước khi commit/push.
- Giữ nguyên các file mới do người dùng bàn giao (`Assets/Resources/GaXam/**`, `Assets/GaXamAnimations/**`, `Assets/Editor/GaXam*` và `.meta`) khi chưa có task cụ thể cho phép sửa.

## Thứ tự công việc và tiêu chí bàn giao

### P0 — Khóa đầu vào và xác minh công cụ

1. **A: rà SRS và chốt thông số MVP** — trả lời/ghi rõ các mục D-01…D-07 hoặc đánh dấu hoãn; ưu tiên D-04 (điều khiển, HP, thời gian, damage/timing).  
   **Xong khi:** `Docs/DECISIONS.md` phân biệt rõ quyết định đã duyệt với mục còn mở; không suy diễn đề xuất SRS thành yêu cầu.
2. **A: xác minh Unity project/Editor/MCP** — mở đúng Unity `6000.3.29f1`, xem Console và xác minh Coplay MCP handshake theo khả năng.  
   **Xong khi:** ghi lại kết quả thực tế/lỗi cụ thể trong `Docs/PROGRESS.md`; không đổi package/setting nếu chưa được giao.
3. **B: kiểm kê asset gà và quyền sử dụng** — đối chiếu 23 nhóm frame/clip, ghi số frame, clip loop/non-loop, nhóm prototype, lỗi thiếu hoặc lệch; hỏi nguồn và phạm vi quyền sử dụng asset. Kiểm tra bằng mắt baseline/chân, kích thước tương đối, hướng nhìn và chuyển động của các frame; ảnh đầu tiên/đơn lẻ chưa đủ để kết luận cả clip đúng.
   **Xong khi:** có bảng asset/thiếu sót và các câu hỏi cụ thể cho người cung cấp; chưa sửa/xóa/ghi đè asset bàn giao.

### P1 — Prototype điều khiển và lớp hình ảnh

4. **A: tạo scene graybox riêng và fighter tạm** — chỉ sau khi đã được giao triển khai; không thay đổi `SampleScene` hiện hữu.  
   **Xong khi:** hai fighter đứng trên sàn, camera thấy toàn sân, có ranh giới để thử trận; tài liệu ghi rõ cách chạy scene.
5. **A: di chuyển và trạng thái nền** — đi ngang, nhảy/vỗ cánh theo yêu cầu được chốt, tiếp đất, crouch/luồn né và giới hạn arena.  
   **Xong khi:** mỗi hành vi kiểm tra riêng trong Play Mode; không xuyên sàn/thoát khỏi biên trong ca thử thông thường.
6. **B: pipeline trình bày gà** — trước hết kiểm tra importer/builder hiện có và tạo preview cô lập; sau thống nhất hợp đồng Animator, tạo/hoàn thiện Animator Controller và prefab hình ảnh riêng.  
   **Xong khi:** các trạng thái được chốt phát đúng clip, loop hợp lý, chân/baseline không trượt quá mức; không đụng scene graybox của A.

### P2 — Combat và trận đấu

7. **A: combat cơ bản** — mổ/đá, trạng thái startup-active-recovery, hurtbox/hitbox, một lần trúng mỗi đòn, sát thương, né thấp và Hurt lock theo yêu cầu đã duyệt.  
   **Xong khi:** kiểm tra được trúng, hụt, né, giới hạn một hit và hồi phục; chưa cân bằng nếu thông số chưa được duyệt.
8. **A: round và HUD tối thiểu** — trạng thái bắt đầu/đang đấu/tạm dừng/kết quả, HP, đồng hồ và kết thúc/reset theo SRS.  
   **Xong khi:** cả điều kiện hết giờ và hết HP được kiểm tra; hành vi hòa theo quyết định chủ dự án.
9. **B: nối trình bày vào sự kiện gameplay** — phối hợp qua hợp đồng đã chốt; animation phản ánh idle/move/jump/crouch/attack/hurt/defeat, không tự quyết định luật hit.  
   **Xong khi:** mỗi sự kiện gameplay đổi animation đúng; vị trí hit vẫn do logic gameplay kiểm soát.

### P3 — Bot, hoàn thiện và phát hành MVP

10. **A: bot FSM** — quyết định di chuyển/phòng thủ/tấn công qua cùng lệnh và luật fighter như người chơi.  
    **Xong khi:** bot có thể hoàn thành trận, bị pause/reset đúng và không gọi trực tiếp bỏ qua luật sát thương.
11. **B: polish art/audio được bàn giao** — chỉ dùng asset có quyền sử dụng xác nhận; hiệu ứng và âm thanh theo scope đã duyệt.  
    **Xong khi:** không thiếu asset bắt buộc, âm lượng/loop được rà, giấy phép/nguồn được ghi.
12. **A + B: QA, tối ưu, build Windows offline** — dùng checklist FR/NFR từ SRS, ghi cấu hình máy và lỗi còn lại.  
    **Xong khi:** build mở được ngoại tuyến trên cấu hình mục tiêu, có biên bản kết quả; không tuyên bố đạt tiêu chí chưa chạy.

## Điều kiện bắt đầu code gameplay

- Chủ dự án giao từng lát gameplay và xác nhận phạm vi trước khi triển khai.
- Ít nhất điều khiển và nguyên tắc trận MVP trong D-04 được xác nhận hoặc người phụ trách ghi rõ thông số tạm để prototype không bị hiểu nhầm là yêu cầu chốt.
- A có thể dựng và kiểm tra sân bằng placeholder trong khi B kiểm kê asset. Kết quả kiểm kê dùng để chọn clip khi hai người tích hợp animation.
- Mỗi task được ghi trong `Docs/TASKS.md` với người phụ trách, file sở hữu và bước xác minh.
