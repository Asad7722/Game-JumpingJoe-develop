using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class SelectControlMethod : Popup
    {
        private static readonly int Hide = Animator.StringToHash("hide");

        public static SelectControlMethod i;
        public GameObject settingsCaption;
        private Animator animator;
        public Button okButton;
        public Image tapButton;
        public Image swipeButton;
        public Image joystickButton;
        private Color defaultColor = new(0.6226415f, 0.6226415f, 0.6226415f, 0.5f);
        private Color highlightColor = new(.22f, .49f, .89f, 1f);

        void Awake()
        {
            i = this;
            animator = GetComponent<Animator>();
            ResetButtonColors();
        }

        private void OnEnable()
        {
            okButton.gameObject.SetActive(false);
            GameController.i.isControlSelection = true;
            highlightSelection(InputController.i.inputMode);
        }

        private void OnDisable()
        {
            GameController.i.isControlSelection = false;
        }

        public void onHide()
        {
            gameObject.SetActive(false);
        }

        public override void onHideHandler()
        {
            hidden?.Invoke();
        }

        public void setTapControlMethod()
        {
            highlightSelection(InputController.InputMode.Tap);
            InputController.i.inputMode = InputController.InputMode.Tap;
            InputController.i.tapControllers.SetActive(true);
        }

        public void setSwipeControlMethod()
        {
            highlightSelection(InputController.InputMode.Swipe);
            InputController.i.inputMode = InputController.InputMode.Swipe;
            InputController.i.tapControllers.SetActive(false);
        }

        public void setJoyStickControlMethod()
        {
            highlightSelection(InputController.InputMode.Joystick);
            InputController.i.inputMode = InputController.InputMode.Joystick;
            InputController.i.tapControllers.SetActive(false);
        }

        private void highlightSelection(InputController.InputMode mode)
        {
            ResetButtonColors();
            switch (mode)
            {
                case InputController.InputMode.Tap:
                    tapButton.color = highlightColor;
                    break;
                case InputController.InputMode.Swipe:
                    swipeButton.color = highlightColor;
                    break;
                case InputController.InputMode.Joystick:
                    joystickButton.color = highlightColor;
                    break;
            }

            if (mode != InputController.InputMode.Joystick)
            {
                okButton.gameObject.SetActive(true);
            }
        }

        private void ResetButtonColors()
        {
            tapButton.color = defaultColor;
            swipeButton.color = defaultColor;
            joystickButton.color = defaultColor;
        }

        public void confirmSelection()
        {
            unregisterPopup();
            animator.SetTrigger(Hide);
            GameController.i.showInstructionTutorial();
        }

        public override void onBackButtonHandler()
        {
            highlightSelection(InputController.i.inputMode);
        }

        public void showCaption(bool show)
        {
            registerPopup();
            settingsCaption.SetActive(show);
        }

        public void CloseInitialControls()
        {
            GameController.i.unpauseGame();
            FindAnyObjectByType<Timer>().enabled = true;
        }
    }
}