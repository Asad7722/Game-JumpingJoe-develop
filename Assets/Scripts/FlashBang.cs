using UnityEngine;

namespace Games.JumpingJoe
{
    public class FlashBang : MonoBehaviour
    {
        public float speed;

        private CanvasGroup canvasGroup;
        private bool isFlashing;

        void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        void Update()
        {
            if (isFlashing)
            {
                canvasGroup.alpha = Mathf.Clamp01(canvasGroup.alpha - Time.deltaTime * speed);
                if (canvasGroup.alpha == 0)
                {
                    isFlashing = false;
                }
            }
        }

        public void flash()
        {
            isFlashing = true;
            canvasGroup.alpha = 1;
        }
    }
}