using UnityEngine;

namespace Games.JumpingJoe
{
    public class ShieldModel : MonoBehaviour
    {
        public int? shieldCount;
        public int shieldCost = 50;

        private void loadCount()
        {
            shieldCount = Prefs.loadShieldCount();
        }

        private void saveCount()
        {
            Prefs.saveShieldCount(getShieldCount());
        }

        public bool haveShields()
        {
            return getShieldCount() > 0;
        }

        public int getShieldCount()
        {
            if (shieldCount == null)
            {
                loadCount();
            }

            return shieldCount.Value;
        }

        public void addShield(int amount)
        {
            shieldCount = Mathf.Max(getShieldCount() + amount, 0);
            saveCount();
        }

        public void removeShield(int amount)
        {
            addShield(-amount);
        }

        public int getShieldCost()
        {
            return shieldCost;
        }
    }
}