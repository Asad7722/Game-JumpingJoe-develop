using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class TimeModel : MonoBehaviour
    {
        [Serializable]
        public class TimeRecordWrapper
        {
            public LineTime[] records;
        }

        [Serializable]
        public class LineTime
        {
            public int line;
            public float time;

            public LineTime(int line, float time)
            {
                this.line = line;
                this.time = time;
            }
        }

        private Dictionary<int, LineTime> timeRecords = new();
        private SortedList<int, LineTime> mainCheckpointsTime = new();

        void Start()
        {
            loadTimeRecords();
        }

        private void loadTimeRecords()
        {
            string rawRecords = Prefs.loadTimeRecords();
            TimeRecordWrapper timeRecordWrapper = JsonUtility.FromJson<TimeRecordWrapper>(rawRecords);
            if (timeRecordWrapper.records != null)
            {
                foreach (LineTime record in timeRecordWrapper.records)
                {
                    setTimeRecord(record.line, record.time);
                }
            }
        }

        public void saveTimerRecords()
        {
            TimeRecordWrapper timeRecordWrapper = new TimeRecordWrapper();
            LineTime[] records = new LineTime[timeRecords.Count];
            timeRecords.Values.CopyTo(records, 0);
            timeRecordWrapper.records = records;

            string rawRecords = JsonUtility.ToJson(timeRecordWrapper);
            Prefs.saveTimeRecords(rawRecords);
        }

        public float getTimeRecord(int lineNumber)
        {
            return (float)(timeRecords.ContainsKey(lineNumber) ? timeRecords[lineNumber].time : 0);
        }

        public void setTimeRecord(int lineNumber, float time)
        {
            timeRecords[lineNumber] = new LineTime(lineNumber, time);
        }

        public void setTimeForMainCheckpoint(int lineNumber, float time)
        {
            mainCheckpointsTime.Add(lineNumber, new LineTime(lineNumber, time));
        }

        public SortedList<int, LineTime> getMainCheckpointsTime()
        {
            return mainCheckpointsTime;
        }

        public float getMainCheckpointTime(int lineNumber)
        {
            if (mainCheckpointsTime.ContainsKey(lineNumber))
            {
                return mainCheckpointsTime[lineNumber].time;
            }
            else
            {
                return 0;
            }
        }

        public float getMainCheckpointBestTime(int lineNumber)
        {
            if (timeRecords.ContainsKey(lineNumber))
            {
                return timeRecords[lineNumber].time;
            }
            else
            {
                return 0;
            }
        }
    }
}