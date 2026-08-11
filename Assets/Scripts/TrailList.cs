namespace Games.JumpingJoe
{
    public class TrailList : VisualItemList<TrailsModel.TrailData>, VisualItemListInterface
    {
        public TrailsModel model;

        protected override int getSelectedItemId()
        {
            return model.getSelectedItemId();
        }

        protected override TrailsModel.TrailData[] getAllItems()
        {
            return model.getItems();
        }

        protected override TrailsModel.TrailData getItem(int id)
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