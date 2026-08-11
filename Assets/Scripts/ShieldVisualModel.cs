using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class ShieldVisualModel : VisualCustomizationModel<ShieldVisualModel.ShieldData>,
        VisualCustomizationModelInterface
    {
        public static ShieldVisualModel i;

        void Awake()
        {
            i = this;
        }

        [System.Serializable]
        public class ShieldData : VisualCustomizationItemData
        {
            public Sprite spriteChunk1;
            public Sprite spriteChunk2;

            public Sprite getSpriteChunk1()
            {
                return spriteChunk1;
            }

            public Sprite getSpriteChunk2()
            {
                return spriteChunk2;
            }
        }

        public override void saveCurrentItemId(int id)
        {
            Prefs.saveSelectedShieldId(id);
        }

        protected override int loadCurrentItemId()
        {
            return Prefs.loadSelectedShieldId(defaultItemId);
        }

        protected override List<int> loadUnlockedItemsId()
        {
            return Prefs.loadUnlockedShieldsId();
        }

        protected override void saveUnlockedItemsId(List<int> items)
        {
            Prefs.saveUnlockedShieldsId(items);
        }
    }
}