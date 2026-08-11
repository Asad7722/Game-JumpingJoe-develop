using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public interface VisualItemListInterface
    {
        void centerOnCurrentItem();

        VisualItemSelector getSelectedItem();

        void selectItem(VisualItemSelector selector);

        void unlockItem();

        VisualItemSelector getSelectorById(int id);

        void updateSelectors();
    }

    public abstract class VisualItemList<T> : MonoBehaviour where T : VisualCustomizationItemData
    {
        public CustomizeCharacterController controller;
        public VisualItemSelector randomItemSelector;
        public GameObject selectorPrefab;
        public GameObject container;
        public RectTransform canvasRectTransform;
        private VisualItemSelector selectedItem;
        private LinkedList<VisualItemSelector> selectorList;

        public void Awake()
        {
            buildSelectors();
        }

        protected abstract int getSelectedItemId();

        protected abstract T[] getAllItems();

        protected abstract T getItem(int id);

        protected abstract bool isItemLocked(int id);

        public void buildSelectors()
        {
            selectorList = new LinkedList<VisualItemSelector>();
            T[] allItems = getAllItems();


            selectorList.AddLast(randomItemSelector);


            VisualItemSelector selector;
            int index = 1;
            foreach (T item in allItems)
            {
                selector = createSelector(item.getId(), index);
                selectorList.AddLast(selector);
                index++;
            }
        }

        public void selectItem(VisualItemSelector selector)
        {
            if (selectedItem != null)
            {
                selectedItem.unselect();
            }

            selectedItem = selector;
            selector.select();
        }

        public virtual VisualItemSelector createSelector(int itemId, int index)
        {
            int column = Mathf.FloorToInt(index / 2);
            int row = index % 2;
            Vector3 position = new Vector3(110f + column * 130f, row * -140f - 50f, 0);

            GameObject selectorGameObject = (GameObject)Instantiate(selectorPrefab, position, Quaternion.identity);
            selectorGameObject.transform.SetParent(container.transform, false);

            T item = getItem(itemId);
            VisualItemSelector selector = selectorGameObject.GetComponent<VisualItemSelector>();
            selector.setController(controller);
            selector.setCharacterData(item);
            selector.isLocked = isItemLocked(item.getId());

            return selector;
        }

        public virtual void unlockItem()
        {
            selectedItem.unlock();
        }

        private void centerOn(GameObject target)
        {
            RectTransform targetRectTransform = target.GetComponent<RectTransform>();
            RectTransform containerRectTransform = container.GetComponent<RectTransform>();
            containerRectTransform.localPosition = new Vector3(
                -targetRectTransform.localPosition.x + (canvasRectTransform.sizeDelta.x / 2),
                containerRectTransform.localPosition.y, containerRectTransform.localPosition.z);
        }

        public void centerOnCurrentItem()
        {
            if (selectedItem != null)
            {
                centerOn(selectedItem.gameObject);
            }
        }

        public void sortItems()
        {
            List<VisualItemSelector> unlockItems = new List<VisualItemSelector>();
            foreach (VisualItemSelector selector in selectorList)
            {
                if (isItemLocked(selector.id) == false)
                {
                    unlockItems.Add(selector);
                }
            }

            foreach (VisualItemSelector selector in unlockItems)
            {
                selectorList.Remove(selector);
            }

            unlockItems.Sort(delegate(VisualItemSelector firstItem, VisualItemSelector secondItem)
            {
                return firstItem.getId().CompareTo(secondItem.getId());
            });

            unlockItems.Reverse();

            foreach (VisualItemSelector selector in unlockItems)
            {
                selectorList.AddFirst(selector);
            }

            int index = 0;
            foreach (VisualItemSelector selector in selectorList)
            {
                int column = Mathf.FloorToInt(index / 2);
                int row = index % 2;
                Vector3 position = new Vector3(110f + column * 130f, row * -140f - 50f, 0);

                selector.transform.localPosition = position;
                index++;
            }
        }

        void OnEnable()
        {
            if (selectedItem != null)
            {
                selectedItem.select();
            }
        }

        public VisualItemSelector getSelectedItem()
        {
            return selectedItem;
        }

        public VisualItemSelector getSelectorById(int id)
        {
            foreach (VisualItemSelector selector in selectorList)
            {
                if (selector.getId() == id)
                {
                    return selector;
                }
            }

            return null;
        }

        public void updateSelectors()
        {
            foreach (VisualItemSelector selector in selectorList)
            {
                if (selector.id != -1)
                {
                    selector.isLocked = isItemLocked(selector.id);
                }
            }
        }
    }
}