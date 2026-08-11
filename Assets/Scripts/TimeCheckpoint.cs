using System;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class TimeCheckpoint : MonoBehaviour
    {
        public static int[] mainCheckpointLines = { 50, 100, 150, 200, 300, 500 };

        public GameObject textGameObject;
        public GameObject lineGameObject;
        public ParticleSystem particles;

        private GameController game;
        private TimeModel timeModel;
        private TextMesh textMesh;
        private LineRenderer line;

        private float record;
        private string recordText;
        private int lineNumber;
        private bool reached;
        private bool isMainCheckpoint;

        void Start()
        {
            game = GameObject.Find("GameController").GetComponent<GameController>();
            timeModel = game.timeModel;
            textMesh = textGameObject.GetComponent<TextMesh>();
            line = lineGameObject.GetComponent<LineRenderer>();
        }

        public void setLine(int number, float record)
        {
            this.lineNumber = number;
            this.record = record;
            recordText = GameModel.formatTimer(record);
            if (Array.Exists(mainCheckpointLines, element => element == number))
            {
                isMainCheckpoint = true;
            }
        }

        [Obsolete]
        void Update()
        {
            Color32 currentForeground = game.getCurrentPalette().foreground;
            byte alpha = (byte)(lineNumber > game.getCurrentLine() ? 64 : 255);
            Color32 lineColor = new Color32(255, 255, 255, alpha);
            line.SetColors(lineColor, lineColor);

            if (lineNumber > game.getCurrentLine())
            {
                textMesh.text = (record == 0 ? game.getRunTimerText() : recordText);
                textMesh.color = new Color32(currentForeground.r, currentForeground.g, currentForeground.b, alpha);
            }
            else if (!reached)
            {
                if (particles != null)
                {
                    particles.Play();
                }

                Color32 textColor = new Color32(20, 180, 40, 255);
                reached = true;
                float runTimer = game.getRunTimer();
                float timeDiff = runTimer - record;

                string text = "";
                if (record != 0)
                {
                    if (timeDiff < 0)
                    {
                        text = "-" + GameModel.formatTimerShort(timeDiff);
                        timeModel.setTimeRecord(lineNumber, runTimer);
                    }
                    else
                    {
                        text = "+" + GameModel.formatTimerShort(timeDiff);
                        textColor = Color.red;
                    }
                }
                else
                {
                    text = GameModel.formatTimerShort(timeDiff);
                    timeModel.setTimeRecord(lineNumber, runTimer);
                }

                if (isMainCheckpoint)
                {
                    timeModel.setTimeForMainCheckpoint(lineNumber, runTimer);
                }

                textMesh.text = text;
                textMesh.color = textColor;
            }
        }
    }
}