using UnityEngine;

namespace Games.JumpingJoe
{
    public class SquareSprite : MonoBehaviour
    {
        public GameObject boostAnimGameObject;
        public GameObject[] particlesGameObjects;
        public GameObject trailContainerGameObject;
        public GameObject helmetContainerGameObject;
        public SpriteRenderer spriteRenderer;
        public ParticleSystem magnetParticles;

        private GameController game;
        private Animation anim;
        private Rigidbody2D rigid;
        private TrailController trailController;

        private HelmetController helmetController;

        private BoxCollider2D boxCollider;
        public CloudEffect cloudEffect;

        private float jumpPitch;
        public float maxJumpPitch;
        public float minJumpPitch;
        public float jumpPitchGain;
        public float jumpPitchResetTime;
        private float lastJumpTime;

        public TrailController TrailController
        {
            get { return trailController; }
        }

        void Start()
        {
            game = GameObject.Find("GameController").GetComponent<GameController>();

            rigid = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
            anim = GetComponent<Animation>();
            anim.PlayQueued("idle");
        }

        void Update()
        {
            if (lastJumpTime < game.getRunTimer() - jumpPitchResetTime)
            {
                jumpPitch = minJumpPitch;
            }
        }

        public bool canMove()
        {
            return isIdle();
        }

        public void jumpRight()
        {
            playJumpSound();
            anim.Play("jump_right");
            anim.PlayQueued("idle");
            trailController.onJump();
        }

        public void jumpLeft()
        {
            playJumpSound();
            anim.Play("jump_left");
            anim.PlayQueued("idle");
            trailController.onJump();
        }

        private void playJumpSound()
        {
            lastJumpTime = game.getRunTimer();
            jumpPitch = Mathf.Clamp(jumpPitch + jumpPitchGain, minJumpPitch, maxJumpPitch);
            AudioManager.i.PlaySound("character_jump", jumpPitch);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            anim.Stop();
        }

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (GameController.i.isGameOver())
            {
                if (collider.gameObject.name.Contains("Crusher"))
                {
                    collideCrusherBlock(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("bar"))
                {
                    collideBrick();
                }
                else if (collider.gameObject.name.Contains("quad_0"))
                {
                    collideBorder();
                }
            }
            else
            {
                if (collider.gameObject.name.Contains("Diamond Sprite"))
                {
                    collideDiamond(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Cloud Container"))
                {
                    collideEye(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Spikes Sprite"))
                {
                    collideSpikes(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Floater Sprite"))
                {
                    collideFloater(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Dragon Sprite"))
                {
                    collideDragon(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Bat Sprite"))
                {
                    collideBat(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Crusher"))
                {
                    collideCrusherBlock(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("bar"))
                {
                    collideBrick();
                }
                else if (collider.gameObject.name.Contains("quad_0"))
                {
                    collideBorder();
                }
                else if (collider.gameObject.name.Contains("Bomb Sprite"))
                {
                    collideBombPickup(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Cannonball Outer Sprite"))
                {
                    collideCannonball(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Volcano Sprite"))
                {
                    collideVolcano(collider.gameObject);
                }
                else if (collider.gameObject.name.Contains("Hat Sprite"))
                {
                    collideHatPickup(collider.gameObject);
                }
            }
        }

        private void collideHatPickup(GameObject collider)
        {
            AudioManager.i.PlayOneShot("pickup_diamond");
            game.pickupHat(collider);
        }

        private void collideDiamond(GameObject collider)
        {
            AudioManager.i.PlayOneShot("pickup_diamond");
            game.pickupDiamondAndDestroy(collider);
        }

        private void collideEye(GameObject collider)
        {
            AudioManager.i.PlayOneShot("zoom_in");
            game.pickupEye(collider);
        }

        private void collideSpikes(GameObject collider)
        {
            collideObstacle<Spikes>(collider, GameStats.DEATH_CAUSE_SPIKE);
        }

        private void collideFloater(GameObject collider)
        {
            collideObstacle<Floater>(collider, GameStats.DEATH_CAUSE_FLOATER);
        }

        private void collideDragon(GameObject collider)
        {
            collideObstacle<Dragon>(collider, GameStats.DEATH_CAUSE_DRAGON);
        }

        private void collideBat(GameObject collider)
        {
            collideObstacle<Bat>(collider, GameStats.DEATH_CAUSE_BAT);
        }

        private void collideCannonball(GameObject collider)
        {
            if (!game.isGameOver())
            {
                collider.GetComponentInParent<CannonBall>().explode();
                if (isWearingHelmet())
                {
                    destroyHelmet();
                }
                else
                {
                    endCloud();
                    game.explodeSquare();
                    GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_CANNON;
                }
            }
        }

        private void collideVolcano(GameObject collider)
        {
            if (!game.isGameOver())
            {
                Volcano volcano = collider.GetComponentInParent<Volcano>();
                if (volcano.hit())
                {
                    if (isWearingHelmet())
                    {
                        destroyHelmet();
                    }
                    else
                    {
                        endCloud();
                        game.explodeSquare();
                        GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_VOLCANO;
                    }
                }
            }
        }

        [System.Obsolete]
        private void collideObstacle<T>(GameObject collider, string colliderName) where T : Spikes
        {
            if (!game.isGameOver())
            {
                if (isWearingHelmet())
                {
                    destroyHelmet();
                    collider.GetComponentInParent<T>().explode();
                }
                else
                {
                    endCloud();
                    game.explodeSquare();
                    GameStats.i.runDeathCause = colliderName;
                    collider.GetComponentInParent<T>().explode();
                }
            }
        }

        [System.Obsolete]
        private void collideCrusherBlock(GameObject collider)
        {
            if (!game.isGameOver())
            {
                if (isWearingHelmet())
                {
                    collider.GetComponentInParent<CrusherBlock>().safeOpen();
                    destroyHelmet();
                }
                else
                {
                    endCloud();
                    collider.GetComponentInParent<CrusherBlock>().explode();
                    game.explodeSquare();
                    GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_CRUSHER;
                }
            }
        }

        private void collideBombPickup(GameObject collider)
        {
            AudioManager.i.PlayOneShot("bomb_pickup");
            game.pickupBomb(collider);
        }

        private void collideBrick()
        {
            foreach (GameObject particles in particlesGameObjects)
            {
                particles.GetComponent<ParticleSystem>().Play();
            }
        }

        private void collideBorder()
        {
            if (!rigid.isKinematic)
            {
                rigid.isKinematic = true;
                endCloud();
                game.explodeSquare();
                GameStats.i.runDeathCause = GameStats.DEATH_CAUSE_FALL;
            }
        }

        public bool isWearingHelmet()
        {
            return helmetController != null;
        }

        public void destroyHelmet()
        {
            SkillsModel.shieldDurability--;
            game.onDestroyHelmet();
            helmetController.collideSound();
            if (SkillsModel.shieldDurability == 0)
            {
                helmetController.destruct();
                helmetController = null;
            }
        }

        public void wearShield(GameObject shieldPrefab, ShieldVisualModel.ShieldData shieldData)
        {
            if (!isWearingHelmet())
            {
                GameObject helmet = (GameObject)Instantiate(shieldPrefab, helmetContainerGameObject.transform.position,
                    helmetContainerGameObject.transform.rotation);
                helmet.transform.parent = helmetContainerGameObject.transform;
                helmetController = helmet.GetComponent<HelmetController>();
                helmetController.setSprites(shieldData.getSprite(), shieldData.getSpriteChunk1(),
                    shieldData.getSpriteChunk2());
            }
        }

        public void hideShield()
        {
            if (isWearingHelmet())
            {
                helmetController.hide();
            }
        }

        public void fall()
        {
            rigid.angularDamping = 1f;
            rigid.gravityScale = 8f;
            AudioManager.i.PlayOneShot("fall_game_over");
        }

        public void playExplodeSound()
        {
            AudioManager.i.PlayOneShot("explode");
        }

        public void playMainCheckpointSound()
        {
            AudioManager.i.PlayOneShot("main_checkpoint");
        }

        public void playScoreSound()
        {
            AudioManager.i.PlayOneShot("score");
        }

        public void playZoomOutSound()
        {
            AudioManager.i.PlayOneShot("zoom_out");
        }

        public void playBombSound()
        {
            AudioManager.i.PlayOneShot("bomb_active");
        }

        public void playPickupSound()
        {
            AudioManager.i.PlayOneShot("pickup_diamond");
        }

        public bool isIdle()
        {
            if (anim == null)
            {
                anim = GetComponent<Animation>();
            }

            return anim.IsPlaying("idle");
        }

        public void setSprite(Sprite sprite)
        {
            spriteRenderer.sprite = sprite;
        }

        public void setTrail(GameObject trailPrefab)
        {
            if (trailController != null)
            {
                Destroy(trailController.gameObject);
            }

            GameObject trail = (GameObject)Instantiate(trailPrefab, trailContainerGameObject.transform.position,
                Quaternion.identity);
            trail.transform.parent = trailContainerGameObject.transform;
            trailController = trail.GetComponent<TrailController>();
        }

        public void startBoost()
        {
            boxCollider.enabled = false;
            trailController.startEmiting();
            AudioManager.i.PlayOneShot("boost_start");
            boostAnimGameObject.SetActive(true);
        }

        public void endBoost()
        {
            boxCollider.enabled = true;
            trailController.endEmiting();
            boostAnimGameObject.SetActive(false);
            anim.Play("idle");
            AudioManager.i.StopSound("boost_start");
        }

        public void startMagnet()
        {
            magnetParticles.Play();
            AudioManager.i.PlayOneShot("magnet");
            GameController.i.useMagnet();
        }

        public void endMagnet()
        {
            magnetParticles.Stop();
        }

        public void endCloud()
        {
            cloudEffect.hide();
        }

        public void playBornAnimation()
        {
            GetComponent<Animation>().Play("born");
        }
    }
}