using UnityEngine;

namespace Games.JumpingJoe
{
    public class GameModel : MonoBehaviour
    {
        public enum GameMode
        {
            Undefined,
            Tournament
        }

        public static readonly int LINES_PER_CHECKPOINT = 10;
        public static readonly int TIME_ADD_PER_SCORE = 60;
        public static readonly int TIME_ADDED_VALUE = 5;
        public static readonly int LINES_PER_SCORE = 10;
        public static readonly float FORK_CHANCE = 0.1f;

        public static readonly int ZOOM_MINIMUM_DISTANCE = 20;

        public static readonly int BRICK_NONE = 0;
        public static readonly int BRICK_NORMAL = 1;
        public static readonly int BRICK_SPIKE = 2;
        public static readonly int BRICK_MOVING_SPIKE = 3;

        public static readonly float CONTINUE_COST_MULTIPLIER = 0.5f;

        public static GameMode gameMode = GameMode.Undefined;

        public static string formatTimer(float timer)
        {
            if (timer == 0)
            {
                return "-";
            }

            var ts = System.TimeSpan.FromSeconds(timer);
            var milis = Mathf.FloorToInt(ts.Milliseconds / 10);
            return string.Format("{0:00}:{1:00}.{2:00}",
                (int)ts.TotalMinutes,
                ts.Seconds,
                milis);
        }

        public static string formatTimerShort(float timer)
        {
            if (timer == 0)
            {
                return "-";
            }

            var ts = System.TimeSpan.FromSeconds(timer);
            var milis = Mathf.FloorToInt(ts.Milliseconds / 10);
            if (ts.Minutes > 0)
            {
                return $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}.{milis:00}";
            }

            return $"{ts.Seconds:00}.{milis:00}";
        }

        public static bool isUndefinedGame()
        {
            return gameMode == GameMode.Undefined;
        }

        public static bool isTournamentGame()
        {
            return gameMode == GameMode.Tournament;
        }

        public static string colorToHex(Color32 color)
        {
            var hex = "#" + color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
            return hex;
        }

        public static void shuffleArray<T>(T[] arr)
        {
            if (arr is not { Length: > 1 })
            {
                return;
            }

            for (var i = arr.Length - 1; i > 0; i--)
            {
                var r = AutoRandom.Range(0, i + 1);
                (arr[i], arr[r]) = (arr[r], arr[i]);
            }
        }

        public static long getCurrentTimestamp()
        {
            return (long)(System.DateTime.Now.ToUniversalTime() - new System.DateTime(1970, 1, 1)).TotalSeconds;
        }
    }
}