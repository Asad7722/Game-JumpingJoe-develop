using UnityEngine.UI;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class CustomizeCharacterController : BackViewBehaviour
    {
        public static CustomizeCharacterController i;

        private static string PREF_STATE = "state";
        private static int STATE_HIDDEN = 0;
        private static int STATE_CHARACTER_SELECTION = 1;
        private static int STATE_SHIELD_SELECTION = 2;
        private static int STATE_TRAIL_SELECTION = 3;

        public CharacterList characterList;
        public ShieldList shieldList;
        public TrailList trailList;
        public Text characterNameText;
        public CustomizeCharacterButton button;
        public CustomizeCharacterButton storeButton;
        public CharactersModel charactersModel;
        public ShieldVisualModel shieldVisualModel;
        public TrailsModel trailsModel;
        public DiamondsModel diamondsModel;
        public Animator animator;
        public Button shieldButton;
        public GameObject previewCharacter;
        public GameObject ufoSpecialReward;

        public Image previewCharacterImage;
        public Image previewShieldImage;

        public GameObject charactersMark;
        public GameObject trailsMark;
        public GameObject shieldsMark;

        private VisualItemListInterface currentList;
        private VisualCustomizationModelInterface currentModel;


        void Awake()
        {
            i = this;
        }

        public void focusOnItem(VisualItemSelector selector)
        {
            currentList.selectItem(selector);
            characterNameText.text = selector.getName();

            if (currentModel.isItemUnlocked(selector.getId()))
            {
                button.hide();
                button.gameObject.SetActive(false);
                storeButton.hide();
                storeButton.gameObject.SetActive(false);

                currentModel.saveAndSelectItem(selector.getId());
            }
            else if (selector.data.rewardItem)
            {
                button.hide();
                button.gameObject.SetActive(false);

                storeButton.hide();
                storeButton.gameObject.SetActive(false);
            }
            else if (selector.getCost() == 0)
            {
                button.hide();
                button.gameObject.SetActive(false);

                storeButton.gameObject.SetActive(true);
                storeButton.enable(-1);
            }
            else if (diamondsModel.haveDiamonds(selector.getCost()))
            {
                button.gameObject.SetActive(true);
                button.enable(selector.getCost());

                if (selector.packName != null)
                {
                    storeButton.gameObject.SetActive(true);
                    storeButton.enable(-1);
                }
                else
                {
                    storeButton.hide();
                    storeButton.gameObject.SetActive(false);
                }
            }
            else
            {
                button.gameObject.SetActive(true);
                button.disable(selector.getCost());

                if (selector.packName != null)
                {
                    storeButton.gameObject.SetActive(true);
                    storeButton.enable(-1);
                }
                else
                {
                    storeButton.hide();
                    storeButton.gameObject.SetActive(false);
                }
            }

            updatePreview();
        }

        public void updatePreview()
        {
            ufoSpecialReward.SetActive(false);
            previewCharacter.SetActive(true);
            characterNameText.text = currentList.getSelectedItem().getName();
            if (currentList.Equals(characterList))
            {
                int characterId = currentList.getSelectedItem().getId();
                if (characterId != -1)
                {
                    if (currentModel.isItemUnlocked(characterId) == false &&
                        currentList.getSelectedItem().data.rewardItem == true)
                    {
                        ufoSpecialReward.SetActive(true);
                        previewCharacter.SetActive(false);
                        characterNameText.text = "???";
                    }
                    else
                    {
                        previewCharacterImage.sprite = charactersModel.getItemById(characterId).getSprite();
                    }
                }
                else
                {
                    previewCharacterImage.sprite = charactersModel.getCurrentItem().getSprite();
                }
            }
            else
            {
                previewCharacterImage.sprite = charactersModel.getCurrentItem().getSprite();
            }

            RectTransform charRect = previewCharacterImage.GetComponent<RectTransform>();
            previewCharacterImage.SetNativeSize();
            charRect.sizeDelta = new Vector2(charRect.sizeDelta.x * 1.4f, charRect.sizeDelta.y * 1.4f);

            if (SkillsModel.i.getShieldDurability() >= 0)
            {
                Sprite sprite;
                if (currentList.Equals(shieldList))
                {
                    int shieldId = currentList.getSelectedItem().getId();
                    if (shieldId != -1)
                    {
                        if (currentModel.isItemUnlocked(shieldId) == false &&
                            currentList.getSelectedItem().data.rewardItem == true)
                        {
                            ufoSpecialReward.SetActive(true);
                            previewCharacter.SetActive(false);
                            characterNameText.text = "???";
                            sprite = currentList.getSelectedItem().data.lockView;
                        }
                        else
                        {
                            sprite = shieldVisualModel.getItemById(shieldId).getSprite();
                        }
                    }
                    else
                    {
                        sprite = shieldVisualModel.getCurrentItem().getSprite();
                    }
                }
                else
                {
                    sprite = shieldVisualModel.getCurrentItem().getSprite();
                }

                Vector2 spritePivot = getSpritePivot(sprite);
                previewShieldImage.sprite = sprite;
                RectTransform shieldRect = previewShieldImage.GetComponent<RectTransform>();
                shieldRect.pivot = spritePivot;
                previewShieldImage.SetNativeSize();

                Vector2 anchoredPosition = shieldRect.anchoredPosition;
                anchoredPosition.y = -(0.3f * charRect.sizeDelta.y);
                shieldRect.anchoredPosition = anchoredPosition;

                shieldRect.sizeDelta = new Vector2(shieldRect.sizeDelta.x * 1.4f, shieldRect.sizeDelta.y * 1.4f);
                previewShieldImage.enabled = true;
            }
            else
            {
                previewShieldImage.enabled = false;
            }

            if (currentList == trailList)
            {
                int trailId = currentList.getSelectedItem().getId();
                if (currentModel.isItemUnlocked(trailId) == false &&
                    currentList.getSelectedItem().data.rewardItem == true)
                {
                    ufoSpecialReward.SetActive(true);
                    previewCharacter.SetActive(false);
                    characterNameText.text = "???";
                }
            }
        }

        private Vector2 getSpritePivot(Sprite sprite)
        {
            Bounds bounds = sprite.bounds;
            float pivotX = -bounds.center.x / bounds.extents.x / 2 + 0.5f;
            float pivotY = -bounds.center.y / bounds.extents.y / 2 + 0.5f;
            return new Vector2(pivotX, pivotY);
        }

        public void focusOnCurrentItem()
        {
            focusOnItem(currentList.getSelectorById(currentModel.getSelectedItemId()));
        }

        public void centerOnCurrentItem()
        {
            currentList.centerOnCurrentItem();
        }

        public void buttonClick()
        {
            GameMenuController.playClickSound();
            VisualItemSelector selector = currentList.getSelectedItem();
            int cost = selector.getCost();
            if (diamondsModel.haveDiamonds(cost))
            {
                AudioManager.i.PlayOneShot("cash_register");
                button.hide();
                currentList.unlockItem();
                currentModel.unlockItem(selector.getId());
                diamondsModel.removeDiamonds(cost);
                postUnlockItemAnalytics(cost);
                focusOnItem(selector);
                currentList.updateSelectors();
            }
            else
            {
                GameController.i.showBuyDiamondsPopup(cost, QuickBuy.Reason.UnlockItem);
            }
        }

        public void postUnlockItemAnalytics(int cost)
        {
            DiamondsModel.Sink sink = DiamondsModel.Sink.Unknown;
            if (currentList is CharacterList)
            {
                sink = DiamondsModel.Sink.UnlockCharacter;
            }
            else if (currentList is ShieldList)
            {
                sink = DiamondsModel.Sink.UnlockShield;
            }
            else if (currentList is TrailList)
            {
                sink = DiamondsModel.Sink.UnlockTrail;
            }
        }

        public void showCharacterSelection()
        {
            registerView();

            GameMenuController.playClickSound();
            currentList = characterList;
            currentModel = charactersModel;
            characterList.sortItems();

            focusOnCurrentItem();
            centerOnCurrentItem();
            animator.SetInteger(PREF_STATE, STATE_CHARACTER_SELECTION);
            shieldButton.interactable = SkillsModel.i.getShieldDurability() >= 0;

            updateCurrentSelectors();
        }


        public void hideCharacterCustomization()
        {
            unregisterView();

            ufoSpecialReward.SetActive(false);
            previewCharacter.SetActive(true);

            animator.SetInteger(PREF_STATE, STATE_HIDDEN);
            button.hide();
            storeButton.hide();
        }

        public void clickStoreButton()
        {
            GameMenuController.playClickSound();
            hideCharacterCustomization();
            GameController.i.menuController.showShop();
        }

        public override void onBackButtonHandler()
        {
            GameMenuController.playClickSound();
            hideCharacterCustomization();
            GameController.i.menuController.showMainMenu();
        }

        public void showShieldSelection()
        {
            GameMenuController.playClickSound();
            currentList = shieldList;
            currentModel = shieldVisualModel;

            shieldList.sortItems();

            focusOnCurrentItem();
            centerOnCurrentItem();
            animator.SetInteger(PREF_STATE, STATE_SHIELD_SELECTION);


            updateCurrentSelectors();
        }

        public void showTrailSelection()
        {
            GameMenuController.playClickSound();
            currentList = trailList;
            currentModel = trailsModel;

            trailList.sortItems();

            focusOnCurrentItem();
            centerOnCurrentItem();
            animator.SetInteger(PREF_STATE, STATE_TRAIL_SELECTION);


            updateCurrentSelectors();
        }

        public void updateCurrentSelectors()
        {
            currentList.updateSelectors();
        }
    }
}