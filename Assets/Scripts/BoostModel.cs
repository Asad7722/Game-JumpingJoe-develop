using UnityEngine;

namespace Games.JumpingJoe
{
    public class BoostModel : MonoBehaviour
    {
        public static BoostModel i;

        public int? boostCount;
        public int boostCost;
        public int initialBoosts;

        void Awake()
        {
            i = this;
        }

        public bool haveBoosts()
        {
            return getBoostCount() > 0;
        }

        public int getBoostCount()
        {
            if (boostCount == null)
            {
                boostCount = Prefs.loadBoostCount(initialBoosts);
            }

            return boostCount.Value;
        }

        public void addBoost(int amount)
        {
            boostCount = Mathf.Max(getBoostCount() + amount, 0);
            Prefs.saveBoostCount(getBoostCount());
        }

        public void removeBoost(int amount)
        {
            addBoost(-amount);
        }

        public int getBoostCost()
        {
            return boostCost;
        }
    }
}