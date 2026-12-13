using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Transitions
{
    public class MusicSoundController : MonoBehaviour
    {
        public static MusicSoundController instance;

        public float musicVolume;
        public float soundVolume;

        [SerializeField] AudioSource musicSource_full;
        [SerializeField] AudioSource soundSource;

        [SerializeField] AudioSource musicSource_bass;
        [SerializeField] AudioSource musicSource_melody;

        private int curentId = 2;

        private void Awake()
        {
            if(musicSource_full != null)
            musicVolume = musicSource_full.volume;

            if (soundSource != null)
                soundVolume = soundSource.volume;
        }

        private void Start()
        {
            
            if(instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = volume;

            musicSource_full.volume = volume;
            musicSource_bass.volume = volume;
            musicSource_melody.volume = volume;
        }

        public void SetSoundVolume(float volume)
        {
            soundVolume = volume;

            soundSource.volume = volume;
        }

        public void SetMusic(int id)
        {
            curentId = id;
            musicSource_full.volume = 0;
            musicSource_bass.volume = 0;
            musicSource_melody.volume = 0;

            if(id == 0)
            {
                musicSource_full.volume = musicVolume;
            }
            else if(id == 1)
            {
                musicSource_bass.volume = musicVolume;
            }
            else if(id == 2)
            {
                musicSource_melody.volume = musicVolume;
            }
        }

        public void PlaySound(AudioClip clip)
        {
            soundSource.PlayOneShot(clip);
        }

        public void PlaySound(AudioClip clip,  float volume)
        {
            soundSource.PlayOneShot(clip, volume);
        }

        public void StopMusic()
        {
            musicSource_full.volume = 0;
            musicSource_bass.volume = 0;
            musicSource_melody.volume = 0;
        }

        public void PlayMusic()
        {
            SetMusic(curentId);
        }

        public void StopSound()
        {
            soundSource.Stop();
        }
    }
}