using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class ShopItemController : MonoBehaviour
    {
        public GameObject soldOutLabel;
        public Material grayscaleMaterial;
        public Image itemImage;
        public Button button;
        public Animator animator;

        void Start()
        {
        }

        public void soldOut(bool showAnimation)
        {
            button.interactable = false;
            soldOutLabel.SetActive(true);

            if (showAnimation)
            {
                animator.SetBool("premium", true);
            }
        }
    }
}