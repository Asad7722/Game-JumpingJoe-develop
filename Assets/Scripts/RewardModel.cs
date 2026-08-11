using System;
using UnityEngine;

namespace Games.JumpingJoe
{
    [Serializable]
    public class RewardModel
    {
        public RewardType rewardType;
        public int rewardValue;

        public RewardModel(RewardType type, int value)
        {
            rewardType = type;
            rewardValue = value;
        }

        public RewardObject GetRewardItem(ref bool showSpecialReward, RewardModel rewardModel)
        {
            RewardObject rewardObject = new RewardObject();
            int itemId;
            switch (rewardType)
            {
                case RewardType.RANDOM_CHARACTER:
                    if (CharactersModel.i.isAllNormalItemsUnlocked())
                    {
                        showSpecialReward = true;
                    }
                    else
                    {
                        itemId = CharactersModel.i.getRandomLockedItemId();
                        setRewardObject(ref rewardObject, CharactersModel.i.getItemById(itemId));
                        CharactersModel.i.unlockItem(itemId);
                        CharactersModel.i.saveAndSelectItem(itemId);
                        MainMenuController.i.updateCurrentCharacter();
                    }

                    break;
                case RewardType.RANDOM_HELMET:
                    if (ShieldVisualModel.i.isAllNormalItemsUnlocked())
                    {
                        showSpecialReward = true;
                    }
                    else
                    {
                        itemId = ShieldVisualModel.i.getRandomLockedItemId();
                        setRewardObject(ref rewardObject, ShieldVisualModel.i.getItemById(itemId));
                        ShieldVisualModel.i.unlockItem(itemId);
                        ShieldVisualModel.i.saveAndSelectItem(itemId);
                        MainMenuController.i.updateCurrentCharacter();
                    }

                    break;
                case RewardType.RANDOM_TRAIL:
                    if (TrailsModel.i.isAllNormalItemsUnlocked())
                    {
                        showSpecialReward = true;
                    }
                    else
                    {
                        itemId = TrailsModel.i.getRandomLockedItemId();
                        setRewardObject(ref rewardObject, TrailsModel.i.getItemById(itemId));
                        TrailsModel.i.unlockItem(itemId);
                        TrailsModel.i.saveAndSelectItem(itemId);
                    }

                    break;
                case RewardType.SPECIFIC_CHARACTER:
                    itemId = rewardModel.rewardValue;
                    setRewardObject(ref rewardObject, CharactersModel.i.getItemById(itemId));
                    CharactersModel.i.unlockItem(rewardModel.rewardValue);
                    CharactersModel.i.saveAndSelectItem(rewardModel.rewardValue);
                    MainMenuController.i.updateCurrentCharacter();
                    break;
                case RewardType.SPECIFIC_HELMET:
                    itemId = rewardModel.rewardValue;
                    setRewardObject(ref rewardObject, ShieldVisualModel.i.getItemById(itemId));
                    ShieldVisualModel.i.unlockItem(rewardModel.rewardValue);
                    ShieldVisualModel.i.saveAndSelectItem(rewardModel.rewardValue);
                    MainMenuController.i.updateCurrentCharacter();
                    break;
                case RewardType.SPECIFIC_TRAIL:
                    itemId = rewardModel.rewardValue;
                    setRewardObject(ref rewardObject, TrailsModel.i.getItemById(itemId));
                    TrailsModel.i.unlockItem(itemId);
                    TrailsModel.i.saveAndSelectItem(itemId);
                    break;
                case RewardType.SET:
                    RewardSetModel rewardSetModel = LevelManager.i.GetRewardSetById(rewardModel.rewardValue);
                    rewardObject.sprite = rewardSetModel.sprite;
                    rewardObject.name = rewardSetModel.name;

                    CharactersModel.i.unlockItem(rewardSetModel.characterId);
                    CharactersModel.i.saveAndSelectItem(rewardSetModel.characterId);

                    ShieldVisualModel.i.unlockItem(rewardSetModel.helmetId);
                    ShieldVisualModel.i.saveAndSelectItem(rewardSetModel.helmetId);

                    TrailsModel.i.unlockItem(rewardSetModel.trailId);
                    TrailsModel.i.saveAndSelectItem(rewardSetModel.trailId);

                    MainMenuController.i.updateCurrentCharacter();
                    break;
            }

            return rewardObject;
        }

        private void setRewardObject(ref RewardObject rewardObject, VisualCustomizationItemData data)
        {
            rewardObject.sprite = data.getSprite();
            rewardObject.name = data.getName();
        }
    }

    public class RewardObject
    {
        public string name;
        public Sprite sprite;
    }

    public enum RewardType
    {
        DIAMONDS,
        XP,
        RANDOM_CHARACTER,
        RANDOM_TRAIL,
        RANDOM_HELMET,
        SPECIFIC_CHARACTER,
        SPECIFIC_TRAIL,
        SPECIFIC_HELMET,
        SET
    }
}