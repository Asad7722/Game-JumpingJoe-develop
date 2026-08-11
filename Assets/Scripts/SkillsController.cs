using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class SkillsController : BackViewBehaviour
    {
        public static SkillsController i;
        private static string ANIMATION_SHOW_KEY = "show";
        private static string ANIMATION_BOOST_BUTTON_STATE_KEY = "boost_button_state";
        private static int ANIMATION_BOOST_BUTTON_STATE_DIAMONDS_ON = 2;
        private static int ANIMATION_BOOST_BUTTON_STATE_DIAMONDS_OFF = 3;
        private SkillsModel.Skills currentSkill;
        private Animator animator;
        public string expiresInHoursFormat;
        public string expiresInMinutesFormat;
        public string expiresInSecondsFormat;
        public Text expiresInText;

        void Awake()
        {
            i = this;
            animator = GetComponent<Animator>();
        }

        public void showSkills()
        {
            registerView();
            animator.SetBool(ANIMATION_SHOW_KEY, true);
        }

        public override void onBackButtonHandler()
        {
            GameMenuController.playClickSound();
            unregisterView();
            animator.SetBool(ANIMATION_SHOW_KEY, false);
            GameController.i.menuController.showMainMenu();
        }

        public void selectSkill(SkillButtonController currentSkillButton = null)
        {
            currentSkill = currentSkillButton.skill;
        }

        private void showPowerUpPopup()
        {
            animator.SetBool("show_power_up_popup", true);
        }

        private void hidePowerUpPopup()
        {
            animator.SetBool("show_power_up_popup", false);
        }

        private void powerUpSkills()
        {
            SkillsModel.i.powerUpSkills();
        }

        public void onBoostForVideoClick()
        {
            GameMenuController.playClickSound();
            hidePowerUpPopup();
        }

        public void boostForVideoResult()
        {
            if (!SkillsModel.i.IsBoostActive())
            {
                powerUpSkills();
            }
        }

        public void onBoostForDiamondsClick()
        {
            GameMenuController.playClickSound();
            hidePowerUpPopup();
            if (!SkillsModel.i.IsBoostActive())
            {
                int cost = SkillsModel.i.GetPowerUpCost();
                if (DiamondsModel.i.haveDiamonds(cost))
                {
                    DiamondsModel.i.removeDiamonds(cost);
                    powerUpSkills();
                    AudioManager.i.PlayOneShot("cash_register");
                }
                else
                {
                    GameController.i.showBuyDiamondsPopup(0, QuickBuy.Reason.PowerUpSkill);
                }
            }
        }

        public void onBoostSkillPopupClick()
        {
            if (!SkillsModel.i.IsBoostActive())
            {
                updateBoostPopupState(SkillsModel.i.GetPowerUpCost());
                showPowerUpPopup();
            }
        }

        private void updateBoostPopupState(int cost)
        {
            int state = ANIMATION_BOOST_BUTTON_STATE_DIAMONDS_OFF;
            if (DiamondsModel.i.haveDiamonds(cost))
            {
                state = ANIMATION_BOOST_BUTTON_STATE_DIAMONDS_ON;
            }

            animator.SetInteger(ANIMATION_BOOST_BUTTON_STATE_KEY, state);
        }

        void Update()
        {
            if (SkillsModel.i.IsBoostActive())
            {
                System.TimeSpan ts = SkillsModel.i.GetBoostExpiresIn();
                if (ts.Hours > 0)
                {
                    expiresInText.text = string.Format(expiresInHoursFormat, ts.Hours, ts.Minutes);
                }
                else if (ts.Minutes > 0)
                {
                    expiresInText.text = string.Format(expiresInMinutesFormat, ts.Minutes, ts.Seconds);
                }
                else
                {
                    expiresInText.text = string.Format(expiresInSecondsFormat, ts.Seconds);
                }
            }
        }

        public void onPowerUpSkillPopupHideClick()
        {
            GameMenuController.playClickSound();
            hidePowerUpPopup();
        }

        public int availableUpgradeCount(params SkillsModel.Skills[] skills)
        {
            int count = 0;
            foreach (SkillsModel.Skills skill in skills)
            {
                if (SkillsModel.i.isMaxed(skill) == false && haveDiamonds(skill) == true)
                {
                    count++;
                }
            }

            return count;
        }

        public bool haveDiamonds(SkillsModel.Skills currentSkill)
        {
            int cost = SkillsModel.i.getUpgradeCost(currentSkill);
            return DiamondsModel.i.haveDiamonds(cost);
        }

        public void upgradeCurrentSkill()
        {
            if (!SkillsModel.i.isMaxed(currentSkill))
            {
                int cost = SkillsModel.i.getUpgradeCost(currentSkill);
                if (DiamondsModel.i.haveDiamonds(cost))
                {
                    AudioManager.i.PlayOneShot("cash_register");
                    DiamondsModel.i.removeDiamonds(cost);
                    SkillsModel.i.upgradeSkill(currentSkill);
                    SkillsModel.SkillDef skillDef = SkillsModel.i.getSkillDef(currentSkill);
                }
                else
                {
                    GameController.i.showBuyDiamondsPopup(cost, QuickBuy.Reason.UnlockSkill);
                }
            }
        }
    }
}