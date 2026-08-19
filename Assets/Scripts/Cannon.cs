using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class Cannon : MonoBehaviour, Explodable
    {
        public float sleepTime = 2f;

        public GameObject cannonBallPrefab;
        public GameObject cannonSpriteGameObject;
        public GameObject destroyedParticleGameObject;
        public ParticleSystem destroyedParticles;
        public ParticleSystem shootParticles;

        private float timer;
        private int direction = 1;
        private bool isDestroyed;
        private Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Update()
        {
            if (!GameController.i.isGamePaused() && !isDestroyed && GameController.i.isPlaying())
            {
                timer += Time.deltaTime;
                if (timer >= sleepTime)
                {
                    startShooting();
                    timer = 0;
                }
            }
        }

        public void setDirection(int dir, float _sleepTime)
        {
            direction = dir;
            sleepTime = _sleepTime;
            timer = AutoRandom.Range(0, sleepTime);
        }

        private void startShooting()
        {
            animator.SetTrigger("shoot");
        }

        public void shoot()
        {
            if (!isDestroyed)
            {
                AudioManager.i.PlayOneShot("cannonball_shot");
                shootParticles.Play();
                Vector3 startPosition = new Vector3(transform.position.x + 3f * direction, transform.position.y,
                    cannonBallPrefab.transform.position.z);
                GameObject cannonball = (GameObject)Instantiate(cannonBallPrefab, startPosition, Quaternion.identity);
                cannonball.transform.parent = GameController.i.transform;
                // The cannon is bolted to the wall, but the ball it fires is a mover and has to
                // read as one.
                GameController.i.tintMovingObstacle(cannonball);
                cannonball.GetComponent<CannonBall>().setDirection(direction);
            }
        }

        [System.Obsolete]
        public void explode()
        {
            isDestroyed = true;
            destroyedParticles.startColor = GameController.i.getCurrentPalette().foreground;
            cannonSpriteGameObject.SetActive(false);
            destroyedParticleGameObject.SetActive(true);
            StartCoroutine(waitAndDestroy());
        }

        private IEnumerator waitAndDestroy()
        {
            yield return new WaitForSeconds(1.5f);
            Destroy(gameObject);
        }
    }
}