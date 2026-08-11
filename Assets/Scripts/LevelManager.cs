using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class LevelManager : MonoBehaviour, IDestroyObject
    {
        public delegate void LevelManagerDelegate();

        public LevelManagerDelegate updateLevelStats;

        public int fakeXpValue = 1;

        public static LevelManager i;
        public int maxLevel = 50;
        public float levelFactor = 1.4143f;

        public List<LevelModel> levels;
        public static Dictionary<int, LevelModel> levelById = new();

        public List<RewardSetModel> rewardSets;

        private int currentXp;
        private LevelModel currentLevel;
        private LevelModel nextLevel;

        private int giveLevelReward;

        [HideInInspector] public bool isClaimMissionFinished = true;
        [HideInInspector] public bool buttonsLocked;

        public RewardModel specialReward;

        public int CurrentXp
        {
            get { return currentXp; }
            set
            {
                currentXp = value;
                Prefs.saveXp(currentXp);
            }
        }

        public LevelModel CurrentLevel
        {
            get { return currentLevel; }
            set { currentLevel = value; }
        }

        void Awake()
        {
            if (!i)
            {
                i = this;
#if !GO4_CORE_APP
                DontDestroyOnLoad(this);
#endif
                PrepareLevelDictionary();

                currentXp = Prefs.loadXp();
                FindCurrentLevelDefinition();
                FindNextLevelDefinition();
                giveLevelReward = Prefs.loadGiveLevelReward();
            }
        }

        public float GetActualXp()
        {
            return (float)(Mathf.Min(levels[levels.Count - 1].xp, currentXp - currentLevel.xp));
        }

        public float GetNextXp()
        {
            return (float)(nextLevel.xp - currentLevel.xp);
        }

        private void PrepareLevelDictionary()
        {
            for (int i = 0; i < levels.Count; i++)
            {
                if (!levelById.ContainsKey(levels[i].levelNo))
                {
                    levelById.Add(levels[i].levelNo, levels[i]);
                }
            }
        }

        private void FindCurrentLevelDefinition()
        {
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i].xp <= currentXp)
                {
                    currentLevel = levels[i];
                }
                else
                {
                    break;
                }
            }
        }

        private void FindNextLevelDefinition()
        {
            if (currentLevel.levelNo == maxLevel)
            {
                nextLevel = currentLevel;
            }
            else
            {
                nextLevel = levelById[currentLevel.levelNo + 1];
            }
        }

        LevelModel lastLevelModel;

        public void AddXp(int xp, ref bool levelUp)
        {
            lastLevelModel = currentLevel;
            CurrentXp = currentXp + xp;

            FindCurrentLevelDefinition();
            if (lastLevelModel != currentLevel)
            {
                FindNextLevelDefinition();
                levelUp = true;
                BookLevelReward(currentLevel.levelNo);
            }
        }

        public void BookLevelReward(int levelNo)
        {
            Prefs.saveGiveLevelReward(levelNo);
            giveLevelReward = levelNo;
        }

        public void UnBookLevelReward()
        {
            BookLevelReward(0);
        }


        public void Clean()
        {
            levelById.Clear();
        }

        public RewardSetModel GetRewardSetById(int id)
        {
            for (int i = 0; i < rewardSets.Count; i++)
            {
                if (rewardSets[i].setId == id)
                {
                    return rewardSets[i];
                }
            }

            return null;
        }

        #region EDITOR FUNCTIONS

        public void AddFakeXP()
        {
            bool fakeFlag = false;
            AddXp(fakeXpValue, ref fakeFlag);
        }

        public void GenerateLevels()
        {
            levels.Clear();
            for (int i = 1; i <= maxLevel; i++)
            {
                int xp = Mathf.FloorToInt((float)(Mathf.Pow(i, 2)) / Mathf.Pow(levelFactor, 2));

                levels.Add(new LevelModel(xp, i));
            }
        }

        public void RegenerateXp()
        {
            for (int i = 0; i <= maxLevel; i++)
            {
                int xp = Mathf.FloorToInt((float)(Mathf.Pow((i + 1), 2)) / Mathf.Pow(levelFactor, 2));
                if (i >= levels.Count)
                {
                    levels.Add(new LevelModel(xp, (i + 1)));
                }
                else
                {
                    levels[i].xp = xp;
                }
            }


            for (int i = 1; i <= levels.Count; i++)
            {
                int xp = Mathf.FloorToInt((float)(Mathf.Pow(i, 2)) / Mathf.Pow(levelFactor, 2));

                levels[i - 1].xp = xp;
            }
        }

        public void DeleteAllLevels()
        {
            levels.Clear();
        }

        #endregion
    }
}