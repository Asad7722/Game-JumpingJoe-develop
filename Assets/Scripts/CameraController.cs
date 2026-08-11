using UnityEngine;

namespace Games.JumpingJoe
{
    public class CameraController : MonoBehaviour
    {
        public SkillsModel skillsModel;
        public Transform target;
        public float dampTime;
        public float worldSize;
        public float cameraSize;
        public float zoomCameraSize;
        public float zoomTime;

        public bool ZoomEnabled
        {
            get { return zoomEnabled; }
            set
            {
                setSize(value ? zoomCameraSize : cameraSize);
                zoomEnabled = value;
            }
        }

        public float shakeDuration;
        public float shakeStrength;
        private float shakeTimer;
        private Vector3? shakeBasePosition;
        private Camera cam;
        private Vector3 velocity = Vector3.zero;
        private bool zoomEnabled;
        private float zoomVelocity;
        private float minX;
        private float maxX;
        private float targetSize;
        private int rotationDirection = 1;
        private float minRotation;
        private float maxRotation;
        private float rotationSpeed = 1f;
        private bool clamp = true;
        private bool zoomFinished = true;
        private float zoomStartedAt;
        private float zoomRemainedDuration;
        private float zoomZoomTimer;

        void Start()
        {
            cam = GetComponent<Camera>();
            setSize(cameraSize);
        }

        void FixedUpdate()
        {
            if (shakeBasePosition != null)
            {
                transform.position = shakeBasePosition.Value;
                shakeBasePosition = null;
            }

            if (target)
            {
                Vector3 targetPosition;
                float x = clamp ? Mathf.Clamp(target.position.x, minX, maxX) : target.position.x;
                targetPosition = new Vector3(x, target.position.y + 5f, target.position.z);
                Vector3 point = cam.WorldToViewportPoint(targetPosition);
                Vector3 delta = targetPosition - cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, point.z));
                Vector3 destination = transform.position + delta;
                transform.position = Vector3.SmoothDamp(transform.position, destination, ref velocity, dampTime);
                rotate();
            }

            if (shakeTimer > 0)
            {
                shakeBasePosition = transform.position;
                shakeTimer -= Time.fixedDeltaTime;
                transform.position = transform.position + new Vector3(AutoRandom.Range(-shakeStrength, shakeStrength),
                    Random.Range(-shakeStrength, shakeStrength), 0);
            }
        }

        private void rotate()
        {
            if (maxRotation != minRotation)
            {
                if (transform.rotation.z >= maxRotation)
                {
                    rotationDirection = -1;
                }
                else if (transform.rotation.z <= minRotation)
                {
                    rotationDirection = 1;
                }

                transform.Rotate(new Vector3(0, 0, rotationDirection * rotationSpeed * Time.fixedDeltaTime));
            }
            else if (maxRotation != transform.rotation.z)
            {
                transform.rotation = new Quaternion(0, 0, maxRotation, 0);
            }
        }

        void Update()
        {
            if (!GameController.i.isGamePaused())
            {
                float currentSize = cam.orthographicSize;
                if (zoomEnabled && zoomFinished)
                {
                    zoomZoomTimer += Time.deltaTime;
                    currentSize = Mathf.Lerp(zoomCameraSize, cameraSize, zoomZoomTimer / zoomRemainedDuration);
                    cam.orthographicSize = currentSize;
                }
                else if (targetSize != currentSize)
                {
                    currentSize = Mathf.SmoothDamp(currentSize, targetSize, ref zoomVelocity, zoomTime);
                    if (zoomEnabled && Mathf.Abs(currentSize - targetSize) < 0.01f)
                    {
                        zoomFinished = true;
                        zoomRemainedDuration = skillsModel.getZoomDuration() - (Time.time - zoomStartedAt);
                        zoomZoomTimer = 0;
                    }

                    cam.orthographicSize = currentSize;
                }
            }
        }

        public void setSize(float size)
        {
            targetSize = size;
            maxX = worldSize - (size * Screen.width / Screen.height);
            minX = -maxX;
            zoomStartedAt = Time.time;
            zoomFinished = false;
            zoomVelocity = 0;
        }

        public void setAutoRoatate(float minRotation, float maxRotation, float speed)
        {
            this.minRotation = minRotation;
            this.maxRotation = maxRotation;
            rotationSpeed = speed;
        }

        public void shake()
        {
            shakeTimer = shakeDuration;
        }

        public void boostOn()
        {
            shakeTimer = 1000000000f;
            dampTime = 0.05f;
        }

        public void boostOff()
        {
            shakeTimer = 0;
            dampTime = 0.15f;
        }

        public void setTarget(Transform target, bool clamp)
        {
            this.clamp = clamp;
            this.target = target;
        }
    }
}