using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class VerticalLayoutGroupAnimator : MonoBehaviour
    {
        public float animationDuration = 1f;
        public float delayBetweenChildren = 0.1f;

        private void Start()
        {
            AnimateChildren();
        }

        private void AnimateChildren()
        {
            RectTransform[] children = GetComponentsInChildren<RectTransform>();


            foreach (RectTransform child in children)
            {
                if (child != transform)
                {
                    CanvasGroup canvasGroup = child.gameObject.GetComponent<CanvasGroup>();
                    if (canvasGroup == null)
                    {
                        canvasGroup = child.gameObject.AddComponent<CanvasGroup>();
                    }


                    StartCoroutine(AnimateAlpha(canvasGroup));
                }
            }
        }

        private IEnumerator AnimateAlpha(CanvasGroup canvasGroup)
        {
            float elapsedTime = 0f;
            float startAlpha = canvasGroup.alpha;
            float endAlpha = 1f;


            while (elapsedTime < animationDuration)
            {
                float normalizedTime = elapsedTime / animationDuration;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, normalizedTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }


            canvasGroup.alpha = endAlpha;


            yield return new WaitForSeconds(delayBetweenChildren);
        }
    }
}