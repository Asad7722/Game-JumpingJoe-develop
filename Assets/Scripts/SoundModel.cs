using UnityEngine;

namespace Games.JumpingJoe
{
    public class SoundModel : MonoBehaviour
    {
        public enum SoundState
        {
            Mute,
            On
        }

        private SoundState? soundState;
        private SoundState? musicState;

        void Start()
        {
            init();
        }

        private void init()
        {
            setSoundState(Prefs.loadSoundState());
            setMusicState(Prefs.loadMusicState());
        }

        private void updateSoundState()
        {
            switch (soundState)
            {
                case SoundState.Mute:
                    AudioManager.i.muteSounds();
                    break;
                case SoundState.On:

                    break;
            }
        }

        private void updateMusicState()
        {
            switch (musicState)
            {
                case SoundState.Mute:
                    AudioManager.i.muteMusic();
                    break;
                case SoundState.On:
                    AudioManager.i.unmuteMusic();
                    break;
            }
        }

        public void setSoundState(SoundState soundState)
        {
            this.soundState = soundState;
            updateSoundState();
            Prefs.saveSoundState(soundState);
        }

        public void setMusicState(SoundState musicState)
        {
            this.musicState = musicState;
            updateMusicState();
            Prefs.saveMusicState(musicState);
        }

        public SoundState getSoundState()
        {
            if (soundState == null)
            {
                init();
            }

            return soundState.Value;
        }

        public SoundState getMusicState()
        {
            if (musicState == null)
            {
                init();
            }

            return musicState.Value;
        }
    }
}