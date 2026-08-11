using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class BoostButton : MonoBehaviour
    {
        public BoostModel boostModel;
        public GameObject freeCaption;
        public Text freeCaptionText;
        public GameObject diamondsCaption;
        public Text diamondsCaptionText;
        public int availableLine = 10;

        private static string ANIM_TRIGGER_HIDE = "hide";

        private bool inputReceiver;

        public void run()
        {
            if (canShow())
            {
                show();
            }
        }

        private bool canShow()
        {
            return false;
        }

        private void show()
        {
            inputReceiver = true;
            showCaption();
            gameObject.SetActive(true);
        }

        private void showCaption()
        {
            showFreeCaption();
        }

        private void showFreeCaption()
        {
            diamondsCaption.SetActive(false);
        }

        private void showDiamondsCaption()
        {
            int boostCost = boostModel.getBoostCost();
            diamondsCaptionText.text = boostCost.ToString();
            freeCaption.SetActive(false);
            diamondsCaption.SetActive(true);
        }

        public void hide()
        {
            inputReceiver = false;
            GetComponent<Animator>().SetTrigger(ANIM_TRIGGER_HIDE);
        }

        public void onHideEnd()
        {
            gameObject.SetActive(false);
        }

        public void onClick()
        {
            if (!inputReceiver)
            {
                return;
            }


            onClickForFree();
        }

        private void onClickForFree()
        {
            boostModel.removeBoost(1);
            GameController.i.startBoost();
            GameStats.i.runUseBoost = true;
            hide();
        }

        private void onClickForDiamonds()
        {
            int boostCost = boostModel.getBoostCost();
            if (DiamondsModel.i.haveDiamonds(boostCost))
            {
                AudioManager.i.PlayOneShot("cash_register");
                DiamondsModel.i.removeDiamonds(boostCost);

                GameController.i.startBoost();
                GameStats.i.runUseBoost = true;
                hide();
            }
            else
            {
                GameController.i.showBuyDiamondsPopup(boostCost, QuickBuy.Reason.Boost);
            }
        }
    }
}