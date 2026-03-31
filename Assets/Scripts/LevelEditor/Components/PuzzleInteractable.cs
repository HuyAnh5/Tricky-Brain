using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace TrickyBrain.LevelEditor.Components
{
    public class PuzzleInteractable : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        // ================== ENUMS ==================
        public enum Mode { Draggable, DropZone, Both }

        // ================== MODE ==================
        [Title("Mode")]
        public Mode mode = Mode.Draggable;

        // ================== ITEM ID ==================
        [Title("Item ID - Match Draggable với DropZone cùng ID")]
        public string itemID = "";

        // ================== DRAGGABLE ==================
        [Title("DRAGGABLE - Sprite để thay thế cho DropZone khi nhận")]
        [ShowIf("@this.mode == Mode.Draggable || this.mode == Mode.Both")]
        [InfoBox("Sprite này sẽ thay thế sprite của DropZone khi nhận.", InfoMessageType.Info)]
        public Sprite newSprite;

        // ================== DROPZONE ==================
        [Title("DROPZONE - Sprite của chính nó khi nhận đúng Item")]
        [ShowIf("@this.mode == Mode.DropZone || this.mode == Mode.Both")]
        [InfoBox("Sprite của chính DropZone này khi nhận đúng Item.", InfoMessageType.Info)]
        public Sprite receivedSprite;

        // ================== SETTINGS ==================
        [Title("Settings")]
        [MinValue(1)]
        public float snapDistance = 1f;

        // ================== RUNTIME ==================
        private bool isDragging;
        private Vector3 originalPos;
        private Image image;
        private RectTransform rect;
        private Canvas parentCanvas;
        private static PuzzleInteractable draggingItem;

        // ================== AWAKE ==================
        private void Awake()
        {
            image = GetComponent<Image>();
            rect = GetComponent<RectTransform>();
            parentCanvas = GetComponentInParent<Canvas>();
        }

        // ================== UI EVENTS ==================
        public void OnPointerDown(PointerEventData e)
        {
            if (mode != Mode.Draggable && mode != Mode.Both) return;
            if (draggingItem != null) return;

            draggingItem = this;
            isDragging = true;
            originalPos = rect.localPosition;
        }

        public void OnDrag(PointerEventData e)
        {
            if (!isDragging) return;

            Vector3 worldPos;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                rect, e.position, parentCanvas?.worldCamera, out worldPos);
            rect.position = worldPos;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!isDragging) return;
            isDragging = false;
            draggingItem = null;

            // Tim DropZone cung ItemID
            PuzzleInteractable[] all = FindObjectsOfType<PuzzleInteractable>();
            PuzzleInteractable nearest = null;
            float minDist = float.MaxValue;

            foreach (var d in all)
            {
                if (d == this) continue;
                if (d.mode != Mode.DropZone && d.mode != Mode.Both) continue;
                if (d.itemID != itemID) continue;

                float dist = Vector2.Distance(rect.position, d.rect.position);
                if (dist < snapDistance && dist < minDist)
                {
                    minDist = dist;
                    nearest = d;
                }
            }

            if (nearest != null)
            {
                // DropZone doi sprite
                nearest.image.sprite = newSprite ?? nearest.receivedSprite;
                // Draggable bien mat
                gameObject.SetActive(false);
            }
            else
            {
                // Bot ve
                StartCoroutine(BounceBack());
            }
        }

        // ================== BOUNCE BACK ==================
        private System.Collections.IEnumerator BounceBack()
        {
            float dur = 0.3f;
            Vector3 start = rect.localPosition;
            float elapsed = 0;

            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = 1 - Mathf.Pow(1 - elapsed / dur, 3);
                rect.localPosition = Vector3.Lerp(start, originalPos, t);
                yield return null;
            }
            rect.localPosition = originalPos;
        }
    }
}
