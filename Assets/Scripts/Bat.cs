using UnityEngine;

namespace Games.JumpingJoe
{
    public class Bat : Spikes
    {
        public float speed;
        public float rangeX;
        public float rangeY;

        private Vector3 basePosition;
        private float t;
        private bool isDestroyed;

        void Start()
        {
            basePosition = new Vector2(transform.position.x, transform.position.y);
        }

        void FixedUpdate()
        {
            if (!GameController.i.isGamePaused() && !isDestroyed)
            {
                t += (speed / rangeX) * Time.fixedDeltaTime;
                float x = rangeX * Mathf.Sin(t);
                float y = rangeX * Mathf.Sin(t) * Mathf.Cos(t);
                if (rangeX == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (y + rangeX) * rangeY / rangeX - rangeY;
                }

                transform.position = new Vector3(basePosition.x + x, basePosition.y + y, transform.position.z);
            }
        }

        [System.Obsolete]
        public void onCollide(Collider2D collider)
        {
            if (collider.gameObject.name.Contains("destroyer"))
            {
                explode();
            }
        }

        [System.Obsolete]
        public override void explode()
        {
            isDestroyed = true;
            base.explode();
        }

        public void setRangeX(float range, float _t)
        {
            rangeX = range;
            t = _t;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            float size = .5f;

            Gizmos.DrawLine(basePosition + Vector3.down * size, basePosition + Vector3.up * size);
            Gizmos.DrawLine(basePosition + Vector3.left * size, basePosition + Vector3.right * size);

            Gizmos.DrawLine(basePosition + Vector3.left * rangeX + Vector3.down * size,
                basePosition + Vector3.left * rangeX + Vector3.up * size);
            Gizmos.DrawLine(basePosition + Vector3.left * rangeX + Vector3.left * size,
                basePosition + Vector3.left * rangeX + Vector3.up * size);

            Gizmos.DrawLine(basePosition + Vector3.right * rangeX + Vector3.down * size,
                basePosition + Vector3.right * rangeX + Vector3.up * size);
            Gizmos.DrawLine(basePosition + Vector3.right * rangeX + Vector3.left * size,
                basePosition + Vector3.right * rangeX + Vector3.up * size);
        }
    }
}