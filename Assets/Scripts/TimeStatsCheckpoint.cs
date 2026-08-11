using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class TimeStatsCheckpoint : MonoBehaviour
    {
        public TimeStatsController timeStatsController;
        public Text flagText;
        public Text timeText;
        public Text bestTimeText;

        public void setStats(float time, float best)
        {
            timeText.text = GameModel.formatTimer(time);
            bestTimeText.text = string.Format(timeStatsController.bestFormat, GameModel.formatTimer(best));
            if (best == 0)
            {
                bestTimeText.gameObject.SetActive(false);
            }
            else if (time == best)
            {
                timeText.color = timeStatsController.colorPositive;
                flagText.color = timeStatsController.colorPositive;
            }
            else if (time > 0)
            {
                flagText.color = timeStatsController.colorNormal;
                timeText.color = timeStatsController.colorNormal;
            }
        }
    }
}