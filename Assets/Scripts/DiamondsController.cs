using UnityEngine.UI;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class DiamondsController : MonoBehaviour
    {
        public DiamondsModel diamondsModel;
        public Text diamondText;
        public Text TimerText;
        public Text ScoreText;
        public GameObject DiamondCounterContainer;
        public GameObject scoreCounterContainer;


        void Update()
        {
            if (GameModel.gameMode == GameModel.GameMode.Undefined)
            {
                DiamondCounterContainer.SetActive(false);
                diamondText.text = diamondsModel.getDisplayDiamonds();
            }
            else
            {
                DiamondCounterContainer.SetActive(true);
                diamondText.text = GameStats.i.runPickupDiamond.ToString();
            }
        }

        public void onClick()
        {
            if (GameController.i.devBuild)
            {
                diamondsModel.addDiamonds(100000);
            }
        }

        public void hideScoreCounter()
        {
            scoreCounterContainer.SetActive(false);
        }

        public void showScoreCounter()
        {
            if (GameModel.gameMode == GameModel.GameMode.Tournament)
            {
                TimerText.text = "02:00";

                Timer.instance.setTextUI(TimerText);
            }
            else
            {
                TimerText.text = "0";
            }

            scoreCounterContainer.SetActive(true);
        }
    }
}