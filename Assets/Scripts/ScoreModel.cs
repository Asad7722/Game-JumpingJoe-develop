using UnityEngine;

namespace Games.JumpingJoe
{
    public class ScoreModel : MonoBehaviour
    {
        public static ScoreModel i;

        public int score;
        public int scoreCheck = 666;

        private int? highscoreNormal;
        private int? highscoreHard;

        private int jumpingJoePlayerScore;

        public int JumpingJoePlayerScore
        {
            get { return jumpingJoePlayerScore; }
            set
            {
                jumpingJoePlayerScore = Mathf.Max(0, value); // Prevent negative scores
            }
        }

        void Awake()
        {
            i = this;
        }

        public int getScore()
        {
            return score;
        }

        public void addScore(int amount)
        {
            score += amount;
            scoreCheck += amount;
            checkHighscore(score, GameModel.gameMode);
        }

        public void MinusScore(int amount)
        {
            score -= amount;
            scoreCheck -= amount;
            checkHighscore(score, GameModel.gameMode);
        }

        private bool checkHighscore(int score, GameModel.GameMode gameMode)
        {
            int highscore = getHighscore(gameMode);
            if (score > highscore)
            {
                setHighscore(score, gameMode);
                return true;
            }

            return false;
        }

        public int getHighscore()
        {
            return getHighscore(GameModel.gameMode);
        }

        public bool isHighscore()
        {
            return getScore() >= getHighscore();
        }

        public int getHighscore(GameModel.GameMode gameMode)
        {
            return 0;
        }

        private void setHighscore(int score, GameModel.GameMode gameMode)
        {
            saveHighscore(score, gameMode);
        }

        private int loadHighscore(GameModel.GameMode gameMode)
        {
            return Prefs.loadHighscore(gameMode);
        }

        private void saveHighscore(int score, GameModel.GameMode gameMode)
        {
            Prefs.saveHighscore(gameMode, score);
        }
    }
}