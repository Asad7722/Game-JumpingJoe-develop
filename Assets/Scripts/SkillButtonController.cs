using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class SkillButtonController : MonoBehaviour
    {
        public SkillsModel.Skills skill;

        public Color onColor;
        public Color offColor;
        public Color boostActiveColor;
        [SerializeField] private Slider upgradeSlider;
        public Image[] levelImage;
        public Animator[] levelAnim;
        public Image upgradeImage;

        public Text costText;

        public GameObject upgradeButton;
        public GameObject maxedLabel;
        public GameObject tooltipContainer;

        void Update()
        {
            if (Input.GetMouseButtonDown(0) && tooltipContainer.activeInHierarchy)
            {
                tooltipContainer.SetActive(false);
            }

            updateLevel();
            updateBoost();
            updateUpgrade();
        }

        private void updateBoost()
        {
            if (SkillsModel.i.IsBoostActive())
            {
                levelImage[SkillsModel.i.getSkillDef(skill).getLevel() - 1].color = boostActiveColor;
                levelAnim[SkillsModel.i.getSkillDef(skill).getLevel() - 1].SetInteger("state", 2);
            }
            else
            {
                levelImage[SkillsModel.i.getSkillDef(skill).getLevel()].color = offColor;
                levelAnim[SkillsModel.i.getSkillDef(skill).getLevel()].SetInteger("state", 0);
            }
        }

        public void updateUpgrade()
        {
            if (SkillsModel.i.isMaxed(skill))
            {
                upgradeButton.SetActive(false);
                maxedLabel.SetActive(true);
            }
            else
            {
                upgradeButton.SetActive(true);
                maxedLabel.SetActive(false);
                upgradeImage.color = SkillsController.i.haveDiamonds(skill) ? onColor : offColor;
            }
        }

        public void updateLevel()
        {
            SkillsModel.SkillDef skillDef = SkillsModel.i.getSkillDef(skill);
            int level = skillDef.getRealLevel();


            float maxLevel = SkillsModel.i.GetMaxSkillLevel(skill);
            float sliderValue = level / maxLevel;
            upgradeSlider.value = sliderValue;


            costText.text = SkillsModel.i.getUpgradeCost(skill).ToString();
        }

        public void onUpgradeClick()
        {
            GameMenuController.playClickSound();
            SkillsController.i.selectSkill(this);
            SkillsController.i.upgradeCurrentSkill();
        }

        public void onSkillIconClick()
        {
            GameMenuController.playClickSound();
            tooltipContainer.SetActive(true);
        }
    }
}