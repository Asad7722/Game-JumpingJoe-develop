using UnityEngine;

namespace Games.JumpingJoe
{
    public class Popup : MonoBehaviour
    {
        public delegate void PopupDelegate();

        public PopupDelegate hidden;

        protected void registerPopup()
        {
            if (GameController.i != null)
            {
                GameController.i.currentPopup = this;
            }
        }

        protected void unregisterPopup()
        {
            if (GameController.i != null)
            {
                GameController.i.currentPopup = null;
            }
        }

        public virtual void onBackButtonHandler()
        {
            hide();
        }

        public virtual void onHideHandler()
        {
        }

        public virtual void hide()
        {
            unregisterPopup();
        }
    }
}