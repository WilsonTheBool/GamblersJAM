using System.Collections;
using UnityEngine;

namespace Assets.Transitions
{
    public class PlaySound : MonoBehaviour
    {
        public AudioClip clip;

        public bool playOnStart;

        public float volumeMult = 0;

        private void Start()
        {
            if (playOnStart)
            {
                Play();
            }
        }

        public void Play()
        {
            if(volumeMult == 0)
            {
                MusicSoundController.instance.PlaySound(clip);
            }
            else
            {
                MusicSoundController.instance.PlaySound(clip,volumeMult);
            }
            
        }
    }
}