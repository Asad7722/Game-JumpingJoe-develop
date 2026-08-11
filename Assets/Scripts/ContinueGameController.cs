using UnityEngine;

namespace Games.JumpingJoe
{
    public class ContinueGameController : Popup
    {
        public static ContinueGameController i;

        public int countdownValue = 5;
        [Space(10)] public GameController gameController;
        public GameOverController gameOverController;
        [Space(10)] public Color colorPositive;
        public Color colorNegative;

        public bool paused;

        private float counter;

        public void show()
        {
            registerPopup();

            counter = countdownValue;
        }


        void UpdateButtonViews(bool isAdReady)
        {
        }

        void Awake()
        {
            i = this;
        }

        public override void onBackButtonHandler()
        {
            GameOverController.i.hideContinueShowStats();
        }

        public override void hide()
        {
            unregisterPopup();
        }


        public void continueGameForDiamonds()
        {
            AudioManager.i.PlayOneShot("cash_register");
            gameOverController.continueGameForDiamonds();
        }

        public void continueGameForVideo()
        {
            gameOverController.continueGameForVideo();
        }

        public void continueGameForFree()
        {
            gameOverController.continueGameForFree();
        }
    }
}