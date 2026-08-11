namespace Games.JumpingJoe
{
    public class PowerUpSkillPopup : Popup
    {
        void OnEnable()
        {
            registerPopup();
        }

        public override void onBackButtonHandler()
        {
            unregisterPopup();
            SkillsController.i.onPowerUpSkillPopupHideClick();
        }

        void OnDisable()
        {
            unregisterPopup();
        }
    }
}