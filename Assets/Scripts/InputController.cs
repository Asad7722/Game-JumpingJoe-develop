using System.Collections;
using GO4.SDK;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Games.JumpingJoe
{
    public class InputController : MonoBehaviour
    {


        public enum InputMode
        {
            Swipe,
            Tap,
            Joystick
        }

        public static InputController i;

        public const string HorizontalAxisKey = "Horizontal";
        public const float JoystickInputThreshold = 0.2f;
        
        [Inject] private GO4SDK _sdk;

        [Header("Tap Settings")] 
        public int inputBufferSize;
        public GameObject tapControllers;

        [Header("Swipe Settings")] 
        public float maxSwipeTime;
        public float minSwipeDist;

        private float startSwipeTime;
        private Vector2 startSwipePosition;
        private Vector2 endSwipePosition;

        private readonly Queue inputBuffer = new();
        private bool _isInputReceiver;
        private bool isSwiping = false;
        private bool swipeHandled = false;

        public InputMode inputMode { get; set; }

        public bool isTapMode() => inputMode == InputMode.Tap;
        public bool isSwipeMode() => inputMode == InputMode.Swipe;
        public bool isJoystickMode() => inputMode == InputMode.Joystick;
        public bool isBufferFull() => inputBuffer.Count >= inputBufferSize;
        public void addToBuffer(int input) => inputBuffer.Enqueue(input);

        public bool isInputReceiver
        {
            get
            {
                if (GameModel.gameMode == GameModel.GameMode.Tournament && Timer.instance.timeRemaining == 0 ||
                    GameController.i.selectControlMethod.activeSelf)
                    return false;

                return _isInputReceiver;
            }
            set
            {
                _isInputReceiver = value;

                if (GameModel.gameMode == GameModel.GameMode.Tournament)
                    GameController.i.showPause();

                if (!value)
                    inputBuffer.Clear();
            }
        }

        private void Start()
        {
            i = this;
#if UNITY_EDITOR || UNITY_WEBGL
            inputMode = InputMode.Tap;
#else
            inputMode = _sdk.IsArcade ? InputMode.Joystick : InputMode.Tap;
#endif

            tapControllers.SetActive(inputMode == InputMode.Tap);

            Debug.LogError("Start Inputcontroller "+inputMode);
            if (inputMode == InputMode.Joystick)
            {
                GameController.i.updateControlInstructions();
            }
        }

        public void handleInput()
        {
            if (!isInputReceiver) return;

            if (isJoystickMode())
            {
                handleJoystick();
            }

            if (inputBuffer.Count > 0)
            {
                TutorialManager.i.StopTutorialLoop();
                var input = (int)inputBuffer.Dequeue();
                if (input == 0)
                    GameController.i.moveLeft();
                else
                    GameController.i.moveRight();
            }

            if (isSwipeMode())
            {
                handleSwipe();
            }
        }

        private void handleSwipe()
        {
            if (Touchscreen.current == null) return;

            var touch = Touchscreen.current.primaryTouch;
            var phase = touch.phase.ReadValue();
            var position = touch.position.ReadValue();

            // Fallback to start swipe if Moved is first detected
            if ((phase == UnityEngine.InputSystem.TouchPhase.Began ||
                 (phase == UnityEngine.InputSystem.TouchPhase.Moved && !isSwiping)))
            {
                startSwipeTime = Time.time;
                startSwipePosition = position;
                isSwiping = true;
                swipeHandled = false;
            }

            else if (isSwiping && !swipeHandled &&
                     (phase == UnityEngine.InputSystem.TouchPhase.Moved ||
                      phase == UnityEngine.InputSystem.TouchPhase.Ended))
            {
                var swipeTime = Time.time - startSwipeTime;
                var swipeDistance = (position - startSwipePosition).magnitude;

                if (swipeTime <= maxSwipeTime && swipeDistance >= minSwipeDist)
                {
                    endSwipePosition = position;
                    swipe();
                    swipeHandled = true; // Prevent duplicate calls
                }
            }

            if (phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                phase == UnityEngine.InputSystem.TouchPhase.Canceled)
            {
                isSwiping = false;
                swipeHandled = false;
                startSwipeTime = 0;
            }
        }

        private void swipe()
        {
            var distance = endSwipePosition - startSwipePosition;
            if (distance.x > 0) GameController.i.moveRight();
            else if (distance.x < 0) GameController.i.moveLeft();
        }

        private void handleJoystick()
        {
            var horizontal = Input.GetAxis(HorizontalAxisKey);
            if (!moved)
            {
                if (horizontal < -JoystickInputThreshold)
                {
                    GameController.i.moveLeftJoystick();
                    moved = true;
                }
                else if (horizontal > JoystickInputThreshold)
                {
                    GameController.i.moveRightJoystick();
                    moved = true;
                }
            }

            if (Mathf.Abs(horizontal) < 0.1f)
                moved = false;
        }

        private bool moved;

        public void ShowTutorialForInputMode(InputMode mode)
        {
            switch (mode)
            {
                case InputMode.Tap:
                    TutorialManager.i.TryShowTutorialStep("tap_tutorial", 0.5f);
                    break;
                case InputMode.Joystick:
                    TutorialManager.i.TryShowTutorialStep("joystick_tutorial", 0.5f);
                    break;
                case InputMode.Swipe:
                    TutorialManager.i.TryShowTutorialStep("swipe_tutorial", 0.5f);
                    break;
            }
        }
    }
}