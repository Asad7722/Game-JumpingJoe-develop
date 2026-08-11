using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class Hand : MonoBehaviour
    {
        public static Hand i;

        private Dictionary<int, Items> itemsDictionary = new();
        private Dictionary<int, Image> slotsViewDictionary = new();

        public Image[] backpackSlots;

        public Sprite magnetSprite;
        public Sprite bombSprite;
        int? backpackSize;

        public enum Items
        {
            Empty,
            Magnet,
            Bomb
        }

        private Animator animator;

        void Awake()
        {
            if (!i)
            {
                i = this;
            }

            animator = GetComponent<Animator>();
        }


        public void initBackpack()
        {
            itemsDictionary.Clear();
            slotsViewDictionary.Clear();

            backpackSize = SkillsModel.i.getSkillDef(SkillsModel.Skills.Backpack).level;
            for (int i = 0; i < backpackSize; i++)
            {
                itemsDictionary.Add((i + 1), Items.Empty);
                slotsViewDictionary.Add((i + 1), backpackSlots[i]);
            }
        }

        public void takeItem(Items item)
        {
            bool isEmptySlot = true;
            int slotIndex = findEmptySlot(ref isEmptySlot);

            if (isEmptySlot == true)
            {
                itemsDictionary[slotIndex] = item;
                slotsViewDictionary[slotIndex].sprite = (item == Items.Bomb) ? bombSprite : magnetSprite;
                showItem(slotIndex);
            }
            else
            {
                useItem(item);
            }
        }

        private int findEmptySlot(ref bool isEmptySlot)
        {
            foreach (int key in itemsDictionary.Keys)
            {
                if (itemsDictionary[key] == Items.Empty)
                {
                    return key;
                }
            }

            isEmptySlot = false;
            return 0;
        }

        private void showItem(int index)
        {
            animator.SetInteger("item", index);
        }

        public void useItem(int slotIndex)
        {
            if (itemsDictionary[slotIndex] != Items.Empty)
            {
                useItem(itemsDictionary[slotIndex]);
                itemsDictionary[slotIndex] = Items.Empty;
                showItem(-slotIndex);
            }
        }

        public void useItem(Items item)
        {
            switch (item)
            {
                case Items.Magnet:
                    useMagnet();
                    break;
                case Items.Bomb:
                    useBomb();
                    break;
            }
        }

        private void useMagnet()
        {
            GameStats.i.runUseMagnet++;
            MagnetModel.i.startMagnet();
        }

        private void useBomb()
        {
            GameStats.i.runUseBomb++;
            GameController.i.useBomb();
        }
    }
}