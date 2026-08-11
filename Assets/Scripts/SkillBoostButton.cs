using UnityEngine;

namespace Games.JumpingJoe
{
    public class SkillBoostButton : MonoBehaviour
    {
        public GameObject boostButton;
        public GameObject clockButton;

        void Update()
        {
        }

        public void onBoostClick()
        {
            GameMenuController.playClickSound();
            SkillsController.i.onBoostSkillPopupClick();
        }
    }
}