using UnityEngine;

namespace Games.JumpingJoe
{
    public class SafeArea : MonoBehaviour
    {
        #region Simulations

        public enum SimDevice
        {
            None,
            iPhoneX,
            iPhoneXsMax,
            Pixel3XL_LSL,
            Pixel3XL_LSR,
            iPhoneXR,
        }

        public SimDevice Sim = SimDevice.None;


        Rect[] NSA_iPhoneX = new Rect[]
        {
            new(0f, 102f / 2436f, 1f, 2202f / 2436f),
            new(132f / 2436f, 63f / 1125f, 2172f / 2436f, 1062f / 1125f)
        };


        Rect[] NSA_iPhoneXsMax = new Rect[]
        {
            new(0f, 102f / 2688f, 1f, 2454f / 2688f),
            new(132f / 2688f, 63f / 1242f, 2424f / 2688f, 1179f / 1242f)
        };


        Rect[] NSA_Pixel3XL_LSL = new Rect[]
        {
            new(0f, 0f, 1f, 2789f / 2960f),
            new(0f, 0f, 2789f / 2960f, 1f)
        };


        Rect[] NSA_Pixel3XL_LSR = new Rect[]
        {
            new(0f, 0f, 1f, 2789f / 2960f),
            new(171f / 2960f, 0f, 2789f / 2960f, 1f)
        };


        Rect[] NSA_iPhoneXR = new Rect[]
        {
            new(0f, 68f / 1792f, 1f, 1636f / 1792f),
            new(132f / 1792f, 42f / 828f, 1616f / 1792f, 786f / 828f)
        };

        #endregion

        RectTransform Panel;
        Rect LastSafeArea = new(0, 0, 0, 0);
        Vector2Int LastScreenSize = new(0, 0);
        ScreenOrientation LastOrientation = ScreenOrientation.AutoRotation;
        [SerializeField] bool ConformX = true;
        [SerializeField] bool ConformY = true;


        void Awake()
        {
            Panel = GetComponent<RectTransform>();

            if (Panel == null)
            {
                Destroy(gameObject);
            }

            Refresh();
        }

        void Update()
        {
            Refresh();
        }

        void Refresh()
        {
            Rect safeArea = GetSafeArea();

            if (safeArea != LastSafeArea
                || Screen.width != LastScreenSize.x
                || Screen.height != LastScreenSize.y
                || Screen.orientation != LastOrientation)
            {
                LastScreenSize.x = Screen.width;
                LastScreenSize.y = Screen.height;
                LastOrientation = Screen.orientation;

                ApplySafeArea(safeArea);
            }
        }

        Rect GetSafeArea()
        {
            Rect safeArea = Screen.safeArea;

#if UNITY_IOS
            if (IsIPhoneXRAnd11()) {

                Rect nsa = new Rect(0, 0, Screen.width, Screen.height);
                if (Screen.height > Screen.width)  
                    nsa = NSA_iPhoneXR[0];
                else  
                    nsa = NSA_iPhoneXR[1];

                safeArea =
 new Rect(Screen.width * nsa.x, Screen.height * nsa.y, Screen.width * nsa.width, Screen.height * nsa.height);
            }
#endif

#if UNITY_EDITOR
            if (Sim != SimDevice.None)
            {
                Rect nsa = new Rect(0, 0, Screen.width, Screen.height);

                switch (Sim)
                {
                    case SimDevice.iPhoneX:
                        if (Screen.height > Screen.width)
                            nsa = NSA_iPhoneX[0];
                        else
                            nsa = NSA_iPhoneX[1];
                        break;
                    case SimDevice.iPhoneXsMax:
                        if (Screen.height > Screen.width)
                            nsa = NSA_iPhoneXsMax[0];
                        else
                            nsa = NSA_iPhoneXsMax[1];
                        break;
                    case SimDevice.Pixel3XL_LSL:
                        if (Screen.height > Screen.width)
                            nsa = NSA_Pixel3XL_LSL[0];
                        else
                            nsa = NSA_Pixel3XL_LSL[1];
                        break;
                    case SimDevice.Pixel3XL_LSR:
                        if (Screen.height > Screen.width)
                            nsa = NSA_Pixel3XL_LSR[0];
                        else
                            nsa = NSA_Pixel3XL_LSR[1];
                        break;
                    case SimDevice.iPhoneXR:
                        if (Screen.height > Screen.width)
                            nsa = NSA_iPhoneXR[0];
                        else
                            nsa = NSA_iPhoneXR[1];
                        break;
                    default:
                        break;
                }

                safeArea = new Rect(Screen.width * nsa.x, Screen.height * nsa.y, Screen.width * nsa.width,
                    Screen.height * nsa.height);
            }
#endif
            return safeArea;
        }

        void ApplySafeArea(Rect r)
        {
            LastSafeArea = r;


            if (!ConformX)
            {
                r.x = 0;
                r.width = Screen.width;
            }


            if (!ConformY)
            {
                r.y = 0;
                r.height = Screen.height;
            }


            Vector2 anchorMin = r.position;
            Vector2 anchorMax = r.position + r.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            Panel.anchorMin = anchorMin;
            Panel.anchorMax = anchorMax;
        }

        bool IsIPhoneXRAnd11()
        {
            return Screen.width == 828 && Screen.height == 1792;
        }
    }
}