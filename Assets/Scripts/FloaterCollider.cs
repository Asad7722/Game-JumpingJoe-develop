using UnityEngine;

namespace Games.JumpingJoe
{
    public class FloaterCollider : MonoBehaviour
    {
        private Floater floater;

        void Awake()
        {
            floater = GetComponentInParent<Floater>();
        }

        void OnTriggerEnter2D(Collider2D collider)
        {
            floater.onCollide(collider);
        }
    }
}