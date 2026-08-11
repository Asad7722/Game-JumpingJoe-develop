using System.Collections.Generic;

namespace Games.JumpingJoe
{
    public class CharactersModel : VisualCustomizationModel<CharactersModel.CharacterData>,
        VisualCustomizationModelInterface
    {
        public static CharactersModel i;

        void Awake()
        {
            i = this;
        }

        [System.Serializable]
        public class CharacterData : VisualCustomizationItemData
        {
        }

        public override void saveCurrentItemId(int id)
        {
            Prefs.saveSelectedCharacterId(id);
        }

        protected override int loadCurrentItemId()
        {
            var id = Prefs.loadSelectedCharacterId(defaultItemId);


            return id;
        }

        protected override List<int> loadUnlockedItemsId()
        {
            return Prefs.loadUnlockedCharacters();
        }

        protected override void saveUnlockedItemsId(List<int> items)
        {
            Prefs.saveUnlockedCharacters(items);
        }
    }
}