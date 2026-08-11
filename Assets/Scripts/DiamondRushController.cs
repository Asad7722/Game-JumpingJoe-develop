using UnityEngine;

namespace Games.JumpingJoe
{
    public class DiamondRushController : MonoBehaviour
    {
        private GameController gameController;
        private Animation anim;

        void Start()
        {
            gameController = GameObject.Find("GameController").GetComponent<GameController>();
            anim = GetComponent<Animation>();
        }

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (GameController.i.isGameOver() == false && collider.gameObject.name.Contains("Square Sprite"))
            {
                GetComponent<BoxCollider2D>().enabled = false;
                GameStats.i.runPickupDiamondRush++;
                anim.Play();
                gameController.diamondRushPickedUp();
            }
        }
    }
}