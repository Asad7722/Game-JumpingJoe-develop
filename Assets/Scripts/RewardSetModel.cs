using System;
using UnityEngine;

namespace Games.JumpingJoe
{
    [Serializable]
    public class RewardSetModel
    {
        public int setId;
        public int characterId;
        public int helmetId;
        public int trailId;
        public string name;
        public Sprite sprite;
    }
}