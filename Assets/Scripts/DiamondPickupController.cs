using UnityEngine;

namespace Games.JumpingJoe
{
    public class DiamondPickupController : MonoBehaviour
    {
        private MagnetModel magnetModel;
        private GameObject square;
        private Camera cam;

        private Vector3? attractorVector;
        private float velocity;

        public float acceleration = 20f;

        void Start()
        {
            magnetModel = GameObject.Find("GameController").GetComponent<MagnetModel>();
            square = GameObject.Find("Square");
            cam = Camera.main;
        }

        void Update()
        {
            if ((magnetModel.isMagnetActive() || attractorVector != null)
                && (cam != null && cam.transform.position.y + cam.orthographicSize - 5 > transform.position.y))
            {
                attractorVector = square.transform.position;
            }

            if (attractorVector != null)
            {
                transform.parent.transform.position =
                    Vector3.MoveTowards(transform.parent.transform.position, attractorVector.Value,
                        Time.deltaTime * velocity);
                velocity += Time.deltaTime * acceleration;
            }
        }
    }
}