using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class QuickBuy : Popup
    {
        public static QuickBuy i;

        public enum Reason
        {
            None,
            UnlockMode,
            UnlockSkill,
            UnlockItem,
            ContinueGame,
            Boost,
            PowerUpSkill,
        }

        public Text pack0Price;
        public Text pack1Price;
        public Text pack2Price;
        public Text pack3Price;
        public Text pack4Price;

        public GameObject pack0;
        public GameObject pack1;
        public GameObject pack2;
        public GameObject pack3;

        private static string ANIMATION_FADE_KEY = "fade";

        private Animator animator;

        private Reason reason = Reason.None;
        private int neededDiamonds;

        void Awake()
        {
            i = this;
            animator = GetComponent<Animator>();
        }

        void Start()
        {
            setupPrices();
        }

        public void onHide()
        {
            gameObject.SetActive(false);
        }

        public override void hide()
        {
            base.hide();
            animator.SetTrigger("hide");


            reason = Reason.None;
        }

        public void show(int neededDiamonds, Reason reason)
        {
            registerPopup();

            this.reason = reason;
            this.neededDiamonds = neededDiamonds;
            int realNeed = neededDiamonds - DiamondsModel.i.diamonds;

            if (neededDiamonds == 0)
            {
                pack0.SetActive(true);
                pack1.SetActive(false);
                pack2.SetActive(false);
                pack3.SetActive(false);
            }
            else if (realNeed <= 5000)
            {
                pack0.SetActive(false);
                pack1.SetActive(true);
                pack2.SetActive(false);
                pack3.SetActive(false);
            }
            else if (realNeed <= 15000)
            {
                pack0.SetActive(false);
                pack1.SetActive(false);
                pack2.SetActive(true);
                pack3.SetActive(false);
            }
            else if (realNeed <= 40000)
            {
                pack0.SetActive(false);
                pack1.SetActive(false);
                pack2.SetActive(false);
                pack3.SetActive(true);
            }

            if (reason == Reason.ContinueGame)
            {
                ContinueGameController.i.paused = true;
            }
            else if (reason == Reason.Boost)
            {
                GameController.i.pauseGame();
            }
        }

        private void setupPrices()
        {
        }

        public bool haveReason()
        {
            return reason != Reason.None;
        }

        public void paymentSuccess()
        {
            switch (reason)
            {
                case Reason.UnlockMode:


                    break;
                case Reason.Boost:
                    break;
                case Reason.ContinueGame:
                    ContinueGameController.i.show();
                    GameOverController.i.continueGameForFree();
                    break;
                case Reason.UnlockItem:
                    CustomizeCharacterButton.i.enable(neededDiamonds);
                    CustomizeCharacterController.i.updateCurrentSelectors();
                    break;
                case Reason.PowerUpSkill:
                case Reason.UnlockSkill:
                    SkillsModel.i.loadSkills();
                    break;
            }

            hide();
        }

        public void paymentFailure()
        {
            animator.SetBool(ANIMATION_FADE_KEY, false);
        }
    }
}