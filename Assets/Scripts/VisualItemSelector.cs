using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class VisualItemSelector : MonoBehaviour
    {
        public Image image;
        public Material grayscaleMaterial;
        public int id;
        public string displayName;
        public GameObject lockGameObject;

        public string packName;

        public CustomizeCharacterController controller;
        private Animator animator;

        private int cost;
        private bool _isLocked;
        [HideInInspector] public VisualCustomizationItemData data;

        public bool isLocked
        {
            get { return _isLocked; }
            set
            {
                _isLocked = value;
                if (value)
                {
                    updateMaterial();
                }
                else
                {
                    image.material = null;
                }

                updateLock();
            }
        }

        public void updateMaterial()
        {
            image.material = (isLocked && !DiamondsModel.i.haveDiamonds(cost)) ? grayscaleMaterial : null;
        }

        public void updateLock()
        {
            if (isLocked && data.rewardItem)
            {
                lockGameObject.SetActive(false);
                image.sprite = data.lockView;
            }
            else
            {
                lockGameObject.SetActive(isLocked);
            }
        }

        public void setController(CustomizeCharacterController controller)
        {
            this.controller = controller;
        }

        public void onClick()
        {
            GameMenuController.playClickSound();
            controller.focusOnItem(this);
        }

        public void select()
        {
            GetComponent<Animator>().SetBool("selected", true);
        }

        public void unselect()
        {
            GetComponent<Animator>().SetBool("selected", false);
        }

        public void unlock()
        {
            GetComponent<Animator>().SetTrigger("unlock");
        }

        public void setCharacterData(VisualCustomizationItemData data)
        {
            this.data = data;
            id = data.getId();
            displayName = data.getName();
            image.sprite = data.getSprite();
            cost = data.getCost();
        }

        public int getId()
        {
            return id;
        }

        public void setId(int characterId)
        {
            id = characterId;
        }

        public string getName()
        {
            return displayName;
        }

        public int getCost()
        {
            return cost;
        }

        public void removeLock()
        {
            isLocked = false;
        }
    }
}