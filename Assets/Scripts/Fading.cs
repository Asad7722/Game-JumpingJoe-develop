using UnityEngine;

namespace Games.JumpingJoe
{
    public class Fading : MonoBehaviour
    {
        public Texture2D fadeOutTexture;
        private float fadeSpeed = 0.8f;

        private int drawDepth = -1000;
        private float alpha = 1.0f;
        private int fadeDir;

        void OnGUI()
        {
            if (fadeDir != 0)
            {
                alpha += fadeDir * fadeSpeed * Time.deltaTime;
                alpha = Mathf.Clamp01(alpha);

                if (fadeDir < 0 && alpha < 0.05f)
                {
                    alpha = 0;
                    fadeDir = 0;
                }
                else if (fadeDir > 0 && alpha > 0.95f)
                {
                    alpha = 1;
                    fadeDir = 0;
                }
            }

            GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, alpha);
            GUI.depth = drawDepth;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fadeOutTexture);
        }

        public float BeginFade(int direction, float speed)
        {
            fadeDir = direction;
            fadeSpeed = speed;
            return fadeSpeed;
        }
    }
}