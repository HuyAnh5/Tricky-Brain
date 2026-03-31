# Puzzle Level Setup - Ghi Chép Tiến Trình

> Ngày cập nhật: 2026-03-31

---

## Trạng thái hiện tại: 🔄 ĐANG PHÁT TRIỂN

### Script đã hoàn thành:

| Script | Mô tả | File |
|---|---|---|
| `PuzzleStateController` | Click đổi trạng thái 1 chiều | `Assets/Scripts/LevelEditor/Components/PuzzleStateController.cs` |
| `PuzzleInteractable` | Script HỢP NHẤT: Drag + Drop + Merge + N-N + GroupID động | `Assets/Scripts/LevelEditor/Components/PuzzleInteractable.cs` |

---

## Script hợp nhất: PuzzleInteractable

Thay thế hoàn toàn `PuzzleDragItem` + `PuzzleDropZone`.

### 3 Chế độ:

```
InteractionMode:
  ├─ Draggable   → Chỉ kéo được
  ├─ DropZone    → Chỉ nhận thả
  └─ Both        → Vừa kéo vừa nhận (dùng cho merge chain)
```

### Group ID + Merge:

```
StateConfig mỗi state có:
  ├─ groupID            → ID nhóm hiện tại
  ├─ acceptedGroupIDs   → Nhóm nào được phép thả vào
  ├─ mergedGroupID      → ID nhóm MỚI sau khi merge
  ├─ mergeToStateIndex  → Chuyển sang state nào sau merge
  ├─ spawnedPrefab      → Prefab spawn ra (hoặc null = chỉ đổi state)
  ├─ pairEvents         → Event riêng cho từng cặp Item+Target
  └─ onStateSuccess/onStateFailed/onStateEntered
```

### Ví dụ: Nước + Bột = Bánh → Bé ăn

```
[Nước] State0(group=Water) → Merge [Bột] → Spawn [Bánh](group=Dough) → State1
[Nước] State1(group=Dough) → Merge [Bé]  → [Bé ăn]                  → State2
```

---

## Hierarchy mục tiêu cần tạo

```
Scene
├── PuzzleLevelManager              ← TODO
├── PuzzleUI_Canvas                 ← TODO
│   ├── UI_ProgressBar_BG
│   ├── UI_ProgressText
│   ├── UI_ResetButton
│   └── UI_LevelCompletePanel
├── Puzzle_TapButton                ← ✅ PuzzleInteractable (Mode=DropZone)
├── Puzzle_Draggable                ← ✅ PuzzleInteractable (Mode=Draggable)
├── Puzzle_DropTarget               ← ✅ PuzzleInteractable (Mode=DropZone)
├── Puzzle_SwipeDoor                ← ✅ PuzzleInteractable (Mode=DropZone, locked)
└── Puzzle_Key                      ← ✅ PuzzleInteractable (Mode=Both)
```

---

## TODO LIST

### 1. PuzzleLevelManager ✅
- [x] Tạo GameObject
- [x] Gắn script PuzzleLevelManager
- [ ] Cài requiredConditions = 5
- [ ] Kết nối UI events

### 2. PuzzleUI_Canvas ⏳
- [ ] Tạo Canvas
- [ ] Tạo UI_ProgressBar_BG (Image)
- [ ] Tạo UI_ProgressText (Text)
- [ ] Tạo UI_ResetButton (Button)
- [ ] Tạo UI_LevelCompletePanel (Image, ẩn ban đầu)
- [ ] Kết nối OnLevelComplete → Show Panel
- [ ] Kết nối OnLevelFailed → Reset

### 3. Puzzle_TapButton ✅
- [x] Tạo GameObject
- [x] SpriteRenderer
- [x] BoxCollider2D
- [x] PuzzleStateController
- [ ] **Cần test lại với script mới**

### 4. Puzzle_Draggable ✅
- [x] GameObject
- [x] SpriteRenderer
- [x] BoxCollider2D
- [x] PuzzleInteractable (Mode=Draggable)

**Setup Inspector:**
```
  interactionMode:         Draggable
  State 0:
    groupID:              "Cloth"
    acceptedGroupIDs:     ["Kid"]
    onStateSuccess:       AddProgress(1)
```

### 5. Puzzle_DropTarget ✅
- [x] GameObject
- [x] SpriteRenderer
- [x] BoxCollider2D
- [x] PuzzleInteractable (Mode=DropZone)

**Setup Inspector:**
```
  interactionMode:         DropZone
  State 0:
    groupID:              "Kid"
    acceptedGroupIDs:     ["Cloth"]
    stateSprite:          [Sprite_Bé có đồ]
    onStateSuccess:       AddProgress(1)
```

### 6. Puzzle_Merge (Nước + Bột = Bánh) ⏳
- [ ] GameObject [Nước] - PuzzleInteractable (Mode=Both)
- [ ] GameObject [Bột]  - PuzzleInteractable (Mode=Both)
- [ ] Prefab [Bánh]    - PuzzleInteractable (Mode=Draggable)

**Setup Inspector [Nước]:**
```
  State 0 (group=Water):
    acceptedGroupIDs:     ["Dough"]
    mergedGroupID:        "Dough"
    mergeToStateIndex:    1
    spawnedPrefab:        [Bánh]
    onStateSuccess:       [Sound Kling]

  State 1 (group=Dough):
    acceptedGroupIDs:     ["Kid"]
    mergedGroupID:        "Food"
    mergeToStateIndex:    2
    spawnedPrefab:        null
    onStateSuccess:       [Sound Eat]
```

### 7. Puzzle_NN_PairEvents (Áo + Bé A/B/C) ⏳
- [ ] 3 GameObject [Áo đỏ], [Xe], [Sách]
- [ ] 3 GameObject [Bé A], [Bé B], [Bé C]

**Setup Inspector [Áo đỏ]:**
```
  pairEvents:
    - pairedObject: [Bé A] → onPairSuccess: [Sound + Áo biến mất]
    - pairedObject: [Bé B] → onPairSuccess: [Sound + Áo biến mất]
    - pairedObject: [Bé C] → onPairSuccess: [Sound + Áo biến mất]
```

**Setup Inspector [Bé A]:**
```
  pairEvents:
    - pairedObject: [Áo đỏ] → onPairSuccess: [Sprite Bé A mặc áo]
    - pairedObject: [Xe]    → onPairSuccess: [Sprite Bé A sửa xe]
    - pairedObject: [Sách]  → onPairSuccess: [Sprite Bé A đọc sách]
```

---

## FILES TRONG PROJECT

```
Assets\Scripts\
├── LevelEditor\Components\
│   ├── PuzzleStateController.cs   ✅ Hoàn thành
│   └── PuzzleInteractable.cs     ✅ Hoàn thành (hợp nhất)
└── PuzzleDragItem.cs              ✅ (Cũ - có thể xóa)
    PuzzleDropZone.cs              ✅ (Cũ - có thể xóa)

SETUP_NOTES.md                     ← File này
AGENTS.md                          ← Tài liệu thiết kế
CLAUDE.md                          ← System architecture
```

---

## GHI CHÚ THÊM

- **Namespace:** `TrickyBrain.LevelEditor.Components`
- **Input:** Dùng `Input.GetMouseButton` (Legacy)
- **2D:** Dùng `BoxCollider2D` + `Physics2D`
- **UI:** Dùng Canvas với Image/Text/Button
- **Custom Editor:** Có `PuzzleInteractableEditor` với Odin-style Inspector
- **Debug:** Bật `showDebug = true` để xem Console log

---

## LIÊN HỆ TIẾP THEO

Khi quay lại làm tiếp:
1. Đọc lại AGENTS.md để xem tổng quan hệ thống
2. Setup Scene với PuzzleInteractable
3. Test từng interaction type
4. Thêm Debug.Log nếu cần
