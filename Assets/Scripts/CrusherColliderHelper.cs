using UnityEngine;

namespace Games.JumpingJoe
{
    public class CrusherColliderHelper : MonoBehaviour
    {
        public CrusherBlock crusherBlock;

        void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.gameObject.name.Contains("Square Sprite"))
            {
                crusherBlock.OnSpecialMissionColliderTrigger(collider);
            }
        }
    }
}