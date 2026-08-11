using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class Timer : MonoBehaviour
    {
        public ObscuredFloat timeRemaining = 120;
        public bool timerIsRunning;

        public Text timeText;
        public static Timer instance;

        public GameObject timeUpPopupPrefab;

        public int TournamentScore;
        public int numberofDeaths;
        Action onTimeEnd;

        private void OnEnable()
        {
            timeRemaining = 120;
        }

        public void ResetTimer()
        {
            timeRemaining = 120;
            TournamentScore = 0;
            numberofDeaths = 0;
        }

        public void setTextUI(Text text)
        {
            timeText = text;
        }


        public void SetTimeEndEvent(Action action)
        {
            onTimeEnd = action;
        }

        private void Start()
        {
            if (instance == null)
            {
                instance = this;
#if !GO4_CORE_APP
                DontDestroyOnLoad(this);
#endif
            }

            SetTimeEndEvent(() => { GameOverController.i.EndGame(); });
        }

        void Update()
        {
            if (timerIsRunning && !GameController.i.isControlSelection)
            {
                if (timeText != null)
                {
                    timeText?.gameObject.SetActive(true);
                }

                if (timeRemaining > 0)
                {
                    timeRemaining -= Time.deltaTime;
                    DisplayTime(timeRemaining);
                }
                else
                {
                    timeRemaining = 0;
                    timerIsRunning = false;
                    
                    GameController.i.pauseGame();
                    if (timeUpPopupPrefab != null)
                    {
                        GameObject popupObject =
                            Instantiate(timeUpPopupPrefab, transform.position, Quaternion.identity);
                        TimeUpPopup timeUpPopup = popupObject.transform.GetChild(0).GetComponent<TimeUpPopup>();
                        if (timeUpPopup != null)
                        {
                            timeUpPopup.OnPopupComplete += HandlePopupComplete;
                        }
                    }
                }
            }
        }

        void DisplayTime(float timeToDisplay)
        {
            timeToDisplay += 1;
            float minutes = Mathf.FloorToInt(timeToDisplay / 60);
            float seconds = Mathf.FloorToInt(timeToDisplay % 60);
            if (timeText != null)
                timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private void HandlePopupComplete()
        {
            onTimeEnd?.Invoke();
        }
    }
}