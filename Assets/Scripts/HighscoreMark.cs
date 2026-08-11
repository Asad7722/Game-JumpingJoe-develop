using UnityEngine;

namespace Games.JumpingJoe
{
    public class HighscoreMark : MonoBehaviour
    {
        public GameObject textGameObject;
        public GameObject lineGameObject;
        public TextMesh textMesh;

        private GameController game;
        private ScoreModel scoreModel;
        private TextMesh text;
        private LineRenderer line;

        void Start()
        {
            GameObject gameController = GameObject.Find("GameController");
            game = gameController.GetComponent<GameController>();
            scoreModel = gameController.GetComponent<ScoreModel>();
            text = textGameObject.GetComponent<TextMesh>();
            line = lineGameObject.GetComponent<LineRenderer>();
        }

        void Update()
        {
            bool isHighscore = scoreModel.isHighscore();
            byte alpha = (byte)(isHighscore ? 255 : 64);
            Color32 currentForeground = game.getCurrentPalette().foreground;
            Color32 color = new Color32(currentForeground.r, currentForeground.g, currentForeground.b, alpha);

            text.color = color;
            alpha = (byte)(isHighscore ? 128 : 64);
            color = new Color32(currentForeground.r, currentForeground.g, currentForeground.b, alpha);
            line.SetColors(color, color);
        }

        public void setTest(string newText)
        {
            textMesh.text = newText;
        }
    }
}