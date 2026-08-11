using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class LevelUpView : Popup
    {
        public static LevelUpView i;

        public delegate void LevelUpViewDelegate();

        public LevelUpViewDelegate closed;

        public Animator animator;
        public Transform starTransform;
        public Transform effectTransform;

        public float starRotationSpeed = 2.0f;

        public Text reachedLevelText;
        public Text rewardValueText;

        public GameObject backButton;
        public GameObject shareButton;

        private LevelModel levelModel;
        private RewardModel rewardModel;

        public bool isShown;

        public GameObject diamondRewardContainer;
        public GameObject specialRewardContainer;
        public Image specialRewardImage;
        public Text specialRewardText;
        private RewardObject rewardObject;

        void Awake()
        {
            i = this;
        }

        public void show(LevelModel levelModel, float delay)
        {
            this.levelModel = levelModel;

            getCurrentReward();
            setupView();

            StartCoroutine(showWithDelay(delay));
        }

        private void getCurrentReward()
        {
            rewardModel = levelModel.rewards[0];

            if (!rewardModel.rewardType.Equals(RewardType.DIAMONDS))
            {
                bool showSpecialReward = false;
                rewardObject = rewardModel.GetRewardItem(ref showSpecialReward, rewardModel);

                if (showSpecialReward == true)
                {
                    rewardModel = LevelManager.i.specialReward;
                }
                else
                {
                    specialRewardImage.sprite = rewardObject.sprite;
                    specialRewardText.text = rewardObject.name;
                }
            }
        }

        private void setupView()
        {
            registerPopup();
            isShown = true;

            reachedLevelText.text = levelModel.levelNo.ToString();
            if (rewardModel.rewardType.Equals(RewardType.DIAMONDS))
            {
                diamondRewardContainer.SetActive(true);
                specialRewardContainer.SetActive(false);

                rewardValueText.text = (rewardModel == null) ? "" : rewardModel.rewardValue.ToString();
            }
            else
            {
                diamondRewardContainer.SetActive(false);
                specialRewardContainer.SetActive(true);

                specialRewardImage.sprite = rewardObject.sprite;
                specialRewardText.text = rewardObject.name;
            }
        }

        IEnumerator showWithDelay(float delay)
        {
            yield return new WaitForSeconds(delay);

            animator.SetBool("level_up_show", true);
            AudioManager.i.PauseMusic();
            AudioManager.i.PlaySound("mission_level_up");
            AudioManager.i.PlaySound("magic_dust", true);
        }

        public void onShareButtonClick()
        {
            GameMenuController.playClickSound();
            backButton.SetActive(false);
            shareButton.SetActive(false);

            GameMenuController.playClickSound();
        }


        public override void hide()
        {
            base.hide();

            AudioManager.i.StopSound("magic_dust");
            AudioManager.i.UnPauseMusic();

            GameMenuController.playClickSound();

            if (rewardModel.rewardType.Equals(RewardType.DIAMONDS))
            {
                DiamondsModel.i.addDiamonds(rewardModel.rewardValue);
            }

            LevelManager.i.UnBookLevelReward();

            animator.SetBool("level_up_show", false);
            isShown = false;

            if (closed != null)
            {
                closed();
            }
        }

        void Update()
        {
            if (isShown)
            {
                starTransform.Rotate(Vector3.back * Time.deltaTime * starRotationSpeed);
                effectTransform.Rotate(Vector3.forward * Time.deltaTime * starRotationSpeed);
            }
        }
    }
}