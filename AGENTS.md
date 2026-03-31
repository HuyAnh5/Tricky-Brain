# Tricky Brain - Game Design & Architecture Document

---

## 1. Tổng quan Game (Game Overview)

- **Thể loại:** Puzzle, Brain-teaser, Out-of-the-box thinking (Tương tự Brain Out, Brain Test).
- **Core Loop:** Đọc câu đố -> Thử nghiệm tương tác -> Giải quyết bằng logic phi truyền thống -> Qua màn.
- **Triết lý thiết kế (Cốt lõi):**
  - "Điều hiển nhiên thường là cái bẫy".
  - Phá vỡ bức tường thứ tư: Các thành phần UI (như dòng chữ câu hỏi, nút pause, số level) cũng có thể là vật thể tương tác để giải đố.
  - Tận dụng tối đa phần cứng: Không chỉ vuốt chạm, người chơi phải lắc, nghiêng, úp màn hình thiết bị.

---

## 2. Hệ thống Cơ chế Tương tác (Core Mechanics)

Mọi object trong game cần được xây dựng để có thể nhận các input sau:

- **Tương tác cảm ứng cơ bản:** Tap, Double Tap, Hold (Giữ), Swipe.
- **Vật lý & Môi trường 2D:** Drag & Drop (Kéo thả), Collision/Trigger (Va chạm), Gravity (Trọng lực bật/tắt linh hoạt).
- **Tươngác thiết bị (Device Sensors):** Gyroscope (Lắc mạnh, nghiêng trái/phải), Proximity Sensor (Che cảm biến tiệm cận), Multi-touch (Sử dụng 2-3 ngón tay cùng lúc).
- **Thao tác phi logic:** Ghép 2 vật thể thành 1 vật thể mới, kéo vật thể giấu ra ngoài viền màn hình (Off-screen).

---

## 3. Kiến trúc Game (Game Architecture)

Được thiết kế theo hướng Modular và Event-driven để dễ mở rộng quy mô (scale) lên hàng trăm level.

- **Level Manager:** Hệ thống quản lý vòng đời (Load Prefab Level, Initialize, Check Win/Lose, Unload).
- **Global Input Manager:** Lớp trung gian duy nhất đọc input từ màn hình/cảm biến và raycast tới các đối tượng.
- **Interactable Base Class:** Component gốc gắn vào mọi vật thể, quản lý trạng thái của vật thể đó (IsDragging, IsHidden, IsCombined).
- **Rule Engine:** Hệ thống lắng nghe các Event (ví dụ: `OnObjectMerged`, `OnDeviceShaken`) và đối chiếu với Win Condition của level hiện tại.

---

## 4. Đặc tả Bộ công cụ Level Editor (Level Editor Toolset)

> Vì mỗi màn chơi của "Tricky Brain" có một logic hoàn toàn biệt lập, Game Dev cần một bộ công cụ mạnh mẽ để thiết lập logic mà **không cần viết code mới cho từng level**.

---

### 4.1. Universal Object Setup (Công cụ gán thuộc tính nhanh)

Một Custom Inspector cho phép Designer tinh chỉnh bất kỳ Sprite/UI nào thành đối tượng chơi chỉ bằng thao tác tick chọn:

- `[ ] Draggable` (Có thể kéo thả) -> Trượt để chọn vùng giới hạn kéo.
- `[ ] Clickable` (Có thể bấm) -> Gắn sự kiện OnClick.
- `[ ] Can Be Hidden` (Có thể kéo ra ngoài màn hình).
- `[ ] Is UI Interactable` (Chuyển Text đề bài thành Physics Object).
- `[ ] Snap Target` (Chỉ định object này hút các object nào khi ở gần).

---

### 4.2. Logic Builder (Trái tim của Editor)

Một giao diện Node-based hoặc Condition-list (Tương tự UnityEvents) để thiết lập chuỗi logic Thắng/Thua.

- **Cấu trúc:** `IF [Conditions] THEN [Actions]`

- **Conditions (Điều kiện):**
  - `Object_A [Collides / Merges / Is Far From] Object_B`
  - `Device [Is Shaken / Is Tilted Left]`
  - `Timer [Equals / Greater Than] X`
  - Hỗ trợ toán tử logic `AND`, `OR`.

- **Actions (Hành động phản hồi):**
  - `Trigger Win()` / `Trigger Lose(Reason)`
  - `Play Animation / Particle`
  - `Change Sprite(Object_A, New_Sprite)`
  - `Reveal Hidden Object(Object_C)`

---

### 4.3. Dev / Debug Tools (Công cụ giả lập)

Hỗ trợ test ngay trong môi trường Editor mà không cần build ra thiết bị thực tế:

- **Sensor Simulator:** Một bảng Window chứa các nút bấm giả lập `Shake Device`, thanh trượt giả lập `Tilt X/Y`.
- **Logic Visualizer:** Khi Play mode, các sợi dây liên kết logic (Object nào đang chờ va chạm với Object nào) sẽ hiện màu xanh/đỏ để dễ dàng debug.
- **Boundary Displayer:** Bật/tắt hiển thị các ranh giới vô hình (vùng chết, vùng giấu đồ).

---

# PHẦN TRIỂN KHAI (IMPLEMENTATION)

---

## 5. Component Thực thi (Implementation Components)

### 5.1. PuzzleStateController — Click đổi trạng thái 1 chiều

**Mục đích:** Khi người chơi **Click/Tap** vào một Object, nó sẽ **chuyển trạng thái 1 chiều** (A → B → C...) và thay đổi Sprite tương ứng. Không quay ngược lại.

**Cách sử dụng:**
1. Gắn script này vào Image / SpriteRenderer của Object cần đổi hình.
2. Kéo thả Sprite tương ứng với mỗi State (State 0 = Sprite gốc của Image, State 1 = sprites[0], State 2 = sprites[1]...).
3. Gắn `UnityEvent.OnClick` của Button/EventTrigger vào hàm `NextState()`.

> **File:** `Assets/Scripts/LevelEditor/Components/PuzzleStateController.cs`

#### Danh sách Component cần viết:

| Tên Script | Mô tả | Trạng thái |
|---|---|---|
| `PuzzleStateController.cs` | Chuyển trạng thái 1 chiều A→B→C, đổi Sprite khi click. | ✅ Hoàn thành |
| `PuzzleInteractable.cs` | Script HỢP NHẤT: Drag + Drop + Merge + N-N + GroupID động + Pair Events. | ✅ Hoàn thành |

---

### 5.2. PuzzleInteractable — Script hợp nhất (Drag + Drop + Merge + N-N)

**File:** `Assets/Scripts/LevelEditor/Components/PuzzleInteractable.cs`

**Một script duy nhất** thay thế `PuzzleDragItem` + `PuzzleDropZone`. Gắn lên **mọi Object** trong level.

#### 3 Chế độ tương tác:

| Mode | Kéo được | Nhận thả |
|---|---|---|
| `Draggable` | ✅ | ❌ |
| `DropZone` | ❌ | ✅ |
| `Both` | ✅ | ✅ |

#### Group ID động — Ví dụ Merge Nước + Bột = Bánh:

```
[Nước] State 0 → groupID="Water"
[Nước] State 1 → groupID="Dough"  ← Sau khi merge với Bột
[Nước] State 2 → groupID="Food"  ← Sau khi merge với Đứa bé
```

#### Setup Inspector cho Nước:

```
PuzzleInteractable trên [Nước]:
  ├─ interactionMode:         Both
  │
  ├─ State 0 (groupID="Water"):
  │     ├─ acceptedGroupIDs: ["Dough"]
  │     ├─ mergedGroupID:    "Dough"
  │     ├─ mergeToStateIndex: 1
  │     ├─ onStateSuccess:   [Sound "Kling!"]
  │     └─ onStateFailed:    [Sound "Bop!" + BounceBack]
  │
  └─ State 1 (groupID="Dough"):
        ├─ acceptedGroupIDs: ["Kid"]
        ├─ mergedGroupID:    "Food"
        ├─ mergeToStateIndex: 2
        └─ onStateSuccess:   [Kid ăn bánh]
```

#### Setup Inspector cho Bột (merge partner):

```
PuzzleInteractable trên [Bột]:
  ├─ interactionMode:         Both
  │
  └─ State 0 (groupID="Dough"):
        ├─ acceptedGroupIDs: ["Water"]
        ├─ mergedGroupID:    "Dough"
        ├─ mergeToStateIndex: 1
        └─ onStateSuccess:   [Sound "Kling!"]
```

#### Setup Inspector cho Đứa bé (chỉ nhận Food):

```
PuzzleInteractable trên [Đứa bé]:
  ├─ interactionMode:         DropZone
  │
  └─ State 0 (groupID="Kid"):
        ├─ acceptedGroupIDs: ["Food"]
        └─ onStateSuccess:   [Bé ăn + Win]
```

#### N-N Pair Events — Áo + Bé A/B/C:

```
PuzzleInteractable trên [Áo đỏ]:
  ├─ pairEvents:
  │     ├─ [Bé A] → Event: Bé A mặc áo đỏ
  │     ├─ [Bé B] → Event: Bé B mặc áo đỏ
  │     └─ [Bé C] → Event: Bé C mặc áo đỏ
  └─ onStateSuccess:   [Áo biến mất]
```

```
PuzzleInteractable trên [Bé A]:
  ├─ interactionMode:         DropZone
  ├─ pairEvents:
  │     ├─ [Áo đỏ] → Event: Bé A mặc áo đỏ
  │     ├─ [Xe hỏng] → Event: Bé A sửa xe
  │     └─ [Sách] → Event: Bé A đọc sách
  └─ onStateSuccess:   [Sprite đổi thành Bé A có đồ]
```

#### Luồng xử lý khi kéo [Áo] vào [Bé A]:

```
1. Check group: Áo.group="Cloth", Bé A.group="Kid" → ❌ Không match
2. Check pairEvents: Áo có [Bé A] → ✅ Match!
3. Áo.onPairSuccess.Invoke() → Bé A mặc áo đỏ
4. Bé A.onPairSuccess.Invoke() → Sprite đổi
5. Áo biến mất
6. Bé A.hasReceivedItem = true
```

#### Luồng xử lý khi kéo [Nước] vào [Bột]:

```
1. Check group: Nước.acceptedGroupIDs = ["Dough"], Bột.groupID="Dough" → ✅ Match!
2. Spawn [Bánh mì] tại vị trí giữa
3. Nước biến mất
4. Bột biến mất
5. [Bánh mì] có groupID="Dough" → có thể kéo tiếp
6. Nước.onStateSuccess.Invoke()
7. Bột.onStateSuccess.Invoke()
```

#### Danh sách Properties & Methods:

| Property/Method | Mô tả |
|---|---|
| `CurrentGroupID` | Group ID hiện tại theo State |
| `CurrentStateIndex` | State index hiện tại |
| `IsDragging` | Đang được kéo không |
| `IsLocked` | Có bị khóa không |
| `HasReceivedItem` | Đã nhận vật chưa |
| `IsCompleted` | Đã đạt state cuối chưa |
| `ChangeState(int)` | Chuyển sang State cụ thể |
| `NextState()` | Chuyển sang State tiếp theo |
| `SetLocked(bool)` | Bật/tắt khóa |
| `ResetInteractable()` | Reset về ban đầu |
| `SetGroupID(string)` | Đặt Group ID mới (sau khi spawn) |
| `AddPairEvent()` | Thêm pair event runtime |
| `SetInteractionMode()` | Đổi chế độ Draggable/DropZone/Both |

---

### 5.3. PuzzleLevelManager — Quản lý tiến độ màn chơi

> *Sẽ triển khai tiếp ở bước tiếp theo.*

---

## 6. Danh sách Level (Level Definitions)

### Level 1: Click đổi trạng thái 1 chiều (One-Way State Change)

- **Mô tả:** Người chơi tap vào Object A → Object chuyển sang hình B → Win.
- **Sử dụng Component:** `PuzzleStateController` + `PuzzleLevelManager`.

**Cấu hình Inspector:**

```
PuzzleStateController trên Object A:
  - stateSprites:      [Sprite_StateB, Sprite_StateC]   ← Gốc là StateA
  - stateEvents[0]:    PuzzleLevelManager.AddProgress()
  - stateEvents[1]:    PuzzleLevelManager.TriggerWin()
```

---

### Level 2: Tìm 5 kẻ trộm (Prerequisite Locking)

> *Chi tiết ở Section 7.*

---

### Level 3: Biến đổi chàng trai (Drag & Drop N-N)

> *Chi tiết ở Section 7.*

---

### Level 4: Tìm Capybara khác biệt (Tap Group)

> *Chi tiết ở Section 7.*

---

### Level 5: Cải thiện ngôi nhà nghèo (Drag & Drop + Spawning)

> *Chi tiết ở Section 7.*

---

## 7. Chi tiết các Level (Level Breakdown)

---

### LEVEL 1: TRUY TÌM 5 KẺ TRỘM

> **Cơ chế cốt lõi:** Chuỗi Tap/Click ẩn giấu (Hidden Object) + Khóa điều kiện (Prerequisite Locking).

#### Tủ, Giường, Tranh, Thùng:

- **Input:** ClickableReceiver (Nhận Tap).
- **State:** VisualStateChanger (Chuyển Sprite từ Đóng → Mở/Lộ diện).
- **Event:** OnClick → Bật (Toggle) ClickableReceiver của vật thể "Tên trộm" bên trong.

#### 4 Tên trộm (Thường):

- **Input:** ClickableReceiver (Ban đầu bị Disable, chỉ Enable khi vật che chắn đã mở).
- **State:** VisualStateChanger (Đổi Sprite sang trạng thái bị trói).
- **Event:** OnClick → Gọi `GameManager.AddProgress(1)`.

#### Tên trộm thứ 5 (Cô gái):

- **Validation:** PrerequisiteLocker (Lắng nghe tiến trình, chỉ Unlock khi `GameManager.Progress == 4`).
- **State:** BehaviorSwapper → Chạm lần 1 (Đổi đồ trộm) → Chạm lần 2 (Bị trói).
- **Event:** OnFullyCombined hoặc OnFinalStateReached → `GameManager.TriggerWin()`.

---

### LEVEL 2: BIẾN ĐỔI CHÀNG TRAI

> **Cơ chế cốt lõi:** Drag & Drop N-N (Kéo cọc tiền bất kỳ vào mục tiêu bất kỳ) + Nhóm tự do (Unordered Group).

#### 6 Cọc tiền (Money):

- **Input:** DraggableItem (Gắn ID Group là "Money").

#### 6 Mục tiêu (Quần áo, Mặt, Hoa, Mèo, Xe, Nhà):

- **Validation:** DropReceiver (Chỉ chấp nhận Drop từ vật thể có ID Group "Money").
- **State:** VisualStateChanger (Đổi Sprite sang trạng thái giàu sang) + Hủy (Destroy/Disable) cọc tiền vừa kéo vào.
- **Event:** OnDropSuccess → Gọi `GameManager.AddProgress(1)`.

#### Cô gái (Điều kiện thắng):

- **Validation:** GroupCompletionChecker (Lắng nghe khi Progress đạt 6/6).
- **State:** VisualStateChanger (Đổi mặt rạng rỡ).
- **Event:** OnStateChanged → `GameManager.TriggerWin()`.

---

### LEVEL 3: TÌM CAPYBARA KHÁC BIỆT

> **Cơ chế cốt lõi:** Tap/Click Độc lập (Single) + Nhóm tự do (Unordered Group).

#### 10 con Capy mục tiêu:

- **Input:** ClickableReceiver.
- **State:** VisualStateChanger (Bật Sprite có màu + Bật Particle VFX).
- **Validation:** Đánh dấu (Flag) là đã tìm thấy để không click lại.
- **Event:** OnClick → `GameManager.AddProgress(1)`.

#### Capy nhiễu (Background):

- Không gắn Component Input nào, hoặc gắn RejectionFilter để play âm thanh "Bíp" (Báo sai) nếu cần.

#### Win Condition:

- GroupCompletionChecker (Đạt 10/10) → `GameManager.TriggerWin()`.

---

### LEVEL 4: CẢI THIỆN NGÔI NHÀ NGHÈO

> **Cơ chế cốt lõi:** Drag & Drop + Chuỗi sự kiện sinh vật phẩm (Event-driven Spawning).

#### Giai đoạn 1 (8 Cọc tiền ban đầu):

- Setup tương tự Level 2. Tiền là DraggableItem, các đồ vật trong nhà là DropReceiver + VisualStateChanger.

#### Giai đoạn 2 (Sự kiện Cửa & Con trai):

- **Cửa chính (Door):**
  - Kéo tiền vào Cửa → Cửa thay đổi giao diện (VisualStateChanger).
  - Đồng thời kích hoạt BehaviorSwapper: Chuyển Cửa từ DropReceiver(Tiền) sang DropReceiver(Nhân vật con trai).

- **Nhân vật con trai:**
  - Đang đứng co ro. Kéo tiền vào → Biến thành lịch sự (VisualStateChanger) + Bật Component DraggableItem.
  - Kéo "Con trai" vào "Cửa" → Kích hoạt Event.

#### Sự kiện ném tiền:

- OnDropSuccess (của Con trai vào Cửa) → Gọi Component ObjectSpawner (Kích hoạt 3 cọc tiền mới rơi ra sàn).

#### Giai đoạn 3 (Hoàn thành):

- Dùng 3 cọc tiền mới để Drag & Drop vào 3 món đồ còn lại.
- GroupCompletionChecker đếm đủ 10/10 món đồ được sửa → `GameManager.TriggerWin()`.

---

*Document còn tiếp tục cập nhật...*
