using UnityEngine;

namespace Games.JumpingJoe
{
    public class ControllersBtnsWidthAdjuster : MonoBehaviour
    {
        public GameObject leftButton;
        public GameObject rightButton;

        void Start()
        {
            if (leftButton == null || rightButton == null)
            {
                return;
            }

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                return;
            }

            RectTransform canvasRectTransform = canvas.GetComponent<RectTransform>();
            if (canvasRectTransform == null)
            {
                return;
            }


            float canvasHalfWidth = canvasRectTransform.rect.width / 2f;


            RectTransform leftButtonRectTransform = leftButton.GetComponent<RectTransform>();
            if (leftButtonRectTransform != null)
            {
                leftButtonRectTransform.anchorMin = new Vector2(0f, 0.5f);
                leftButtonRectTransform.anchorMax = new Vector2(0f, 0.5f);


                leftButtonRectTransform.sizeDelta = new Vector2(canvasHalfWidth, canvasRectTransform.rect.height);


                leftButtonRectTransform.anchoredPosition = new Vector2(canvasHalfWidth / 2f, 0f);
            }


            RectTransform rightButtonRectTransform = rightButton.GetComponent<RectTransform>();
            if (rightButtonRectTransform != null)
            {
                rightButtonRectTransform.anchorMin = new Vector2(1f, 0.5f);
                rightButtonRectTransform.anchorMax = new Vector2(1f, 0.5f);


                rightButtonRectTransform.sizeDelta = new Vector2(canvasHalfWidth, canvasRectTransform.rect.height);


                rightButtonRectTransform.anchoredPosition = new Vector2(-canvasHalfWidth / 2f, 0f);
            }
        }
    }
}