namespace Games.JumpingJoe
{
    public class ShieldList : VisualItemList<ShieldVisualModel.ShieldData>, VisualItemListInterface
    {
        public ShieldVisualModel model;

        protected override int getSelectedItemId()
        {
            return model.getSelectedItemId();
        }

        protected override ShieldVisualModel.ShieldData[] getAllItems()
        {
            return model.getItems();
        }

        protected override ShieldVisualModel.ShieldData getItem(int id)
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