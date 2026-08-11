using System.Collections.Generic;
using UnityEngine;

namespace Games.JumpingJoe
{
    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0, 1f)] public float volume = 1f;
        [Range(0.5f, 1.5f)] public float pitch = 1f;
        [Range(0, 0.5f)] public float volumeShaking = 0.1f;
        [Range(0, 0.5f)] public float pitchShaking = 0.1f;
        public bool bypassEffects;
        public bool bypassListenerEffects;
        public bool bypassReverbZones;

        public AudioSource source
        {
            set
            {
                _source = value;
                _source.clip = clip;
            }
            get { return _source; }
        }

        private AudioSource _source;

        public void Play(bool loop = false)
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.loop = loop;
            _source.Play();
        }

        public void Play(float pitch)
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
            _source.pitch = pitch;
            _source.Play();
        }

        public void PlayDelayed(bool loop = false, float delay = 0.1f)
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.loop = loop;
            _source.PlayDelayed(delay);
        }

        public void PlayOneShot()
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.PlayOneShot(clip);
        }

        public void Stop()
        {
            _source.Stop();
        }
    }

    [System.Serializable]
    public class Music
    {
        public string name;
        public AudioClip clip;
        [Range(0, 1f)] public float volume = 1f;
        [Range(0.5f, 1.5f)] public float pitch = 1f;
        [Range(0, 0.5f)] public float volumeShaking = 0.1f;
        [Range(0, 0.5f)] public float pitchShaking = 0.1f;

        public AudioSource source
        {
            set
            {
                _source = value;
                _source.clip = clip;
            }
            get { return _source; }
        }

        private AudioSource _source;

        public void setVolume()
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
        }

        public void Play(bool loop = false)
        {
            if (AudioManager.i.soundModel.getMusicState() == SoundModel.SoundState.Mute)
            {
                _source.volume = 0;
            }
            else
            {
                setVolume();
            }

            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.loop = loop;
            _source.Play();
        }

        public void PlayDelayed(bool loop = false, float delay = 0.1f)
        {
            if (AudioManager.i.soundModel.getMusicState() == SoundModel.SoundState.Mute)
            {
                _source.volume = 0;
            }
            else
            {
                setVolume();
            }

            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.loop = loop;
            _source.PlayDelayed(delay);
        }

        public void PlayOneShot()
        {
            _source.volume = volume * (1f + AutoRandom.Range(-volumeShaking / 2, volumeShaking / 2));
            _source.pitch = pitch * (1f + AutoRandom.Range(-pitchShaking / 2, pitchShaking / 2));
            _source.PlayOneShot(clip);
        }

        public void Stop()
        {
            _source.Stop();
        }

        public void Pause()
        {
            _source.Pause();
        }

        public void UnPause()
        {
            _source.UnPause();
        }
    }

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager i;
        public SoundModel soundModel;
        [SerializeField] private Sound[] sounds;
        [SerializeField] private Music[] musics;
        private Dictionary<string, Sound> soundsDict;
        private Dictionary<string, Music> musicsDict;
        private Music currentMusic;

        void Awake()
        {
            if (i == null)
            {
                i = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            Initialize();
        }

        public void Initialize()
        {
            InitializeSounds();
            InitializeMusics();
        }

        private void InitializeSounds()
        {
            soundsDict = new Dictionary<string, Sound>();
            foreach (Sound sound in sounds)
            {
                GameObject _go = new GameObject("Sound " + sound.name);
                _go.transform.SetParent(transform);
                sound.source = _go.AddComponent<AudioSource>();
                sound.source.bypassEffects = sound.bypassEffects;
                sound.source.bypassListenerEffects = sound.bypassListenerEffects;
                sound.source.bypassReverbZones = sound.bypassReverbZones;
                soundsDict.Add(sound.name, sound);
            }
        }

        private void InitializeMusics()
        {
            musicsDict = new Dictionary<string, Music>();
            foreach (Music music in musics)
            {
                GameObject _go = new GameObject("Music " + music.name);
                _go.transform.SetParent(transform);
                music.source = _go.AddComponent<AudioSource>();
                music.source.playOnAwake = false;
                music.source.bypassEffects = true;
                music.source.bypassListenerEffects = true;
                music.source.bypassReverbZones = true;
                musicsDict.Add(music.name, music);
            }
        }

        public void PlaySound(string name, bool loop = false)
        {
            if (soundModel.getSoundState() == SoundModel.SoundState.Mute)
            {
                return;
            }

            if (soundsDict.ContainsKey(name))
            {
                soundsDict[name].Play(loop);
            }
        }

        public void PlaySound(string name, float pitch)
        {
            if (soundModel.getSoundState() == SoundModel.SoundState.Mute)
            {
                return;
            }

            if (soundsDict.ContainsKey(name))
            {
                soundsDict[name].Play(pitch);
            }
        }

        public void PlaySoundWithDelay(string name, float delay, bool loop = false)
        {
            if (soundModel.getSoundState() == SoundModel.SoundState.Mute)
            {
                return;
            }

            if (soundsDict.ContainsKey(name))
            {
                soundsDict[name].PlayDelayed(loop, delay);
            }
        }

        public void PlayOneShot(string name)
        {
            if (soundModel.getSoundState() == SoundModel.SoundState.Mute)
            {
                return;
            }

            if (soundsDict.ContainsKey(name))
            {
                soundsDict[name].PlayOneShot();
            }
        }

        public void StopSound(string name)
        {
            if (soundsDict.ContainsKey(name))
            {
                soundsDict[name].Stop();
            }
        }

        public void StopAllSounds()
        {
            foreach (Sound sound in soundsDict.Values)
            {
                sound.Stop();
            }
        }

        public AudioSource GetAudioSource(string name)
        {
            if (soundsDict.ContainsKey(name))
            {
                return soundsDict[name].source;
            }
            else
            {
                return null;
            }
        }

        public void PlayMusic(GameModel.GameMode gameMode)
        {
            name = FindCurrentMusicName(gameMode);
            if (musicsDict.ContainsKey(name))
            {
                if (currentMusic != null)
                {
                    currentMusic.Stop();
                }

                musicsDict[name].Play(true);
                currentMusic = musicsDict[name];
            }
        }

        public void PlayMusicWithDelay(GameModel.GameMode gameMode, float delay)
        {
            name = FindCurrentMusicName(gameMode);
            if (musicsDict == null)
            {
                return;
            }

            if (musicsDict.ContainsKey(name))
            {
                if (currentMusic != null)
                {
                    currentMusic.Stop();
                }

                if (musicsDict[name].source == null)
                {
                    return;
                }

                musicsDict[name].PlayDelayed(true, delay);
                currentMusic = musicsDict[name];
            }
        }

        private string FindCurrentMusicName(GameModel.GameMode gameMode)
        {
            return "JumpingJoe_music_01";
        }

        public void PauseMusic()
        {
            if (currentMusic != null)
            {
                currentMusic.Pause();
            }
        }

        public void UnPauseMusic()
        {
            if (currentMusic != null)
            {
                currentMusic.UnPause();
            }
        }

        public void StopMusic()
        {
            if (currentMusic != null)
            {
                currentMusic.Stop();
            }
        }

        public void muteMusic()
        {
            if (currentMusic != null)
            {
                currentMusic.source.volume = 0;
            }
        }

        public void unmuteMusic()
        {
            if (currentMusic != null)
            {
                currentMusic.setVolume();
            }
        }

        public void muteSounds()
        {
            StopAllSounds();
        }
    }
}