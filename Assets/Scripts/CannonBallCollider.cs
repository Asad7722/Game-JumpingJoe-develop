using UnityEngine;

namespace Games.JumpingJoe
{
    public class CannonBallCollider : MonoBehaviour
    {
        private CannonBall cannonball;
        private float delayed = 0.1f;

        void Awake()
        {
            cannonball = GetComponentInParent<CannonBall>();
        }

        void Update()
        {
            if (delayed > 0)
            {
                delayed -= Time.deltaTime;
            }
        }

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (delayed <= 0)
            {
                cannonball.onCollide(collider);
            }
        }
    }
}