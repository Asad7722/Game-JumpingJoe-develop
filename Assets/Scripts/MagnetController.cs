using UnityEngine;

namespace Games.JumpingJoe
{
    public class MagnetController : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D collider)
        {
            if (GameController.i.isGameOver() == false && collider.gameObject.name.Contains("Square Sprite"))
            {
                GameController.i.square.playPickupSound();
                GameStats.i.runPickupMagnet++;
                Hand.i.takeItem(Hand.Items.Magnet);
                GetComponent<Animation>().Play();
                AudioManager.i.PlayOneShot("magnet_pickup");
            }
        }
    }
}