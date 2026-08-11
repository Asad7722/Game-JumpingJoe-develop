using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public abstract class VisualCustomizationItemData
    {
        public int id;
        public string name;
        public int cost;
        public Sprite sprite;

        public bool rewardItem = false;
        public bool galaxyAppsExclusive = false;
        public Sprite lockView;

        public int getId()
        {
            return id;
        }

        public string getName()
        {
            return name;
        }

        public Sprite getSprite()
        {
            return sprite;
        }

        public int getCost()
        {
            return cost;
        }
    }

    public interface VisualCustomizationModelInterface
    {
        bool isItemUnlocked(int id);

        void saveAndSelectItem(int id);

        void unlockItem(int id);

        int getSelectedItemId();
    }

    public abstract class VisualCustomizationModel<T> : MonoBehaviour where T : VisualCustomizationItemData
    {
        public bool unlockAll;

        public T[] items;
        public int[] freeItems;
        public int defaultItemId;

        private int selectedItemId;
        private T currentItem;
        private List<int> unlockedItemsId;

        public int getRandomItemId()
        {
            return getUnlockedItemsId()[AutoRandom.Range(0, unlockedItemsId.Count)];
        }

        public T getItemById(int id)
        {
            foreach (T item in items)
            {
                if (id == item.getId())
                {
                    return item;
                }
            }

            return null;
        }

        public void saveAndSelectItem(int id)
        {
            saveCurrentItemId(id);
            selectItem(id);
        }

        public abstract void saveCurrentItemId(int id);

        protected abstract int loadCurrentItemId();

        protected abstract List<int> loadUnlockedItemsId();

        protected abstract void saveUnlockedItemsId(List<int> items);

        public void selectItem(int id)
        {
            selectedItemId = id;
            currentItem = getItemById(id == -1 ? getRandomItemId() : id);
        }

        public T getCurrentItem()
        {
            if (currentItem == null)
            {
                selectItem(loadCurrentItemId());
            }

            return currentItem;
        }

        public string getCurrentRawItemName()
        {
            string name = "Unknown";
            int itemId = getSelectedItemId();
            if (itemId == -1)
            {
                name = "Random";
            }
            else
            {
                T item = getItemById(itemId);
                if (item != null)
                {
                    name = item.getName();
                }
            }

            return name;
        }

        public List<int> getUnlockedItemsId()
        {
            if (unlockedItemsId == null)
            {
                unlockedItemsId = loadUnlockedItemsId();
            }

            unlockFreeItems();
            return unlockedItemsId;
        }

        protected virtual void unlockFreeItems()
        {
            if (unlockAll)
            {
                foreach (T item in items)
                {
                    if (!unlockedItemsId.Contains(item.getId()))
                    {
                        unlockItem(item.getId());
                    }
                }
            }
            else
            {
                foreach (int id in freeItems)
                {
                    if (!unlockedItemsId.Contains(id))
                    {
                        unlockItem(id);
                    }
                }
            }
        }

        public int countItems()
        {
            return items.Length;
        }

        public T[] getItems()
        {
            return items;
        }

        public void unlockItem(int id)
        {
            unlockedItemsId.Add(id);
            saveUnlockedItemsId(unlockedItemsId);
        }

        public int getRandomLockedItemId()
        {
            List<int> availableId = new List<int>();
            foreach (T item in items)
            {
                if (item.rewardItem == false && item.cost > 0)
                {
                    availableId.Add(item.getId());
                }
            }

            List<int> unlockedItemsId = getUnlockedItemsId();
            foreach (int unlockId in unlockedItemsId)
            {
                availableId.Remove(unlockId);
            }

            return AutoRandom.Range(0, availableId.Count);
        }

        public void initSelectedItem()
        {
            int selectedItemId = getSelectedItemId();
            currentItem = getItemById(selectedItemId == -1 ? getRandomItemId() : selectedItemId);
        }

        public int getSelectedItemId()
        {
            if (currentItem == null)
            {
                selectItem(loadCurrentItemId());
            }

            return selectedItemId;
        }

        public bool isItemUnlocked(int id)
        {
            return id == -1 || getUnlockedItemsId().Contains(id);
        }

        public bool isAllNormalItemsUnlocked()
        {
            if (unlockedItemsId.Count >= items.Length)
            {
                return true;
            }
            else
            {
                if (unlockedItemsId.Count <= getNormalItemsCount())
                {
                    return false;
                }
                else
                {
                    int unlockCount = 0;
                    Dictionary<int, bool> unlockItemsDictionary = new Dictionary<int, bool>();
                    foreach (T item in items)
                    {
                        if (item.rewardItem == false && item.cost > 0)
                        {
                            unlockItemsDictionary.Add(item.getId(), false);
                        }
                    }

                    for (int i = 0; i < unlockedItemsId.Count; i++)
                    {
                        if (unlockItemsDictionary.ContainsKey(unlockedItemsId[i]))
                        {
                            unlockItemsDictionary[unlockedItemsId[i]] = true;
                            unlockCount++;
                        }
                    }

                    return unlockCount >= getNormalItemsCount();
                }
            }
        }

        public int getNormalItemsCount()
        {
            return new List<T>(items).FindAll(item => item.rewardItem == false).FindAll(item => item.cost > 0).Count;
        }
    }
}