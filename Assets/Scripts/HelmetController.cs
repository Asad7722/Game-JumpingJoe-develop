using UnityEngine;

namespace Games.JumpingJoe
{
    public class HelmetController : MonoBehaviour
    {
        public GameObject spriteContainer;
        public GameObject fragmentsContainer;
        public GameObject fragmentLeft;
        public GameObject fragmentRight;

        public SpriteRenderer shieldImage;
        public SpriteRenderer shieldChunk1Image;
        public SpriteRenderer shieldChunk2Image;

        private bool destroy;
        private float fragmentAlpha = 1f;

        void Update()
        {
            if (destroy)
            {
                fragmentAlpha = Mathf.Clamp01(fragmentAlpha - Time.deltaTime);

                SpriteRenderer sr = fragmentLeft.GetComponent<SpriteRenderer>();
                Color color = new Color(sr.color.r, sr.color.g, sr.color.b, fragmentAlpha);
                sr.color = color;

                sr = fragmentRight.GetComponent<SpriteRenderer>();
                color = new Color(sr.color.r, sr.color.g, sr.color.b, fragmentAlpha);
                sr.color = color;

                if (fragmentAlpha == 0)
                {
                    Destroy(fragmentsContainer);
                    Destroy(gameObject);
                }
            }
        }

        public void collideSound()
        {
            AudioManager.i.PlayOneShot("collide_helmet_active");
        }

        public void destruct()
        {
            destroy = true;
            fragmentsContainer.transform.parent = null;
            spriteContainer.SetActive(false);
            fragmentsContainer.SetActive(true);

            Rigidbody2D rb = fragmentLeft.GetComponent<Rigidbody2D>();
            rb.AddForce(new Vector2(AutoRandom.Range(-100f, -50f), AutoRandom.Range(50f, 100f)));
            rb.AddTorque(100f);

            rb = fragmentRight.GetComponent<Rigidbody2D>();
            rb.AddForce(new Vector2(AutoRandom.Range(50f, 100f), AutoRandom.Range(500f, 100f)));
            rb.AddTorque(-100f);
        }

        public void hide()
        {
            spriteContainer.SetActive(false);
        }

        public void setSprites(Sprite shield, Sprite shieldChunk1, Sprite shieldChunk2)
        {
            shieldImage.sprite = shield;
            shieldChunk1Image.sprite = shieldChunk1;
            shieldChunk2Image.sprite = shieldChunk2;
        }
    }
}