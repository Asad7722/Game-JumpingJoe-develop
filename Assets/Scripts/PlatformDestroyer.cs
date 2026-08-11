using UnityEngine;

namespace Games.JumpingJoe
{
    public class PlatformDestroyer : MonoBehaviour
    {
        private Camera cam;

        void Awake()
        {
            cam = Camera.main;
        }

        void Update()
        {
            if (cam != null && cam.transform.position.y - cam.orthographicSize > transform.position.y + 5)
            {
                Destroy(transform.parent.gameObject);
            }
        }
    }
}