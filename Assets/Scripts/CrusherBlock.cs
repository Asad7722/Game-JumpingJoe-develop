using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class CrusherBlock : MonoBehaviour, Explodable
    {
        public GameObject leftBlock;
        public GameObject rightBlock;
        public ParticleSystem particles;

        public float sleepTime;
        public float deepSleepTime;
        public float crushedTime;
        public float crushSpeed;
        public float backSpeed;

        private GameController gameController;
        private CameraController cam;

        private const int STATE_SLEEP = 0;
        private const int STATE_CRUSHING = 1;
        private const int STATE_CRUSHED = 2;
        private const int STATE_BACK = 3;
        private const int STATE_DESTROYED = 4;

        private int state;
        private float timer;
        private bool isVisible;

        private float leftHideX;
        private float rightHideX;
        private float leftCenterX;
        private float rightCenterX;

        public float shakeStrength;
        private float blockY;

        public ParticleSystem destroyedSpikesLeftParticleSystem;
        public ParticleSystem destroyedSpikesRightParticleSystem;
        public GameObject destroyedLeft;
        public GameObject destroyedRight;
        public GameObject aliveLeft;
        public GameObject aliveRight;

        void Start()
        {
            gameController = transform.parent.GetComponent<GameController>();
            cam = Camera.main.gameObject.GetComponent<CameraController>();
            setState(STATE_SLEEP);
        }

        void Update()
        {
            if (!gameController.isGamePaused())
            {
                switch (state)
                {
                    case STATE_SLEEP:
                        timer += Time.deltaTime;
                        if (timer >= sleepTime)
                        {
                            openBlocks();
                            setState(STATE_CRUSHING);
                        }
                        else if (timer >= deepSleepTime)
                        {
                            shake();
                        }

                        break;
                    case STATE_CRUSHED:
                        timer += Time.deltaTime;
                        if (timer >= crushedTime)
                        {
                            setState(STATE_BACK);
                        }

                        break;
                }
            }
        }

        private bool triggered;

        public void OnSpecialMissionColliderTrigger(Collider2D collider)
        {
            if (!GameController.i.isGamePaused() && GameController.i.isGameStarted() && triggered == false &&
                state == STATE_CRUSHING)
            {
                triggered = true;
                EffectsController.i.nearMissSparkle(collider.transform.position);
            }
        }

        void FixedUpdate()
        {
            switch (state)
            {
                case STATE_CRUSHING:
                    leftBlock.transform.Translate(Vector3.right * Time.deltaTime * crushSpeed);
                    rightBlock.transform.Translate(Vector3.left * Time.deltaTime * crushSpeed);

                    if (leftBlock.transform.position.x >= leftCenterX ||
                        rightBlock.transform.position.x <= rightCenterX)
                    {
                        setState(STATE_CRUSHED);
                        closeBlocks();
                        particles.Play();
                        if (isVisible && !gameController.isInGameSoundMuted())
                        {
                            AudioManager.i.PlayOneShot("crushing_block");
                            cam.shake();
                        }
                    }

                    break;
                case STATE_BACK:
                    leftBlock.transform.Translate(Vector3.left * Time.deltaTime * backSpeed);
                    rightBlock.transform.Translate(Vector3.right * Time.deltaTime * backSpeed);

                    if (leftBlock.transform.position.x <= leftHideX || rightBlock.transform.position.x >= rightHideX)
                    {
                        setState(STATE_SLEEP);
                        openBlocks();
                    }

                    break;
            }
        }

        public void setBorders(float leftX, float rightX)
        {
            leftHideX = leftX + 1f;
            rightHideX = rightX - 1f;
            leftCenterX = leftHideX + (rightHideX - leftHideX) / 2 - 12.05f;
            rightCenterX = rightHideX - (rightHideX - leftHideX) / 2 + 12.05f;
            blockY = leftBlock.transform.position.y;
            openBlocks();
            particles.gameObject.transform.position = new Vector3(leftCenterX + (rightCenterX - leftCenterX) / 2,
                particles.gameObject.transform.position.y, particles.gameObject.transform.position.z);
        }

        private void openBlocks()
        {
            leftBlock.transform.position = new Vector3(leftHideX, blockY, leftBlock.transform.position.z);
            rightBlock.transform.position = new Vector3(rightHideX, blockY, leftBlock.transform.position.z);
        }

        private void closeBlocks()
        {
            leftBlock.transform.position = new Vector3(leftCenterX, blockY, leftBlock.transform.position.z);
            rightBlock.transform.position = new Vector3(rightCenterX, blockY, leftBlock.transform.position.z);
        }

        private void setState(int newState)
        {
            state = newState;
            timer = 0;
        }

        public void setVisible(bool visible)
        {
            isVisible = visible;
        }

        public void safeOpen()
        {
            if (state == STATE_CRUSHED || state == STATE_CRUSHING)
            {
                setState(STATE_BACK);
                disableColliders();
                StartCoroutine(waitAndEnableColliders(1f));
            }
        }

        private void disableColliders()
        {
            setCollidersEnabled(false);
        }

        private void enableColliders()
        {
            setCollidersEnabled(true);
        }

        private void setCollidersEnabled(bool enabled)
        {
            foreach (BoxCollider2D collider in GetComponentsInChildren<BoxCollider2D>())
            {
                collider.enabled = enabled;
            }
        }

        private IEnumerator waitAndEnableColliders(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            enableColliders();
        }

        private void shake()
        {
            leftBlock.transform.position = new Vector3(
                leftHideX + AutoRandom.Range(-shakeStrength, shakeStrength),
                blockY + +AutoRandom.Range(-shakeStrength, shakeStrength),
                leftBlock.transform.position.z);
            rightBlock.transform.position = new Vector3(
                rightHideX + AutoRandom.Range(-shakeStrength, shakeStrength),
                blockY + +AutoRandom.Range(-shakeStrength, shakeStrength),
                rightBlock.transform.position.z);
        }

        [System.Obsolete]
        public void explode()
        {
            setState(STATE_DESTROYED);
            destroyedSpikesLeftParticleSystem.startColor = GameController.i.getCurrentPalette().foreground;
            destroyedSpikesRightParticleSystem.startColor = GameController.i.getCurrentPalette().foreground;
            destroyedLeft.SetActive(true);
            destroyedRight.SetActive(true);
            aliveLeft.SetActive(false);
            aliveRight.SetActive(false);
            StartCoroutine(waitAndDestroy());
        }

        private IEnumerator waitAndDestroy()
        {
            yield return new WaitForSeconds(1.5f);
            Destroy(gameObject);
        }
    }
}