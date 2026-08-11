using UnityEngine;

namespace Games.JumpingJoe
{
    public class GameStats : MonoBehaviour
    {
        public static readonly string DEATH_CAUSE_FALL = "fall";
        public static readonly string DEATH_CAUSE_LAVA = "lava";
        public static readonly string DEATH_CAUSE_SPIKE = "spike";
        public static readonly string DEATH_CAUSE_FLOATER = "floater";
        public static readonly string DEATH_CAUSE_DRAGON = "dragon";
        public static readonly string DEATH_CAUSE_BAT = "bat";
        public static readonly string DEATH_CAUSE_CRUSHER = "crusher";
        public static readonly string DEATH_CAUSE_CANNON = "cannon";
        public static readonly string DEATH_CAUSE_VOLCANO = "volcano";

        public static readonly string CONTINUE_USED_PREMIUM = "premium";
        public static readonly string CONTINUE_USED_DIAMONDS = "diamonds";
        public static readonly string CONTINUE_USED_ADS = "ads";

        public static GameStats i;

        [HideInInspector] public int runPickupDiamond;
        [HideInInspector] public int runPickupZoom;
        [HideInInspector] public int runPickupBomb;
        [HideInInspector] public int runUseBomb;
        [HideInInspector] public int runPickupMagnet;
        [HideInInspector] public int runUseMagnet;
        [HideInInspector] public int runPickupDiamondRush;
        [HideInInspector] public bool runUseBoost;
        [HideInInspector] public string runDeathCause = "unknown";
        [HideInInspector] public string runContinueGameUsed = "no";

        void Awake()
        {
            if (!i)
            {
                i = this;
#if !GO4_CORE_APP
                DontDestroyOnLoad(this);
#endif
            }
            else
            {
                i.resetRun();
            }
        }

        private void resetRun()
        {
            runPickupDiamond = 0;
            runPickupZoom = 0;
            runPickupBomb = 0;
            runUseBomb = 0;
            runPickupMagnet = 0;
            runUseMagnet = 0;
            runPickupDiamondRush = 0;
            runUseBoost = false;
            runDeathCause = "unknown";
            runContinueGameUsed = "no";
        }
    }
}