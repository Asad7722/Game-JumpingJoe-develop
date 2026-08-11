using UnityEngine;

namespace Games.JumpingJoe
{
    public class DragonCollider : MonoBehaviour
    {
        private Dragon dragon;

        void Awake()
        {
            dragon = GetComponentInParent<Dragon>();
        }

        [System.Obsolete]
        void OnTriggerEnter2D(Collider2D collider)
        {
            dragon.onCollide(collider);
        }
    }
}