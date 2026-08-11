using UnityEngine.UI;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class HelmetsCounter : MonoBehaviour
    {
        public ShieldModel shieldModel;
        public Image[] hats;

        public Color activeColor;
        public Color inactiveColor;

        public void hideAllHudElements()
        {
            foreach (Image hat in hats)
            {
                hat.color = Color.clear;
            }
        }

        public void updateHudView()
        {
            for (int i = 0; i < hats.Length; i++)
            {
                if (i < SkillsModel.shieldDurability)
                {
                    hats[i].color = activeColor;
                }
                else if (i < SkillsModel.i.getCurrentLevelDef(SkillsModel.Skills.Shield).getIntValue())
                {
                    hats[i].color = inactiveColor;
                }
                else
                {
                    hats[i].color = Color.clear;
                }
            }
        }
    }
}