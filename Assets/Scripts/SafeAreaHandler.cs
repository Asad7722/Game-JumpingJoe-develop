using UnityEngine;

namespace Games.JumpingJoe
{
    public class SafeAreaHandler : MonoBehaviour
    {
        RectTransform safeAreaPanel;

        private void Awake()
        {
            safeAreaPanel = GetComponent<RectTransform>();
            if (safeAreaPanel == null)
            {
                enabled = false;
            }
        }

        private void Start()
        {
            ApplySafeArea();
        }

        private void Update()
        {
        }

        void ApplySafeArea()
        {
            Rect safeArea = Screen.safeArea;


            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;


            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;


            safeAreaPanel.anchorMin = anchorMin;
            safeAreaPanel.anchorMax = anchorMax;
        }
    }
}