using UnityEngine;

namespace Games.JumpingJoe
{
    public class FadeOutTimer : MonoBehaviour
    {
        private TextMesh textMesh;
        public float fraction = 4;
        private bool isDestroyed;

        void Start()
        {
            textMesh = GetComponent<TextMesh>();
        }

        void Update()
        {
            if (!isDestroyed)
            {
                textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b,
                    textMesh.color.a - Time.deltaTime / fraction);
                if (textMesh.color.a <= 0)
                {
                    isDestroyed = true;
                    Timer.instance.timeRemaining += GameModel.TIME_ADDED_VALUE;
                    Destroy(gameObject);
                }
            }
        }
    }
}