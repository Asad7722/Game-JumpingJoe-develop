using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class ShopCharacterPackItem : MonoBehaviour
    {
        public GameObject soldOutLabel;
        public Material grayscaleMaterial;
        public Image itemImage;
        public Button button;
        public Animator animator;
        public string packName;
        public string packNameIOS;

        void Awake()
        {
#if UNITY_IOS
		packName = packNameIOS;
#endif
        }

        void Start()
        {
            soldOut(false);
        }

        public void soldOut(bool showAnimation)
        {
            animator.SetBool("premium", true);
        }
    }
}