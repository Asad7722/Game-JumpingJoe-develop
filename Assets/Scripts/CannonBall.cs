using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class CannonBall : MonoBehaviour, Explodable
    {
        public float speed;

        private bool isDestroyed;
        private int direction = 1;
        private Animator animator;
        public BoxCollider2D boxCollider;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void setDirection(int dir)
        {
            direction = dir;
            transform.localScale = new Vector3(-direction, 1f, 1f);
        }

        void FixedUpdate()
        {
            if (!isDestroyed)
            {
                transform.Translate(Vector3.right * direction * speed * Time.fixedDeltaTime);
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

        public void onCollide(Collider2D collider)
        {
            if (!isDestroyed && collider.gameObject.name.Contains("quad_0"))
            {
                explode();
            }
        }

        public void explode()
        {
            isDestroyed = true;
            boxCollider.enabled = false;
            animator.SetTrigger("explode");
            StartCoroutine(waitAndDestroy(0.5f));
            AudioManager.i.PlayOneShot("cannonball_hit");
        }

        private IEnumerator waitAndDestroy(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            Destroy(gameObject);
        }
    }
}