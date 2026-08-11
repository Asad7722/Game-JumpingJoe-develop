using UnityEngine;

namespace Games.JumpingJoe
{
    public class CrusherBlockRenderer : MonoBehaviour
    {
        public CrusherBlock crusherBlock;

        void OnBecameVisible()
        {
            crusherBlock.setVisible(true);
        }
    }
}