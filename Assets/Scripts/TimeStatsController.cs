using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class TimeStatsController : Popup
    {
        public string distanceFormat;
        public string bestFormat;
        public Color colorPositive;
        public Color colorNormal;

        public Text distanceText;
        public Text timeText;
        public GameController gameController;
        public GameOverController gameOverController;
        public ScoreModel scoreModel;
        public TimeModel timeModel;
        public TimeStatsCheckpoint[] checkpoints;

        public void backToMenu()
        {
            unregisterPopup();
            gameOverController.backToMenu();
        }

        public void restartGame()
        {
            unregisterPopup();
            gameOverController.restartGame();
        }

        public override void onBackButtonHandler()
        {
            backToMenu();
        }

        public void show()
        {
            registerPopup();
            distanceText.text = string.Format("Total Time", GameModel.colorToHex(colorNormal),
                gameController.getCurrentLine());
            timeText.text = gameController.getRunTimerText();

            for (int i = 0; i < checkpoints.Length; i++)
            {
                int lineNumber = TimeCheckpoint.mainCheckpointLines[i];
                checkpoints[i].setStats(
                    timeModel.getMainCheckpointTime(lineNumber),
                    timeModel.getMainCheckpointBestTime(lineNumber));
            }
        }
    }
}