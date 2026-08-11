using UnityEngine;

namespace Games.JumpingJoe
{
    public class BackgroundQuad : MonoBehaviour
    {
        public Camera bgCamera;
        private float startX;
        private float startY;
        private float endX;
        private float endY;

        void Start()
        {
            Vector3 start = bgCamera.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z + 25));
            Vector3 end = bgCamera.ViewportToWorldPoint(new Vector3(1, 2, transform.position.z + 25));
            putOnRandomPosition(start.x, start.y, end.x, end.y, start.z);
        }

        private void putOnRandomPosition(float startX, float startY, float endX, float endY, float z)
        {
            Vector3 pos = new Vector3(AutoRandom.Range(startX, endX), AutoRandom.Range(startY, endY), z);
            transform.position = pos;
        }

        void OnBecameInvisible()
        {
            Vector3 start = bgCamera.ViewportToWorldPoint(new Vector3(0, 1.5f, transform.position.z + 25));
            Vector3 end = bgCamera.ViewportToWorldPoint(new Vector3(1, 2f, transform.position.z + 25));
            putOnRandomPosition(start.x, start.y, end.x, end.y, start.z);
        }
    }
}