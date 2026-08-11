using UnityEngine;

namespace Games.JumpingJoe
{
    public class FadeIn : MonoBehaviour
    {
        public Material material;
        public float duration;
        public float targetAlpha;
        private bool isFading;

        void Start()
        {
            material.color = new Color(material.color.r, material.color.g, material.color.b, 0);
        }

        public void run(float targetAlpha)
        {
            this.targetAlpha = targetAlpha;
            isFading = true;
        }

        void Update()
        {
            if (isFading && material.color.a < targetAlpha)
            {
                material.color = new Color(material.color.r, material.color.g, material.color.b,
                    Mathf.Min(targetAlpha, material.color.a + Time.deltaTime / duration));
            }
            else if (isFading && material.color.a > targetAlpha)
            {
                material.color = new Color(material.color.r, material.color.g, material.color.b,
                    Mathf.Max(targetAlpha, material.color.a - Time.deltaTime / duration));
            }
            else
            {
                isFading = false;
            }
        }

        void OnApplicationQuit()
        {
            material.color = new Color(material.color.r, material.color.g, material.color.b, 0);
        }
    }
}