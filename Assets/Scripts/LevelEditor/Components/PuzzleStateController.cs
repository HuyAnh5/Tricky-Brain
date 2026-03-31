using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace TrickyBrain.LevelEditor.Components
{
    public class PuzzleStateController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        // ================== ENUMS ==================
        public enum InputType { Tap, DoubleTap, Swipe }
        public enum SwipeDirection { Up, Down, Left, Right }

        // ================== INPUT ==================
        public InputType inputType = InputType.Tap;

        [ShowIf("inputType", InputType.Swipe)]
        public SwipeDirection swipeDirection = SwipeDirection.Up;

        [ShowIf("inputType", InputType.Swipe)]
        public float swipeMinDistance = 100f;

        [ShowIf("inputType", InputType.DoubleTap)]
        public float doubleTapMaxInterval = 0.3f;

        // ================== STATES ==================
        [InfoBox("State 0 = ban dau. Them sprite cho moi state.", InfoMessageType.None)]
        public StateData[] states = new StateData[2];

        [ShowInInspector, ReadOnly]
        private int currentState = 0;

        // ================== STATE DATA ==================
        [System.Serializable]
        public class StateData
        {
            [HideLabel]
            public Sprite sprite;
        }

        // ================== RUNTIME ==================
        private Image image;
        private Vector2 dragStartPos;
        private bool isDragging;
        private float lastTapTime;

        // ================== AWAKE ==================
        private void Awake()
        {
            image = GetComponent<Image>();
            ApplySprite();
        }

        // ================== INPUT ==================
        public void OnPointerDown(PointerEventData e)
        {
            dragStartPos = e.position;
            isDragging = true;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!isDragging) return;
            isDragging = false;

            if (inputType == InputType.Tap)
            {
                NextState();
            }
            else if (inputType == InputType.DoubleTap)
            {
                CheckDoubleTap();
            }
            else
            {
                Vector2 delta = e.position - dragStartPos;
                CheckSwipe(delta);
            }
        }

        private void CheckDoubleTap()
        {
            float now = Time.time;
            if (now - lastTapTime < doubleTapMaxInterval)
            {
                NextState();
                lastTapTime = 0;
            }
            else
            {
                lastTapTime = now;
            }
        }

        private void CheckSwipe(Vector2 delta)
        {
            float dist = delta.magnitude;
            if (dist < swipeMinDistance) return;

            SwipeDirection currentDir;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                currentDir = delta.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            else
                currentDir = delta.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;

            if (currentDir == swipeDirection)
                NextState();
        }

        // ================== STATE ==================
        public void NextState()
        {
            if (currentState >= states.Length - 1) return;
            currentState++;
            ApplySprite();
        }

        public void ChangeState(int index)
        {
            if (index < 0 || index >= states.Length) return;
            currentState = index;
            ApplySprite();
        }

        private void ApplySprite()
        {
            if (image != null && currentState < states.Length && states[currentState] != null)
                image.sprite = states[currentState].sprite;
        }

        // ================== PUBLIC ==================
        public void ResetState()
        {
            currentState = 0;
            ApplySprite();
        }

        public int GetCurrentState() => currentState;
    }
}
