using UnityEngine;

namespace Games.JumpingJoe
{
    public class InternetConnectionManager : MonoBehaviour
    {
        public static InternetConnectionManager i;

        void Awake()
        {
            if (!i)
            {
                i = this;
#if !GO4_CORE_APP
                DontDestroyOnLoad(this);
#endif
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public static bool IsInternetConnectionAvailable()
        {
            return Application.internetReachability != NetworkReachability.NotReachable;
        }
    }
}