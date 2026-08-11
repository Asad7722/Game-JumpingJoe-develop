using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class GameOverController : MonoBehaviour
    {
        public static GameOverController i;
        private int maxLives = 5;
        private int currentLives;
        private static string ANIM_PREF_STATE_KEY = "state";

        private enum AnimatorState
        {
            Hidden,
            ContinueGame,
            NormalStats,
            TimeStats,
            Pause
        }

        private Animator animator;
        public GameObject TournamentEndPanel;
        public Text ScoreTxt;
        public GameController gameController;
        public SettingsController settingsController;
        public TimeStatsController timeStatsController;
        public ScoreModel scoreModel;
        public Button shareButton;
        public bool prepareScreenshot = true;

        void Awake()
        {
            i = this;
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            TournamentEndPanel.SetActive(false);
            currentLives = maxLives;
        }

        public void EndGame()
        {
            gameController.pauseGame();
            showTournamentEndStats();
        }

        private void showTournamentEndStats()
        {
            Timer.instance.timerIsRunning = false;
            if (GameModel.gameMode == GameModel.GameMode.Tournament)
            {
                TournamentEndPanel.SetActive(true);
            }
        }

        private IEnumerator waitAndShow()
        {
            prepareScreenshot = true;
            yield return new WaitForSeconds(0.5f);
            showGameOverStats();
        }

        public void show()
        {
            StartCoroutine(waitAndShow());
        }

        private void showContinueGame()
        {
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.ContinueGame);
            AudioManager.i.PlayOneShot("woosh");
        }

        private void hideContinueGame()
        {
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.Hidden);
        }

        private void showGameOverStats()
        {
            AudioManager.i.PlayOneShot("woosh");
        }

        public void hideContinueShowStats()
        {
            hideContinueGame();
            showGameOverStats();
        }

        public void continueGameForVideo()
        {
            playClickSound();
            hideContinueGame();
            gameController.continueGameForVideo();
        }

        public void continueGameForDiamonds()
        {
            playClickSound();
            if (gameController.canContinueForDiamonds())
            {
                hideContinueGame();
                gameController.continueGameForDiamonds();
                GameStats.i.runContinueGameUsed = GameStats.CONTINUE_USED_DIAMONDS;
            }
            else
            {
                gameController.showBuyDiamondsPopup(0, QuickBuy.Reason.ContinueGame);
            }
        }

        public void continueGameForFree()
        {
            GameStats.i.runContinueGameUsed = GameStats.CONTINUE_USED_PREMIUM;
            playClickSound();
            hideContinueGame();
            gameController.continueGame();
        }

        public void backToMenu()
        {
#if !GO4_CORE_APP
            gameController.restartGame(GameModel.GameMode.Undefined);
#endif
        }

        public void restartGame()
        {
            gameController.restartGame(GameModel.gameMode);
        }

        private void playClickSound()
        {
            AudioManager.i.PlaySound("click");
        }

        public void showHighscoreLabel()
        {
            animator.SetInteger("highscore_state", 1);
        }

        public void showPause()
        {
            TutorialManager.i.StopTutorialLoop();
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.Pause);
            gameController.pauseGame();
            AudioManager.i.PlayOneShot("woosh");
        }

        public void hidePause()
        {
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.Hidden);
            gameController.unpauseGame();
            settingsController.hide();
        }

        public void hidePauseGameEnd()
        {
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.Hidden);
        }

        public void showSettingsPopup()
        {
            GameMenuController.playClickSound();
            animator.SetInteger(ANIM_PREF_STATE_KEY, (int)AnimatorState.Hidden);
        }

        public void setGameStarted()
        {
            animator.SetBool("game_started", true);
        }
    }
}