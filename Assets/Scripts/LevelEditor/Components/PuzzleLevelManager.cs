using UnityEngine;
using UnityEngine.Events;

namespace TrickyBrain.LevelEditor.Components
{
    /// <summary>
    /// Quản lý tiến độ màn chơi.
    /// Đếm số thao tác đúng → Khi đủ requiredConditions → Trigger WIN.
    /// </summary>
    public class PuzzleLevelManager : MonoBehaviour
    {
        [Header("=== LEVEL SETTINGS ===")]
        [Tooltip("Số thao tác đúng cần thiết để qua màn.")]
        [SerializeField] private int requiredConditions = 2;

        [Tooltip("Số thao tác hiện tại (read-only).")]
        [SerializeField] private int currentProgress = 0;

        [Header("=== WIN SETTINGS ===")]
        [Tooltip("Tự động trigger win khi đủ điều kiện?")]
        [SerializeField] private bool autoWin = true;

        [Tooltip("Trì hoãn trước khi trigger win (giây).")]
        [SerializeField] private float winDelay = 0f;

        [Header("=== EVENTS ===")]
        [Tooltip("Gọi khi thêm progress (mỗi lần đúng).")]
        [SerializeField] private UnityEvent<int> OnProgressChanged;

        [Tooltip("Gọi khi thắng màn (currentProgress >= requiredConditions).")]
        [SerializeField] private UnityEvent OnLevelComplete;

        [Tooltip("Gọi khi reset level.")]
        [SerializeField] private UnityEvent OnLevelReset;

        [Tooltip("Gọi khi bắt đầu màn.")]
        [SerializeField] private UnityEvent OnLevelStarted;

        [Header("=== DEBUG ===")]
        [SerializeField] private bool showDebug = true;

        // ============================================================
        // PUBLIC PROPERTIES
        // ============================================================
        public int CurrentProgress => currentProgress;
        public int RequiredConditions => requiredConditions;
        public bool IsLevelComplete => currentProgress >= requiredConditions;
        public float ProgressPercent => requiredConditions > 0 ? (float)currentProgress / requiredConditions : 0f;

        // ============================================================
        // UNITY LIFECYCLE
        // ============================================================
        private void Awake()
        {
            Log($"PuzzleLevelManager khoi tao. Can {requiredConditions} thao tac de thang.");
        }

        private void Start()
        {
            OnLevelStarted?.Invoke();
            Log($"Level bat dau! Tien do: {currentProgress}/{requiredConditions}");
        }

        // ============================================================
        // MAIN METHODS
        // ============================================================

        /// <summary>
        /// Thêm progress. Gọi từ PuzzleInteractable khi tương tác đúng.
        /// </summary>
        public void AddProgress(int amount = 1)
        {
            if (currentProgress >= requiredConditions)
            {
                Log($"Da thang roi, khong cong them progress.");
                return;
            }

            currentProgress += amount;
            Log($"Progress: {currentProgress}/{requiredConditions}");

            OnProgressChanged?.Invoke(currentProgress);

            // Kiểm tra thắng
            if (autoWin && currentProgress >= requiredConditions)
            {
                if (winDelay > 0)
                    Invoke(nameof(TriggerWin), winDelay);
                else
                    TriggerWin();
            }
        }

        /// <summary>
        /// Reset tiến độ về 0.
        /// </summary>
        public void ResetProgress()
        {
            currentProgress = 0;
            Log("Progress da reset ve 0.");
            OnLevelReset?.Invoke();
        }

        /// <summary>
        /// Reset toàn bộ level.
        /// </summary>
        public void ResetLevel()
        {
            currentProgress = 0;
            Log("Level da reset.");
            OnLevelReset?.Invoke();
        }

        /// <summary>
        /// Trigger thắng thủ công.
        /// </summary>
        public void TriggerWin()
        {
            if (currentProgress < requiredConditions)
            {
                LogWarning($"Chua du dieu kien thang! ({currentProgress}/{requiredConditions})");
                return;
            }

            Log("*** WIN! ***");
            OnLevelComplete?.Invoke();
        }

        /// <summary>
        /// Set progress trực tiếp (dùng khi debug).
        /// </summary>
        public void SetProgress(int value)
        {
            currentProgress = Mathf.Max(0, value);
            Log($"Progress set: {currentProgress}/{requiredConditions}");
            OnProgressChanged?.Invoke(currentProgress);
        }

        /// <summary>
        /// Set số điều kiện cần thiết.
        /// </summary>
        public void SetRequiredConditions(int value)
        {
            requiredConditions = Mathf.Max(1, value);
            Log($"Required conditions set: {requiredConditions}");
        }

        // ============================================================
        // DEBUG
        // ============================================================
        private void Log(string msg)
        {
            if (showDebug)
                Debug.Log($"[PuzzleLevelManager] [{name}] {msg}");
        }

        private void LogWarning(string msg)
        {
            if (showDebug)
                Debug.LogWarning($"[PuzzleLevelManager] [{name}] {msg}");
        }

        // ============================================================
        // EDITOR HELPERS
        // ============================================================
        [ContextMenu("Add 1 Progress")]
        public void DebugAddProgress()
        {
            AddProgress(1);
        }

        [ContextMenu("Reset Progress")]
        public void DebugReset()
        {
            ResetProgress();
        }

        [ContextMenu("Force Win")]
        public void DebugForceWin()
        {
            currentProgress = requiredConditions;
            TriggerWin();
        }
    }
}
