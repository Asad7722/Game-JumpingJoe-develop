namespace Games.JumpingJoe
{
    public class CharacterList : VisualItemList<CharactersModel.CharacterData>, VisualItemListInterface
    {
        public CharactersModel model;

        protected override int getSelectedItemId()
        {
            return model.getSelectedItemId();
        }

        protected override CharactersModel.CharacterData[] getAllItems()
        {
            return model.getItems();
        }

        protected override CharactersModel.CharacterData getItem(int id)
        {
            return model.getItemById(id);
        }

        protected override bool isItemLocked(int id)
        {
            return !model.isItemUnlocked(id);
        }

        public override void unlockItem()
        {
            base.unlockItem();
        }

        public override VisualItemSelector createSelector(int itemId, int index)
        {
            VisualItemSelector itemSelector = base.createSelector(itemId, index);

            return itemSelector;
        }
    }
}