using System.Collections;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using DG.Tweening;
using GO4.SDK;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;
using static Games.JumpingJoe.GameModel;

namespace Games.JumpingJoe
{
    public class TournamentEndScreen : MonoBehaviour
    {
        public float gameScoreMultiplier = 1.0f;
        public float magnetMultiplier = 2.0f;
        public float diamondMultiplier = 2.0f;
        public float bombMultiplier = 4.0f;
        public float zoomMultiplier = 2.0f;
        public float deathMultiplier = 2.0f;
        public float boostMultiplier = 2.0f;
        public Text magnetText, diamondText, bombText, gameScoreText, deathScoreText, boostScoreText, totalScoreText;

        public Text magnetTextMultiplier,
            diamondTextMultiplier,
            bombTextMultiplier,
            deathTextMultiplier,
            boostScoreTextMultiplier,
            gameScoreTextMultiplier;

        public GameObject magnetGameObject,
            diamondGameObject,
            bombGameObject,
            deathGameObject,
            boostGameObject,
            gameScoreGameObject,
            totalScoreGameObject;

        public int magnetScore, diamondScore, bombScore, gameScore, deathScore, boostScore, totalScore;
        public Button submitbtn;
        public float fadeTime = 1f;
        public CanvasGroup canvasGroup;
        public RectTransform rectTransform;
        public List<GameObject> items = new();
        public GameController gameController;

        [Inject] private GO4SDK _sdk;

        private void InitializeUIElements()
        {
            canvasGroup.alpha = 0f;
            rectTransform.anchoredPosition = new Vector2(0f, -1000f);
        }

        private IEnumerator PlayGameObjectAnimations()
        {
            PanelFadeIn();
            foreach (var gameObject in items)
            {
                yield return gameObject.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBounce).WaitForCompletion();
                if (gameObject == magnetGameObject)
                    StartCoroutine(AnimateScore(magnetText, magnetScore));
                else if (gameObject == diamondGameObject)
                    StartCoroutine(AnimateScore(diamondText, diamondScore));
                else if (gameObject == bombGameObject)
                    StartCoroutine(AnimateScore(bombText, bombScore));
                else if (gameObject == gameScoreGameObject)
                    StartCoroutine(AnimateScore(gameScoreText, gameScore));
                else if (gameObject == deathGameObject)
                {
                    StartCoroutine(AnimateScore(deathScoreText, deathScore));
                }
                else if (gameObject == boostGameObject)
                {
                    StartCoroutine(AnimateScore(boostScoreText, boostScore));
                }
                else if (gameObject == totalScoreGameObject)
                {
                    StartCoroutine(AnimateScore(totalScoreText, totalScore));
                }
            }

            submitbtn.gameObject.SetActive(true);
        }

        private IEnumerator AnimateScore(Text scoreText, int targetScore)
        {
            int currentValue = 0;
            yield return DOTween.To(() => currentValue, x => currentValue = x, targetScore, 0.5f)
                .SetEase(Ease.Linear)
                .OnUpdate(() => { scoreText.text = currentValue.ToString(); });
        }

        private void PanelFadeIn()
        {
            canvasGroup.alpha = 0f;
            rectTransform.DOAnchorPosY(0f, 1f).SetEase(Ease.OutElastic);
            canvasGroup.DOFade(1f, 1f);
        }

        private void PanelFadeOut()
        {
            canvasGroup.DOFade(0f, 1f);
            rectTransform.DOAnchorPosY(-1000f, 1f).SetEase(Ease.InOutQuint);
        }

        IEnumerator ItemsAnimation()
        {
            foreach (var item in items)
            {
                item.transform.localScale = Vector3.zero;
            }

            foreach (var item in items)
            {
                item.transform.DOScale(1f, fadeTime).SetEase(Ease.OutBounce).OnStart(() =>
                    {
                        AudioManager.i.PlayOneShot("ItemAppear");
                    })
                    .OnComplete(() => { });
                ;
                yield return new WaitForSeconds(0.25f);
            }
        }

        public void OnEnable()
        {
            AudioManager.i.StopAllSounds();
            AudioManager.i.PlayMusicWithDelay(gameMode, 0.1f);
            submitbtn.gameObject.SetActive(false);
            GameController.i.scoreModel.addScore(
                Mathf.Abs((int)Mathf.RoundToInt(Timer.instance.numberofDeaths * deathMultiplier)));
            magnetScore = Mathf.RoundToInt(GameStats.i.runPickupMagnet * magnetMultiplier);
            diamondScore = Mathf.RoundToInt(GameStats.i.runPickupDiamond * diamondMultiplier);
            bombScore = Mathf.RoundToInt(GameStats.i.runPickupBomb * bombMultiplier);
            gameScore = Mathf.RoundToInt((GameController.i.scoreModel.score) * gameScoreMultiplier);
            PanelFadeIn();
            magnetGameObject.SetActive(true);
            diamondGameObject.SetActive(true);
            bombGameObject.SetActive(true);
            gameScoreGameObject.SetActive(true);
            if (GameStats.i.runUseBoost)
            {
                boostScore = (int)(200 * boostMultiplier);
                boostGameObject.SetActive(true);
            }
            else
            {
                boostGameObject.SetActive(false);
            }

            if (Timer.instance != null)
            {
                deathScore = (int)Mathf.RoundToInt(Timer.instance.numberofDeaths * deathMultiplier);
            }

            gameScoreTextMultiplier.text = $"({gameScoreMultiplier} * {GameController.i.scoreModel.score})";
            diamondTextMultiplier.text = $"({diamondMultiplier} * {GameStats.i.runPickupDiamond})";
            bombTextMultiplier.text = $"({bombMultiplier} * {GameStats.i.runPickupBomb})";
            magnetTextMultiplier.text = $"({magnetMultiplier} * {GameStats.i.runPickupMagnet})";
            boostScoreTextMultiplier.text = $"({boostMultiplier} * {200})";
            if (Timer.instance != null)
            {
                deathTextMultiplier.text = $"({deathMultiplier} * {Timer.instance.numberofDeaths})";
            }

            totalScore = gameScore + magnetScore + diamondScore + bombScore + deathScore + boostScore;
            if (totalScore < 0)
            {
                totalScore = 0;
            }

            StartCoroutine(ItemsAnimation());
            InitializeUIElements();
            StartCoroutine(PlayGameObjectAnimations());
        }

        public void backToMenu()
        {
            ObscuredInt finalScore = totalScore;
            TutorialManager.isTutorialShown = false;
            if (!_sdk.SubmitScore(finalScore))
            {
                // The scene reload runs InitializeGame again, which only stops at the main menu
                // when the mode is Undefined. Without this the still-Tournament mode fast-forwards
                // the menu and drops the player straight into another run.
                GameModel.gameMode = GameModel.GameMode.Undefined;
                SceneManager.LoadScene("GameScene_JumpingJoe");
            }
        }

        private void OnDisable()
        {
            PanelFadeOut();
        }
    }
}