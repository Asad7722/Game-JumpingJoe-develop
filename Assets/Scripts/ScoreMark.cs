using UnityEngine;

namespace Games.JumpingJoe
{
    public class ScoreMark : MonoBehaviour
    {
        private GameController game;
        private ScoreModel scoreModel;
        private TextMesh text;

        void Start()
        {
            GameObject gameController = GameObject.Find("GameController");
            game = gameController.GetComponent<GameController>();
            scoreModel = gameController.GetComponent<ScoreModel>();
            text = GetComponent<TextMesh>();
        }

        void Update()
        {
            int score = int.Parse(text.text);
            byte alpha = (byte)(scoreModel.getScore() >= score ? 255 : 64);
            Color32 currentForeground = game.getCurrentPalette().foreground;
            currentForeground.a = alpha;
            text.color = currentForeground;
        }
    }
}