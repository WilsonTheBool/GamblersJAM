using System.Collections;
using UnityEngine;

namespace Assets.Transitions
{
    public class PlayMusicTrack : MonoBehaviour
    {

        public int id;

        public bool playOnStart;

        private void Start()
        {
            if (playOnStart)
            {
                Play();
            }
        }

        public void Play()
        {

            MusicSoundController.instance.SetMusic(id);


        }
    }
}