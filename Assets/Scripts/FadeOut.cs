using UnityEngine;

namespace Games.JumpingJoe
{
    public class FadeOut : MonoBehaviour
    {
        private TextMesh textMesh;
        public float fraction = 4;

        void Start()
        {
            textMesh = GetComponent<TextMesh>();
        }

        void Update()
        {
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b,
                textMesh.color.a - Time.deltaTime / fraction);
            if (textMesh.color.a <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}