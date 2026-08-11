using UnityEngine;

namespace Games.JumpingJoe
{
    public class DiamondsModel : MonoBehaviour
    {
        public static DiamondsModel i;

        public enum Sink
        {
            Unknown,
            UnlockCharacter,
            UnlockTrail,
            UnlockShield,
            BuyBoost,
            UnlockHardMode,
            UnlockTimeAttackMode,
            UpgradeSkill,
            PowerUpSkill,
            BuyContinueGame
        }

        private float displayDiamonds;
        private int? _diamonds;

        public int diamonds
        {
            get
            {
                if (_diamonds == null)
                {
                    _diamonds = Prefs.loadDiamonds();
                    displayDiamonds = _diamonds.Value;
                }

                return _diamonds.Value;
            }
            set
            {
                _diamonds = value;
                Prefs.saveDiamonds(value);
            }
        }

        void Awake()
        {
            i = this;
        }

        void Update()
        {
            float preciseDiamonds = (float)diamonds;
            if (preciseDiamonds != displayDiamonds)
            {
                displayDiamonds = Mathf.MoveTowards(displayDiamonds, preciseDiamonds, Time.deltaTime * 1000f);
            }
        }

        public bool haveDiamonds(int amount)
        {
            return diamonds - amount >= 0;
        }

        public void addDiamonds(int amount)
        {
            diamonds += amount;
        }

        public void removeDiamonds(int amount)
        {
            diamonds = Mathf.Max(diamonds - amount, 0);
        }

        public string getDisplayDiamonds()
        {
            return Mathf.RoundToInt(displayDiamonds).ToString();
        }
    }
}