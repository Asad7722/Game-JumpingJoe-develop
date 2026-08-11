using UnityEngine;

namespace Games.JumpingJoe
{
    public class SquareController : MonoBehaviour
    {
        public GameController gameController;
        public CharactersModel charactersModel;
        public GameObject squareSpritePrefab;
        public TrailsModel trailsModel;
        public Lava lava;
        public SquareSprite squareSprite;
        private Vector3 lastPosition;
        private Vector3? boostTarget;
        public float boostSpeed = 30f;
        private float boostLineProgress;
        private bool isExploded;
        private Vector3 startPosition;

        void Start()
        {
            startPosition = transform.position;
        }

        void FixedUpdate()
        {
            updateBoost(Time.fixedDeltaTime);
        }

        void Update()
        {
            if (!isExploded && squareSprite != null
                            && Camera.main.transform.position.y - Camera.main.orthographicSize >
                            squareSprite.transform.position.y)
            {
                playExplodeSound();
            }
        }

        public void setSquarePrefab(int id, bool playBornAnimation)
        {
            if (id == -2)
            {
                return;
            }

            if (squareSprite != null)
            {
                Destroy(squareSprite.gameObject);
            }

            if (id == -1)
            {
                id = charactersModel.getRandomItemId();
            }

            CharactersModel.CharacterData charData = charactersModel.getItemById(id);
            Vector3 position = transform.position;
            position.y -= 0.1f;
            GameObject squareSpriteGO =
                (GameObject)Instantiate(squareSpritePrefab, position, squareSpritePrefab.transform.rotation);
            squareSpriteGO.transform.parent = transform;
            squareSprite = squareSpriteGO.GetComponent<SquareSprite>();
            squareSprite.setSprite(charData.getSprite());
            if (playBornAnimation)
            {
                squareSprite.playBornAnimation();
            }

            lava.follow(squareSprite.gameObject);
        }

        public void setTrailPrefab(GameObject trailPrefab)
        {
            squareSprite.setTrail(trailPrefab);
        }

        public bool canMove()
        {
            return squareSprite.canMove();
        }

        public void moveRight()
        {
            transform.Translate(new Vector3(3, 4, 0));
            squareSprite.jumpRight();
        }

        public void moveLeft()
        {
            transform.Translate(new Vector3(-3, 4, 0));
            squareSprite.jumpLeft();
        }

        public void fall()
        {
            squareSprite.fall();
        }

        public void playExplodeSound()
        {
            if (!isExploded)
            {
                isExploded = true;
                squareSprite.playExplodeSound();
            }
        }

        public void playZoomOutSound()
        {
            squareSprite.playZoomOutSound();
        }

        public void playScoreSound()
        {
            squareSprite.playScoreSound();
        }

        public void playBombSound()
        {
            squareSprite.playBombSound();
        }

        public void playMainCheckpointSound()
        {
            squareSprite.playMainCheckpointSound();
        }

        public void playPickupSound()
        {
            squareSprite.playPickupSound();
        }

        public bool isIdle()
        {
            return squareSprite.isIdle();
        }

        public void reanimate()
        {
            transform.position = lastPosition;
            setSquarePrefab(charactersModel.getCurrentItem().getId(), false);
            setTrailPrefab(trailsModel.getCurrentItem().getPrefab());
            lava.resetPosition();
            isExploded = false;
        }

        public void resetLastPosition()
        {
            lastPosition = transform.position;
        }

        public Vector3 getLastPosition()
        {
            return lastPosition;
        }

        public void wearShield(GameObject shieldPrefab, ShieldVisualModel.ShieldData shieldData)
        {
            squareSprite.wearShield(shieldPrefab, shieldData);
        }

        public void hideShield()
        {
            squareSprite.hideShield();
        }

        public void updateBoost(float deltaTime)
        {
            if (boostTarget != null && !gameController.isGamePaused())
            {
                float step = boostSpeed * deltaTime;
                boostLineProgress += step;
                transform.position = Vector3.MoveTowards(transform.position, boostTarget.Value, step);
                if (boostLineProgress >= 3.9f)
                {
                    boostLineProgress -= 4;
                    gameController.nextLine();
                }

                if (transform.position.Equals(boostTarget.Value))
                {
                    gameController.endBoost();
                }
            }
        }

        public void startBoost(int lines, float xPos)
        {
            boostTarget = new Vector3(xPos, startPosition.y + lines * 4, transform.position.z);
            squareSprite.startBoost();
        }

        public void endBoost()
        {
            boostTarget = null;
            squareSprite.endBoost();
        }

        public bool isBoosting()
        {
            return boostTarget != null;
        }

        public bool isWearingShield()
        {
            return squareSprite.isWearingHelmet();
        }

        public void startMagnet()
        {
            GameController.i.indicatorsController.ShowIndicator(IndicatorsController.IndicatorType.Magnet);
            squareSprite.startMagnet();
        }

        public void endMagnet()
        {
            GameController.i.indicatorsController.HideIndicator(IndicatorsController.IndicatorType.Magnet);
            squareSprite.endMagnet();
        }

        public void endCloud()
        {
            squareSprite.endCloud();
        }
    }
}