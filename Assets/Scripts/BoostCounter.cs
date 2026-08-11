using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class BoostCounter : MonoBehaviour
    {
        public BoostModel boostModel;
        public Text text;

        void Update()
        {
            text.text = boostModel.getBoostCount().ToString();
        }

        public void OnClick()
        {
            boostModel.addBoost(1);
        }
    }
}