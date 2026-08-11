using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class Volcano : MonoBehaviour, Explodable
    {
        public float sleepTime = 2f;
        public float eruptTime = 1f;

        public GameObject spriteGameObject;
        public GameObject destroyedParticleGameObject;
        public ParticleSystem destroyedParticles;
        public ParticleSystem eruptParticles;
        public GameObject lavaScalerGameObject;
        public BoxCollider2D boxCollider;

        [HideInInspector] public bool isAlreadyHit;

        private Animator animator;
        private float timer;
        private float eruptTimer;
        private bool isDestroyed;

        private bool isErupting;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Update()
        {
            if (!GameController.i.isGamePaused() && !isDestroyed)
            {
                if (eruptTimer == 0)
                {
                    timer += Time.deltaTime;
                    if (!isErupting && timer >= sleepTime - 1f)
                    {
                        erupt();
                    }

                    if (timer >= sleepTime)
                    {
                        timer = sleepTime;
                        eruptTimer = eruptTime;
                    }
                }
                else
                {
                    eruptTimer -= Time.deltaTime;
                    if (eruptTimer <= 0)
                    {
                        isErupting = false;
                        eruptTimer = 0;
                        timer = 0;
                    }
                }

                lavaScalerGameObject.transform.localScale =
                    new Vector3(1 - Mathf.InverseLerp(0, sleepTime, timer), 1f, 1f);
            }
        }

        public void setSleepTime(float _sleepTime)
        {
            sleepTime = _sleepTime;
            timer = AutoRandom.Range(0, sleepTime - 1f);
        }

        private void erupt()
        {
            isAlreadyHit = false;
            isErupting = true;
            eruptParticles.Play();
            animator.SetTrigger("erupt");
        }

        public void playEruptSound()
        {
            AudioManager.i.PlayOneShot("vulcano_erupt");
        }

        [System.Obsolete]
        public void explode()
        {
            isDestroyed = true;
            destroyedParticles.startColor = GameController.i.getCurrentPalette().foreground;
            spriteGameObject.SetActive(false);
            destroyedParticleGameObject.SetActive(true);
            StartCoroutine(waitAndDestroy());
        }

        private IEnumerator waitAndDestroy()
        {
            yield return new WaitForSeconds(1.5f);
            Destroy(gameObject);
        }

        public bool hit()
        {
            bool hit = !isAlreadyHit;
            isAlreadyHit = true;
            return hit;
        }
    }
}