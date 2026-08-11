using UnityEngine;

namespace Games.JumpingJoe
{
    public class Floater : Spikes
    {
        public GameObject shadow;
        public ParticleSystem circleParticleSystem;
        public int direction = 1;
        public float speed = 5f;

        private bool isDestroyed;

        void Start()
        {
            direction = AutoRandom.Range(0, 2) == 0 ? 1 : -1;
        }

        void FixedUpdate()
        {
            if (!GameController.i.isGamePaused() && !isDestroyed)
            {
                transform.Translate(Vector3.right * direction * speed * Time.fixedDeltaTime);
                spriteGameObject.transform.Rotate(new Vector3(0, 0, -direction * speed * 30 * Time.fixedDeltaTime));
                if (shadow != null)
                {
                    shadow.transform.rotation = spriteGameObject.transform.rotation;
                }
            }
        }

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (!GameController.i.isGamePaused() && GameController.i.isGameStarted() &&
                collider.gameObject.name.Contains("Square Sprite"))
            {
                EffectsController.i.nearMissSparkle(collider.transform.position);
            }
        }

        [System.Obsolete]
        public void onCollide(Collider2D collider)
        {
            if (collider.gameObject.name.Contains("quad_0"))
            {
                direction = collider.transform.position.x > transform.position.x ? -1 : 1;
            }
            else if (collider.gameObject.name.Contains("destroyer"))
            {
                explode();
            }
        }

        [System.Obsolete]
        public override void explode()
        {
            isDestroyed = true;
            circleParticleSystem.startColor = GameController.i.getCurrentPalette().foreground;
            base.explode();
            if (shadow != null)
            {
                shadow.SetActive(false);
            }
        }
    }
}