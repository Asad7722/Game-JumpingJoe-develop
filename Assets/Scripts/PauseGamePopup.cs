namespace Games.JumpingJoe
{
    public class PauseGamePopup : Popup
    {
        void OnEnable()
        {
            registerPopup();
        }

        public override void onBackButtonHandler()
        {
            unregisterPopup();
            GameOverController.i.hidePause();
        }

        public void settingsPopupHideHandler()
        {
        }

        void OnDisable()
        {
            unregisterPopup();

            if (hidden != null)
            {
                hidden();
            }
        }
    }
}