using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class SoundButton : MonoBehaviour
    {
        public SoundModel soundModel;

        public Sprite soundMuteSprite;
        public Sprite soundOnSprite;

        public Image image;

        void Start()
        {
            setStateIcon(soundModel.getSoundState());
        }

        private void setStateIcon(SoundModel.SoundState soundState)
        {
            switch (soundState)
            {
                case SoundModel.SoundState.Mute:
                    image.sprite = soundMuteSprite;
                    break;
                case SoundModel.SoundState.On:
                    image.sprite = soundOnSprite;
                    break;
            }
        }

        public void onClick()
        {
            GameMenuController.playClickSound();
            SoundModel.SoundState currentSoundState = soundModel.getSoundState();
            SoundModel.SoundState newSoundState;
            switch (currentSoundState)
            {
                case SoundModel.SoundState.Mute:
                    newSoundState = SoundModel.SoundState.On;
                    break;
                case SoundModel.SoundState.On:
                    newSoundState = SoundModel.SoundState.Mute;
                    break;
                default:
                    newSoundState = SoundModel.SoundState.On;
                    break;
            }

            soundModel.setSoundState(newSoundState);
            setStateIcon(newSoundState);
        }
    }
}