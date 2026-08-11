using UnityEngine;

namespace Games.JumpingJoe
{
    public class SyncCameraRotation : MonoBehaviour
    {
        void Update()
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}