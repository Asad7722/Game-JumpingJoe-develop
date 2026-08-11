using UnityEngine;

namespace Games.JumpingJoe
{
    public class GameMenuController : MonoBehaviour
    {
        public GameController gameController;
        public MainMenuController mainMenuController;
        public CustomizeCharacterController customizeCharacterController;
        public SettingsController settingsController;

        public static void playClickSound()
        {
            AudioManager.i.PlaySound("click");
        }

        public void startGame(GameModel.GameMode gameMode)
        {
            GameController.i.unpauseGame();
            gameController.startGame(gameMode);
            customizeCharacterController.gameObject.SetActive(false);
        }

        public void showMainMenu()
        {
            mainMenuController.show();
            settingsController.show();
        }

        public void hideMainMenu()
        {
            mainMenuController.hide();
            settingsController.hide();
        }

        public void showCharacterCustomization()
        {
            hideMainMenu();
            customizeCharacterController.showCharacterSelection();
        }

        public void backFromCharacterCustomization()
        {
            playClickSound();
            customizeCharacterController.hideCharacterCustomization();
            showMainMenu();
        }

        public void showMissions()
        {
            hideMainMenu();
        }

        public void showShop()
        {
            playClickSound();
            hideMainMenu();
        }

        public void backFromShop()
        {
            playClickSound();
            showMainMenu();
        }

        public bool isInGameRatingAvaliable()
        {
            return false;
        }
    }
}