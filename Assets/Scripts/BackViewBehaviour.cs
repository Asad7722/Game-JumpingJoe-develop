using UnityEngine;

namespace Games.JumpingJoe
{
    public class BackViewBehaviour : MonoBehaviour
    {
        protected void registerView()
        {
            if (GameController.i != null)
            {
                GameController.i.currentBackView = this;
            }
        }

        protected void unregisterView()
        {
            if (GameController.i != null)
            {
                GameController.i.currentBackView = null;
            }
        }

        public virtual void onBackButtonHandler()
        {
        }
    }
}