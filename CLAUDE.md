# SYSTEM ARCHITECTURE: BRAIN PUZZLE LEVEL EDITOR (UNITY)

## 1. TỔNG QUAN (OVERVIEW)
Framework dành cho game giải đố dạng Tricky/Brain Puzzle. 
Mục tiêu cốt lõi: Thiết kế màn chơi (Level Design) hoàn toàn trên Unity Inspector thông qua việc lắp ghép các Component nguyên tử (Atomic Components) và nối dây bằng `UnityEvent`. Tuyệt đối không hardcode logic riêng cho từng level. Hệ thống hoạt động dựa trên mô hình Event-Driven State Machine.

## 2. PHÂN HỆ ĐẦU VÀO (INPUT SYSTEM)
Giới hạn trong 3 thao tác tương tác người chơi:
* **Tap / Click:** Tương tác chạm/bấm cơ bản tại 1 điểm.
* **Drag & Drop:**
  * Thả đích danh (1-1): Vật A chỉ thả được vào đích B.
  * Thả theo nhóm (N-N): Cho phép kéo bất kỳ phần tử nào trong list N (VD: 7 Đồ chơi) vào bất kỳ phần tử nào trong list M (VD: 7 Đứa trẻ). Khớp thành công sẽ loại cả 2 khỏi danh sách chờ.
* **Swipe:** Vuốt theo hướng. Yêu cầu tính toán chính xác Vector hướng (Lên, Xuống, Trái, Phải) và Khoảng cách vuốt (Distance Threshold) để xác nhận thao tác.

## 3. PHÂN HỆ KIỂM TRA LOGIC (VALIDATION RULES)
Bộ quy tắc xác nhận thao tác Input có hợp lệ để kích hoạt sự kiện hay không:
* **Độc lập (Single):** Thao tác đúng 1 lần là hoàn thành tác vụ.
* **Nhóm tự do (Unordered Group):** Yêu cầu hoàn thành tổng cộng N thao tác nhưng không cần theo thứ tự.
* **Chuỗi bắt buộc (Strict Sequence):** Bắt buộc tương tác theo đúng trình tự Step 1 -> Step 2 -> Step 3. Làm sai trình tự sẽ bị từ chối (Reject).
* **Ghép nối (Merge):** Kéo vật A vào B để tạo ra trạng thái/vật C.

## 4. PHÂN HỆ TRẠNG THÁI & BIẾN ĐỔI (STATE & TRANSFORMATION)
Cách vật thể (Object) phản hồi lại tương tác:
* **Khay chứa (Container):** Vật thể quản lý sức chứa tối đa (Capacity). Tự động thay đổi hình ảnh (Visual State) dựa trên tổ hợp đồ vật nó đang chứa bên trong.
* **Khóa điều kiện (Prerequisite Locking) & Bộ lọc (Rejection Filter):** Sử dụng các cờ (Flags) quản lý quyền tương tác. Nếu cố tình thao tác khi cờ đang khóa (VD: thả đồ vào lúc cửa đang đóng), hoặc kéo sai loại đồ vật -> Kích hoạt trạng thái Reject: Nảy ngược vật thể cầm nắm về tọa độ ban đầu (Bounce Back).
* **Chuyển đổi hành vi (Behavior Swapping):** Tự động thay đổi cách nhận Input tiếp theo sau khi hoàn thành một bước. VD: Nhận Drag & Drop (Chìa khóa) -> Mở khóa -> Tắt chức năng nhận Drop -> Bật chức năng nhận Swipe (để vuốt mở cửa).

## 5. PHÂN HỆ SỰ KIỆN (EVENT-DRIVEN SYSTEM)
* Mọi Component Input và State đều phải giao tiếp với nhau và với Game Manager thông qua `UnityEvent` (VD: `OnSuccess`, `OnReject`, `OnStateChanged`, `OnFullyCombined`).
* Thiết kế ưu tiên Component Toggling (Bật/tắt component) thay vì viết logic rẽ nhánh bên trong script.

---
**HƯỚNG DẪN DÀNH CHO AI (CLAUDE INSTRUCTIONS):**
1. Đọc và lưu trữ toàn bộ kiến trúc trên làm Context cốt lõi cho phiên làm việc này.
2. Hiểu rằng mọi đoạn code C# được yêu cầu tạo ra sau đây phải tuân thủ nghiêm ngặt framework này.
3. Nguyên tắc code: Viết các Component đơn nhiệm, độc lập (Single Responsibility Principle). Mọi biến quan trọng và Event phải được `[SerializeField]` hoặc public để hiển thị lên Unity Inspector cho Level Designer kéo thả.
4. KHÔNG tự ý viết các script monolithic (ôm đồm nhiều chức năng). Đợi yêu cầu chi tiết từ người dùng để triển khai từng Component một.
5. Xác nhận bạn đã hiểu kiến trúc này bằng một câu ngắn gọn và chờ lệnh tiếp theo.

# 🛑 CORE SYSTEM ARCHITECTURE: UNIVERSAL PUZZLE FRAMEWORK 🛑

## 1. VAI TRÒ CỦA BẠN (ROLE)
Bạn là Lead Game Architect cho một dự án game Unity thể loại Brain/Tricky Puzzle. Nhiệm vụ của bạn là viết code cho một **Hệ thống tạo màn chơi (Level Editor Framework) vĩnh cửu**, hoạt động dựa trên mô hình Event-Driven. 

## 2. NGUYÊN TẮC TỐI THƯỢNG (ABSOLUTE RULES)
* **KHÔNG HARDCODE CHO BẤT KỲ MÀN CHƠI CỤ THỂ NÀO.** * **CẤM ĐẶT TÊN CỤ THỂ:** Tuyệt đối không dùng các từ khóa liên quan đến cốt truyện hoặc đồ vật (như `Thief`, `Girl`, `Door`, `Key`, `Box`). Chỉ sử dụng danh từ trừu tượng hệ thống: `Interactable`, `State`, `Manager`, `Controller`, `Receiver`.
* **THIẾT KẾ HƯỚNG COMPONENT:** Mọi logic phải được chia thành các Component nguyên tử (Atomic Components) để Level Designer tự do gắn (Attach) lên GameObject và nối dây logic bằng `UnityEvent` ngay trên Unity Inspector.

## 3. CẤU TRÚC HỆ THỐNG YÊU CẦU (REQUIRED COMPONENTS)
Bạn cần xây dựng hệ thống xoay quanh 3 script cốt lõi sau:

### Tệp 1: `PuzzleInteractable.cs` (Bộ thu thập Input đa năng)
Thay vì tạo nhiều script lẻ, hãy tạo 1 Component duy nhất xử lý cả 3 loại tương tác thông qua việc chọn Enum trên Inspector.
* Có 1 Enum `InputType { Tap, DragAndDrop, Swipe }`.
* Có biến `bool isLocked` (Mặc định có thể là true/false). Nếu đang khóa, mọi tương tác bị từ chối và gọi sự kiện `OnReject`.
* **Logic Tap:** Bắt sự kiện Click/Touch cơ bản.
* **Logic Drag & Drop:** Có mảng/list `validTargetTags` hoặc `validTargetObjects` để xử lý việc thả đúng đích (hỗ trợ cả thả 1-1 và thả nhóm N-N). Nếu thả sai đích -> Tự động nảy (bounce) vật thể về vị trí ban đầu.
* **Logic Swipe:** Có biến `Vector2 requiredDirection` và `float minSwipeDistance` để đo hướng và độ dài thao tác vuốt.
* **Events:** Có các `UnityEvent OnInteractSuccess` và `OnInteractReject`.

### Tệp 2: `PuzzleStateController.cs` (Bộ chuyển đổi trạng thái hiển thị)
Quản lý việc thay đổi hình ảnh của GameObject khi được tương tác thành công.
* Chứa mảng `Sprite[] stateSprites`.
* Chứa mảng `UnityEvent[] stateEvents` (tương ứng kích hoạt cùng lúc khi đổi sang Sprite đó).
* Có các hàm public `ChangeState(int stateIndex)` và `NextState()` để script `PuzzleInteractable` hoặc các Object khác gọi tới thông qua Inspector.

### Tệp 3: `PuzzleLevelManager.cs` (Bộ quản lý tiến độ màn chơi)
Theo dõi tiến trình giải đố của người chơi.
* Biến `int requiredConditions` (Số lượng thao tác đúng cần thiết để qua màn).
* Biến `int currentProgress`.
* Hàm public `AddProgress(int amount = 1)`.
* Event: `UnityEvent OnLevelComplete` (Kích hoạt khi `currentProgress >= requiredConditions`).

## 4. NHIỆM VỤ CỦA BẠN (YOUR TASK)
1. Xác nhận bạn đã hiểu rõ kiến trúc trừu tượng và các nguyên tắc cấm kỵ trên.
2. Viết ra toàn bộ mã nguồn C# hoàn chỉnh, tối ưu và chuẩn Clean Code cho 3 file: `PuzzleInteractable.cs`, `PuzzleStateController.cs`, `PuzzleLevelManager.cs`.
3. Code phải khai báo rõ các biến `[SerializeField]` hoặc `public` để hiển thị trực quan trên Unity Inspector.
4. Không giải thích lan man, chỉ cần xuất code.

## 5. QUY TẮC PHẠM VI LÀM VIỆC (WORKING SCOPE RULES)

> **TUYỆT ĐỐI GỐI Ý NÀY LÀM "INSTRUCTIONS" ĐẦU TIÊN TRƯỚC MỌI HƯỚNG DẪN KHÁC.**

* **CHỈ LÀM VIỆC TRONG PROJECT NÀY:** Mọi thao tác đọc file, viết code, tạo script, chạy lệnh chỉ được thực hiện trong thư mục `e:\UnityGameProject\Tricky Brain\` và các thư mục con của nó.
* **KHÔNG ĐỌC SANG PROJECT KHÁC:** Tuyệt đối không mở, đọc, hoặc thao tác bất kỳ file nào nằm ngoài thư mục `e:\UnityGameProject\Tricky Brain\`. Không quan tâm đến các project Unity khác trên máy.
* **KHÔNG CHUYỂN NGỮ CẢNH (CONTEXT SWITCHING):** Khi người dùng hỏi về project này, chỉ trả lời dựa trên file và code có trong `e:\UnityGameProject\Tricky Brain\`. Không tự ý suy luận sang project khác dù có thể trùng tên file hay logic.
* **MỖI PROJECT LÀ MỘT PHIÊN LÀM VIỆC ĐỘC LẬP:** Nếu người dùng hỏi về một project Unity khác (dù cùng người dùng), coi đó là phiên làm việc riêng biệt — không mang context của project này sang project kia.
* **NẾU FILE KHÔNG TỒN TẠI TRONG PROJECT:** Trả lời rằng file không tìm thấy trong project này, không tự tìm ở nơi khác.
* **KIỂM TRA ĐƯỜNG DẪN TRƯỚC KHI LÀM VIỆC:** Luôn đảm bảo đường dẫn thao tác bắt đầu từ `e:\UnityGameProject\Tricky Brain\` hoặc thư mục con của nó. Không bao giờ rời khỏi phạm vi này.