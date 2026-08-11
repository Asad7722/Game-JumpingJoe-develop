using System;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class PlayerInactivityDetector : MonoBehaviour
    {
        public float inactivityThreshold = 5f; // Time in seconds before triggering event
        private float lastActiveTime;
        private bool isInactive;
        public event Action OnPlayerInactive; // Event triggered when player is inactive
        public event Action OnPlayerActive; // Event triggered when player is active again
        public bool isTracking = true;
        public static PlayerInactivityDetector instance;

        void Start()
        {
            lastActiveTime = Time.time;
        }

        void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Update()
        {
            if (!isTracking)
                return;

            if (IsPlayerActive() && !TutorialManager.isTutorialShown)
            {
                lastActiveTime = Time.time;
                if (isInactive)
                {
                    isInactive = false;
                    OnPlayerActive?.Invoke(); // Trigger event when player becomes active
                }
            }

            if (Time.time - lastActiveTime > inactivityThreshold && !isInactive)
            {
                isInactive = true;
                OnPlayerInactive?.Invoke(); // Trigger event when player becomes inactive
            }
        }

        public void StartInactivityTracking()
        {
            isTracking = true;
            lastActiveTime = Time.time;
            isInactive = false;
        }

        public void StopInactivityTracking()
        {
            isTracking = false;
            isInactive = false;
        }

        private bool IsPlayerActive()
        {
            if (Input.anyKeyDown || Input.GetAxis(InputController.HorizontalAxisKey) != 0)
                return true;

            if (Input.touchCount > 0) return true; // Detect touch input
            if (InputController.i == null) return false;
            if (InputController.i.isJoystickMode() &&
                Mathf.Abs(Input.GetAxis(InputController.HorizontalAxisKey)) >InputController.JoystickInputThreshold)
                return true; // Joystick movement detected
            if (InputController.i.isTapMode() || InputController.i.isSwipeMode())
                return Input.touchCount > 0; // Any touch counts as activity

            return false;
        }
    }
}