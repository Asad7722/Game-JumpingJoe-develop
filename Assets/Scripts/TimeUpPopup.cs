using System;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class TimeUpPopup : MonoBehaviour
    {
        public float fadeInDuration = 0.5f;
        public float displayDuration = 1f;
        public float fadeOutDuration = 0.5f;

        private CanvasGroup canvasGroup;


        public event Action OnPopupComplete;

        private void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            PlayPopupAnimation();
        }

        private void PlayPopupAnimation()
        {
            StartCoroutine(ShowPopup());
        }

        private System.Collections.IEnumerator ShowPopup()
        {
            float elapsedTime = 0f;
            while (elapsedTime < fadeInDuration)
            {
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }


            canvasGroup.alpha = 1f;


            yield return new WaitForSeconds(displayDuration);


            elapsedTime = 0f;
            while (elapsedTime < fadeOutDuration)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }


            canvasGroup.alpha = 0f;


            OnPopupComplete?.Invoke();


            Destroy(gameObject.transform.parent.gameObject);
        }
    }
}