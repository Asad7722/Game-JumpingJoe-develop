using UnityEngine;

namespace Games.JumpingJoe
{
    public class SettingsController : MonoBehaviour
    {
        public SettingsViewController settingsViewController;
        public Popup pausePopup;
        public GameOverController gameOverController;
        private static string ANIMP_PREF_STATE_KEY = "state";
        private static int ANIM_PREF_STATE_HIDE = 0;
        private static int ANIM_PREF_STATE_SHOW = 1;
        private Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Start()
        {
        }

        public void show()
        {
        }

        public void hide()
        {
        }

        public void open()
        {
            GameMenuController.playClickSound();
            if (pausePopup.gameObject.activeInHierarchy)
            {
                pausePopup.hidden += onPausePopupHideHandler;
                gameOverController.showSettingsPopup();
            }
            else
            {
                settingsViewController.show();
            }
        }

        private void onPausePopupHideHandler()
        {
            pausePopup.hidden -= onPausePopupHideHandler;
            settingsViewController.hidden += onSettingsViewHideHandler;
            settingsViewController.show();
        }

        void onSettingsViewHideHandler()
        {
            settingsViewController.hidden -= onSettingsViewHideHandler;
            gameOverController.showPause();
        }

        public void close()
        {
            GameMenuController.playClickSound();
            show();
        }
    }
}