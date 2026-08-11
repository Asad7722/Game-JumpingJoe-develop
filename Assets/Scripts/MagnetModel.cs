using UnityEngine;

namespace Games.JumpingJoe
{
    public class MagnetModel : MonoBehaviour
    {
        public static MagnetModel i;

        public SquareController squareController;

        private SkillsModel skillsModel;
        private float timer;

        void Awake()
        {
            if (!i)
            {
                i = this;
            }
        }

        void Start()
        {
            skillsModel = GetComponent<SkillsModel>();
        }

        void Update()
        {
            if (timer > 0 && Timer.instance.timerIsRunning)
            {
                timer = Mathf.Clamp(timer - Time.deltaTime, 0, skillsModel.getMagnetDuration());

                if (timer < IndicatorsController.START_BLINK_ANIMATION_TIME)
                {
                    GameController.i.indicatorsController.StartHideAnimation(IndicatorsController.IndicatorType.Magnet);
                }

                if (timer == 0)
                {
                    squareController.endMagnet();
                }
            }
        }

        public bool isActive()
        {
            return timer != 0;
        }

        public void startMagnet()
        {
            timer = skillsModel.getMagnetDuration();
            squareController.startMagnet();
        }

        public bool isMagnetActive()
        {
            return timer > 0;
        }
    }
}