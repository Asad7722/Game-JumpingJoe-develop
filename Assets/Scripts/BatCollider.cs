using UnityEngine;

namespace Games.JumpingJoe
{
    public class BatCollider : MonoBehaviour
    {
        private Bat bat;

        void Awake()
        {
            bat = GetComponentInParent<Bat>();
        }

        [System.Obsolete]
        void OnTriggerEnter2D(Collider2D collider)
        {
            bat.onCollide(collider);
        }
    }
}