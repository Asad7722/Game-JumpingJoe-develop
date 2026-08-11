using UnityEngine;

namespace Games.JumpingJoe
{
    public class BrickController : MonoBehaviour
    {
        public Animation anim;

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.gameObject.name.Contains("Square Sprite"))
            {
                anim.Play("blink");
            }
        }
    }
}