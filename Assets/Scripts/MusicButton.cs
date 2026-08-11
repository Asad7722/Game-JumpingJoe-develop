using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class MusicButton : MonoBehaviour
    {
        public SoundModel soundModel;
        public Sprite musicMuteSprite;
        public Sprite musicOnSprite;
        public Image image;

        void Start()
        {
            setStateIcon(soundModel.getMusicState());
        }

        private void setStateIcon(SoundModel.SoundState muteState)
        {
            switch (muteState)
            {
                case SoundModel.SoundState.On:
                    image.sprite = musicOnSprite;
                    break;
                default:
                    image.sprite = musicMuteSprite;
                    break;
            }
        }

        public void onClick()
        {
            GameMenuController.playClickSound();
            SoundModel.SoundState currentMuteState = soundModel.getMusicState();
            SoundModel.SoundState newMuteState;
            switch (currentMuteState)
            {
                case SoundModel.SoundState.Mute:
                    newMuteState = SoundModel.SoundState.On;
                    break;
                case SoundModel.SoundState.On:
                    newMuteState = SoundModel.SoundState.Mute;
                    break;
                default:
                    newMuteState = SoundModel.SoundState.On;
                    break;
            }

            soundModel.setMusicState(newMuteState);
            setStateIcon(newMuteState);
        }
    }
}