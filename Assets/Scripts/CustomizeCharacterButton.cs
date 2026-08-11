namespace Games.JumpingJoe
{
    using UnityEngine;
    using UnityEngine.UI;

    public class CustomizeCharacterButton : MonoBehaviour
    {
        public static CustomizeCharacterButton i;

        public Text costText;
        public Button button;

        private static string PARAM_STATE = "state";
        private static int STATE_HIDDEN = 0;
        private static int STATE_ON = 1;
        private static int STATE_OFF = 2;

        private Animator animator;

        public void Start()
        {
            animator = GetComponent<Animator>();
        }

        void Awake()
        {
            if (costText)
            {
                i = this;
            }
        }

        public void hide()
        {
            button.interactable = false;
            animator.SetInteger(PARAM_STATE, STATE_HIDDEN);
        }

        public void disable(int cost)
        {
            button.interactable = true;
            animator.SetInteger(PARAM_STATE, STATE_OFF);
            setCost(cost);
        }

        public void enable(int cost)
        {
            button.interactable = true;
            animator.SetInteger(PARAM_STATE, STATE_ON);
            if (cost >= 0)
            {
                setCost(cost);
            }
        }

        private void setCost(int cost)
        {
            costText.text = cost.ToString();
        }
    }
}