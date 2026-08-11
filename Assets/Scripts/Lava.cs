using UnityEngine;

namespace Games.JumpingJoe
{
    public class Lava : MonoBehaviour
    {
        public GameController gameController;
        public SquareController squareController;
        public float maxLavaDistance = 8f;
        public float speed = 3f;
        private GameObject target;

        void Update()
        {
            if (GameController.i != null && GameController.i.IsInitialized)
            {
                speed = gameController.getCurrentLevel().lavaSpeed;
            }
        }

        void FixedUpdate()
        {
            if (gameController.isPlaying() && target != null && !squareController.isBoosting())
            {
                Timer.instance.timerIsRunning = true;
            }

            if (gameController.isPlaying() && target != null && !squareController.isBoosting() &&
                gameController.CurrentPlayerState == GameController.PlayerState.Moving)
            {
                GameController.i.isFirstGame = false;
                TutorialManager.i.HideActiveTutorial();
                GameController.i.showPause();
                float distanceToTarget = target.transform.position.y - transform.position.y;
                if (distanceToTarget > maxLavaDistance)
                {
                    transform.position = new Vector3(transform.position.x,
                        target.transform.position.y - maxLavaDistance, transform.position.z);
                }
                else if (distanceToTarget < 0.2f)
                {
                    gameController.explodeSquare();
                    GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_LAVA;
                }
                else
                {
                    transform.Translate(Vector3.up * Time.deltaTime * speed);
                }
            }

            transform.rotation = new Quaternion(gameController.cameraGameObject.transform.rotation.x,
                gameController.cameraGameObject.transform.rotation.y,
                gameController.cameraGameObject.transform.rotation.z,
                gameController.cameraGameObject.transform.rotation.w);
        }

        public void follow(GameObject target)
        {
            this.target = target;
        }

        public void resetPosition()
        {
            transform.position = new Vector3(transform.position.x, target.transform.position.y - maxLavaDistance,
                transform.position.z);
        }
    }
}