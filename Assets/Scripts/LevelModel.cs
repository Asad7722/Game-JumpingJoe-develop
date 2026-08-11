using System.Collections.Generic;
using System;

namespace Games.JumpingJoe
{
    [Serializable]
    public class LevelModel
    {
        public int xp;
        public int levelNo;

        public List<RewardModel> rewards = new();

        public LevelModel(int xp, int levelNo)
        {
            this.xp = xp;
            this.levelNo = levelNo;

            rewards.Add(new RewardModel(RewardType.DIAMONDS, 1));
        }
    }
}