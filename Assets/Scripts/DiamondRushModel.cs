using UnityEngine;

namespace Games.JumpingJoe
{
    [RequireComponent(typeof(SkillsModel))]
    public class DiamondRushModel : MonoBehaviour
    {
        public static DiamondRushModel i;

        private float timer;

        void Awake()
        {
            if (!i)
            {
                i = this;
            }
        }

        void Update()
        {
            if (isEffectActive() && Timer.instance.timerIsRunning)
            {
                timer = Mathf.Clamp(timer - Time.deltaTime, 0, SkillsModel.i.getDiamondRushDuration());
                if (timer < IndicatorsController.START_BLINK_ANIMATION_TIME)
                {
                    GameController.i.indicatorsController.StartHideAnimation(
                        IndicatorsController.IndicatorType.GoldRush);
                }
            }
            else
            {
                GameController.i.indicatorsController.HideIndicator(IndicatorsController.IndicatorType.GoldRush);
            }
        }

        public void startEffect()
        {
            timer = SkillsModel.i.getDiamondRushDuration();
        }

        public bool isEffectActive()
        {
            return timer > 0;
        }
    }
}