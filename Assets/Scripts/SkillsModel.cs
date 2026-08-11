using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class SkillsModel : MonoBehaviour
    {
        public static SkillsModel i;


        public static int shieldDurability;

        public enum Skills
        {
            Shield,
            Boost,
            Zoom,
            Magnet,
            GoldRush,
            Bomb,
            Backpack
        }

        public int powerUpCost;
        public int boostDurationMinutes;
        public long boostTimestamp;

        public float diamondProbability;
        public float bombProbability;
        public float magnetProbability;
        public float diamondRushProbability;
        public float helmetProbability;

        public Dictionary<Skills, SkillDef> skillDefs;

        public SkillDef shieldSkillDef;
        public SkillDef boostSkillDef;
        public SkillDef zoomSkillDef;
        public SkillDef magnetSkillDef;
        public SkillDef goldRushSkillDef;
        public SkillDef bombSkillDef;
        public SkillDef backpackSkillDef;

        [System.Serializable]
        public class SkillDef
        {
            public int? level;
            public string name;
            public string description;
            public SkillLevelDef[] levels;


            public int getLevel()
            {
                return level.GetValueOrDefault(0);
            }

            public int getRealLevel()
            {
                return SkillsModel.i.IsBoostActive() ? getLevel() - 1 : getLevel();
            }
        }

        [System.Serializable]
        public class SkillLevelDef
        {
            public int cost;
            public float value;

            public int getIntValue()
            {
                return (int)Mathf.Round(value);
            }

            public float getFloatValue()
            {
                return value;
            }
        }

        void Awake()
        {
            i = this;
        }

        public void SetMaxLevelsForThreeSkills()
        {
            int maxBoostLevel = boostSkillDef.levels[boostSkillDef.levels.Length - 1].getIntValue();
            int maxZoomLevel = zoomSkillDef.levels[zoomSkillDef.levels.Length - 1].getIntValue();
            int maxMagnetLevel = magnetSkillDef.levels[magnetSkillDef.levels.Length - 1].getIntValue();
            int maxGoldRushLevel = goldRushSkillDef.levels[goldRushSkillDef.levels.Length - 1].getIntValue();
            int maxBoombLevel = bombSkillDef.levels[bombSkillDef.levels.Length - 1].getIntValue();


            shieldSkillDef.level = shieldSkillDef.levels[shieldSkillDef.levels.Length - 1].getIntValue();
            boostSkillDef.level = maxBoostLevel;
            zoomSkillDef.level = maxZoomLevel;
            magnetSkillDef.level = maxMagnetLevel;
            goldRushSkillDef.level = maxGoldRushLevel;
            bombSkillDef.level = maxBoombLevel;

            saveSkills();
        }

        public void ResetSkillLevelsToInitial()
        {
            boostSkillDef.level = shieldSkillDef.level =
                shieldSkillDef.levels[shieldSkillDef.levels.Length - 1].getIntValue();
            zoomSkillDef.level = zoomSkillDef.levels[0].getIntValue();
            magnetSkillDef.level = magnetSkillDef.levels[0].getIntValue();
            goldRushSkillDef.level = goldRushSkillDef.levels[0].getIntValue();
            bombSkillDef.level = bombSkillDef.levels[0].getIntValue();
            backpackSkillDef.level = backpackSkillDef.levels[0].getIntValue();


            saveSkills();
        }

        public void SetMaxLevelsForRandomThreeSkills()
        {
            ResetSkillLevelsToInitial();
            List<SkillDef> skills = new List<SkillDef>
                { boostSkillDef, zoomSkillDef, magnetSkillDef, goldRushSkillDef, bombSkillDef };
            List<string> maxSkillsNames = new List<string>();


            HashSet<SkillDef> randomSkillsSet = new HashSet<SkillDef>();


            while (randomSkillsSet.Count < 3)
            {
                SkillDef randomSkill = skills[AutoRandom.Range(0, skills.Count)];
                if (!randomSkillsSet.Contains(randomSkill))
                {
                    randomSkillsSet.Add(randomSkill);
                    maxSkillsNames.Add(randomSkill.name);
                }
            }


            List<SkillDef> randomSkills = new List<SkillDef>(randomSkillsSet);


            foreach (SkillDef skill in randomSkills)
            {
                skill.level = skill.levels[skill.levels.Length - 1].getIntValue();
            }


            foreach (SkillDef skill in skills)
            {
                if (!randomSkills.Contains(skill))
                {
                    skill.level = skill.levels[0].getIntValue();
                }
            }


            saveSkills();
        }


        void Update()
        {
            if (IsBoostActive() && GameModel.getCurrentTimestamp() >= boostTimestamp)
            {
                powerUpSkillsEnd();
            }
        }

        public float getDiamondProbability()
        {
            return diamondProbability;
        }

        public int getSkillLevel(Skills skill)
        {
            return getSkillDef(skill).getLevel();
        }

        public int getSkillRealLevel(Skills skill)
        {
            return getSkillDef(skill).getRealLevel();
        }

        public SkillDef getSkillDef(Skills skill)
        {
            SkillDef skillDef;
            switch (skill)
            {
                case Skills.Shield:
                    skillDef = shieldSkillDef;
                    break;
                case Skills.Boost:
                    skillDef = boostSkillDef;
                    break;
                case Skills.Zoom:
                    skillDef = zoomSkillDef;
                    break;
                case Skills.Magnet:
                    skillDef = magnetSkillDef;
                    break;
                case Skills.GoldRush:
                    skillDef = goldRushSkillDef;
                    break;
                case Skills.Backpack:
                    skillDef = backpackSkillDef;
                    break;
                case Skills.Bomb:
                default:
                    skillDef = bombSkillDef;
                    break;
            }

            if (skillDef.level == null)
            {
                loadSkills();
            }

            return skillDef;
        }

        public SkillLevelDef getSkillLevelDef(Skills skill, int level)
        {
            SkillDef skillDef = getSkillDef(skill);
            return skillDef.levels[Mathf.Min(level, 4)];
        }

        public int GetPowerUpCost()
        {
            return powerUpCost;
        }

        public SkillLevelDef getCurrentLevelDef(Skills skill)
        {
            SkillDef skillDef = getSkillDef(skill);
            return skillDef.levels[Mathf.Min(skillDef.getLevel(), skillDef.levels.Length - 1)];
        }

        public SkillLevelDef getNextLevelDef(Skills skill)
        {
            SkillDef skillDef = getSkillDef(skill);
            return skillDef.levels[Mathf.Min(skillDef.getLevel() + 1, 4)];
        }

        public int getUpgradeCost(Skills skill)
        {
            SkillDef skillDef = getSkillDef(skill);
            return skillDef.levels[Mathf.Min(skillDef.getRealLevel() + 1, 3)].cost;
        }

        public void loadSkills()
        {
            shieldSkillDef.level = Prefs.loadSkillLevel("shield");
            boostSkillDef.level = Prefs.loadSkillLevel("boost");
            zoomSkillDef.level = Prefs.loadSkillLevel("zoom");
            magnetSkillDef.level = Prefs.loadSkillLevel("magnet");
            goldRushSkillDef.level = Prefs.loadSkillLevel("diamond_rush");
            bombSkillDef.level = Prefs.loadSkillLevel("bomb");
            backpackSkillDef.level = Prefs.loadSkillLevel("backpack");
        }

        private void saveSkills()
        {
            Prefs.saveSkillLevel("shield", shieldSkillDef.getRealLevel());
            Prefs.saveSkillLevel("boost", boostSkillDef.getRealLevel());
            Prefs.saveSkillLevel("zoom", zoomSkillDef.getRealLevel());
            Prefs.saveSkillLevel("magnet", magnetSkillDef.getRealLevel());
            Prefs.saveSkillLevel("diamond_rush", goldRushSkillDef.getRealLevel());
            Prefs.saveSkillLevel("bomb", bombSkillDef.getRealLevel());
            Prefs.saveSkillLevel("backpack", backpackSkillDef.getRealLevel());

            Prefs.saveSkillsBoostTimestamp(boostTimestamp);
        }

        public void powerUpSkills()
        {
            boostTimestamp = GameModel.getCurrentTimestamp() + boostDurationMinutes * 60;

            shieldSkillDef.level++;
            boostSkillDef.level++;
            zoomSkillDef.level++;
            magnetSkillDef.level++;
            goldRushSkillDef.level++;
            bombSkillDef.level++;
            backpackSkillDef.level++;

            saveSkills();
        }

        private void powerUpSkillsEnd()
        {
            boostTimestamp = 0;

            shieldSkillDef.level--;
            boostSkillDef.level--;
            zoomSkillDef.level--;
            magnetSkillDef.level--;
            goldRushSkillDef.level--;
            bombSkillDef.level--;
            backpackSkillDef.level--;

            saveSkills();
        }

        public void upgradeSkill(Skills skill)
        {
            SkillDef skillDef = getSkillDef(skill);
            skillDef.level++;
            saveSkills();
        }

        public int getShieldDurability()
        {
            return getCurrentLevelDef(Skills.Shield).getIntValue();
        }

        public int getBoostDistance()
        {
            return getCurrentLevelDef(Skills.Boost).getIntValue();
        }

        public float getZoomDuration()
        {
            return getCurrentLevelDef(Skills.Zoom).getFloatValue();
        }

        public float getMagnetDuration()
        {
            return getCurrentLevelDef(Skills.Magnet).getFloatValue();
        }

        public float getMagnetProbability()
        {
            return magnetSkillDef.getLevel() > 0 ? magnetProbability : 0;
        }

        public float getDiamondRushProbability()
        {
            return goldRushSkillDef.getLevel() > 0 ? diamondRushProbability : 0;
        }

        public float getDiamondRushDuration()
        {
            return getCurrentLevelDef(Skills.GoldRush).getFloatValue();
        }

        public float getBombProbability()
        {
            return bombSkillDef.getLevel() > 0 ? bombProbability : 0;
        }

        public float getHelmetProbability()
        {
            return shieldSkillDef.getLevel() > 0 ? helmetProbability : 0;
        }

        public int getBombRange()
        {
            return getCurrentLevelDef(Skills.Bomb).getIntValue();
        }

        public void setupParameters()
        {
            shieldDurability = getShieldDurability();
        }

        public bool isMaxed(Skills skill)
        {
            if (skill == Skills.Backpack)
            {
                return getSkillRealLevel(skill) >= 1;
            }
            else
            {
                return getSkillRealLevel(skill) >= 3;
            }
        }

        public bool IsBoostActive()
        {
            return boostTimestamp > 0;
        }

        public TimeSpan GetBoostExpiresIn()
        {
            if (IsBoostActive())
            {
                long expiresIn = boostTimestamp - GameModel.getCurrentTimestamp();
                return System.TimeSpan.FromSeconds(expiresIn);
            }

            return TimeSpan.Zero;
        }

        public int GetMaxSkillLevel(Skills skill)
        {
            switch (skill)
            {
                case Skills.Backpack:
                    return 1;
                default:
                    return 3;
            }
        }
    }
}