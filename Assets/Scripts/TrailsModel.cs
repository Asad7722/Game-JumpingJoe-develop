using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class TrailsModel : VisualCustomizationModel<TrailsModel.TrailData>, VisualCustomizationModelInterface
    {
        [System.Serializable]
        public class TrailData : VisualCustomizationItemData
        {
            public GameObject prefab;

            public GameObject getPrefab()
            {
                return prefab;
            }
        }

        public static TrailsModel i;

        void Awake()
        {
            if (!i)
            {
                i = this;
            }
        }

        public override void saveCurrentItemId(int id)
        {
            Prefs.saveSelectedTrailId(id);
        }

        protected override int loadCurrentItemId()
        {
            return Prefs.loadSelectedTrailId(defaultItemId);
        }

        protected override List<int> loadUnlockedItemsId()
        {
            return Prefs.loadUnlockedTrailsId();
        }

        protected override void saveUnlockedItemsId(List<int> items)
        {
            Prefs.saveUnlockedTrailsId(items);
        }
    }
}