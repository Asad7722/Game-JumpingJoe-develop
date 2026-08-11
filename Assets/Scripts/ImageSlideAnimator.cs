using System;
using DG.Tweening;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class ImageSlideAnimator : MonoBehaviour
    {
        public RectTransform imageToAnimate;
        public float animationDuration = 0.5f;
        public float animationDurationDown = 1.5f;
        public float pauseAtCenterDuration = 2f;
        private Vector2 topPos;
        private Vector2 centerPos;
        private Vector2 bottomPos;
        public static event Action OnGameResumed;

        void OnEnable()
        {
            float screenHeight = Screen.height;
            centerPos = new Vector2(0, 0);
            topPos = new Vector2(0, screenHeight);
            bottomPos = new Vector2(0, -screenHeight * 1.25f);
            imageToAnimate.anchoredPosition = topPos;
            PlaySlideAnimation();
            Time.timeScale = 0;
        }

        public void PlaySlideAnimation()
        {
            imageToAnimate.DOAnchorPos(centerPos, animationDuration).SetUpdate(true)
                .OnComplete(() =>
                {
                    DOVirtual.DelayedCall(pauseAtCenterDuration, () =>
                    {
                        imageToAnimate.DOAnchorPos(bottomPos, animationDurationDown).SetUpdate(true)
                            .OnComplete(() =>
                            {
                                Time.timeScale = 1;
                                PlayerInactivityDetector.instance.StartInactivityTracking();
                                OnGameResumed?.Invoke();
                                GameController.i.KioskInstructionsGameObject.SetActive(false);
                            });
                    }).SetUpdate(true);
                });
        }
    }
}