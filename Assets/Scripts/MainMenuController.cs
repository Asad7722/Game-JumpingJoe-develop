using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class MainMenuController : MonoBehaviour
    {
        public static MainMenuController i;
        private string ANIM_PREF_SHOW_KEY = "show";
        public Transform PauseBtn;
        [Header("Config")] public Color colorPositive;
        public Color colorNegative;
        public string hardModeUnlockProgressFormat;
        public string timeAttackUnlockProgressFormat;
        [Header("Anchors")] public Animator animator;
        public GameController gameController;
        public GameMenuController gameMenuController;
        public CustomizeCharacterController customizeCharacterController;
        public CharactersModel charactersModel;
        public ShieldVisualModel shieldVisualModel;
        public Image currentCharacterImage;
        public Image currentShieldImage;
        public SkillsModel skillsModel;
        public DiamondsModel diamondsModel;
        public GameObject customizeMark;
        public GameObject upgradeMark;
        public bool fromPlayButton;
        public GameObject tutorialsScreens;

        [Tooltip("Off disables the how-to-play tutorial carousel. The in-run control instruction " +
                 "overlay is separate and stays active either way.")]
        public bool tutorialScreensEnabled;
        public bool inputReceiver;

        void Awake()
        {
            if (!i)
            {
                i = this;
            }
        }

        private Vector2 getSpritePivot(Sprite sprite)
        {
            Bounds bounds = sprite.bounds;
            float pivotX = -bounds.center.x / bounds.extents.x / 2 + 0.5f;
            float pivotY = -bounds.center.y / bounds.extents.y / 2 + 0.5f;
            return new Vector2(pivotX, pivotY);
        }

        public void updateCurrentCharacter()
        {
            currentCharacterImage.sprite = charactersModel.getCurrentItem().getSprite();
            currentCharacterImage.SetNativeSize();
            if (skillsModel.getShieldDurability() >= 0)
            {
                Sprite sprite = shieldVisualModel.getCurrentItem().getSprite();
                Vector2 spritePivot = getSpritePivot(sprite);
                currentShieldImage.sprite = sprite;
                currentShieldImage.GetComponent<RectTransform>().pivot = spritePivot;
                currentShieldImage.SetNativeSize();
                currentShieldImage.enabled = true;
            }
            else
            {
                currentShieldImage.enabled = false;
            }
        }

        public void show()
        {
            PauseBtn.transform.localScale = new Vector3(0, 0, 0);
            updateCurrentCharacter();
            animator.SetBool(ANIM_PREF_SHOW_KEY, true);
        }

        public void hide()
        {
            animator.SetBool(ANIM_PREF_SHOW_KEY, false);
        }

        public void onStartTournamentGameClick()
        {
            fromPlayButton = true;
            JsonPrefs.SetInt("tutorial", 1);
            PauseBtn.localScale = new Vector3(1, 1, 1);
            GameMenuController.playClickSound();
            Timer.instance.ResetTimer();
            startGame(GameModel.GameMode.Tournament);
        }

        public void showTutorials()
        {
            GameMenuController.playClickSound();
            if (!tutorialScreensEnabled)
            {
                return;
            }

            fromPlayButton = false;
            tutorialsScreens.gameObject.SetActive(true);
        }

        public void hideTutorials()
        {
            GameMenuController.playClickSound();
            tutorialsScreens.gameObject.SetActive(false);
            if (fromPlayButton)
            {
                JsonPrefs.SetInt("tutorial", 1);
                PauseBtn.localScale = new Vector3(1, 1, 1);
                Timer.instance.ResetTimer();
                startGame(GameModel.GameMode.Tournament);
            }
        }

        public void onCharacterCustomizationClick()
        {
            if (inputReceiver)
            {
                blockInput();
                gameMenuController.showCharacterCustomization();
            }
        }

        private void startGame(GameModel.GameMode gameMode)
        {
            if (inputReceiver)
            {
                GameController.i.SetGameStarted(true);
                gameController.startGame(gameMode);
                customizeCharacterController.gameObject.SetActive(false);
            }
        }

        public void playUnlockSound()
        {
            AudioManager.i.PlayOneShot("unlock");
        }

        public void playFanfareSound()
        {
            AudioManager.i.PlayOneShot("fanfare");
        }

        public void blockInput()
        {
            inputReceiver = false;
        }

        public void unblockInput()
        {
            inputReceiver = true;
        }
    }
}