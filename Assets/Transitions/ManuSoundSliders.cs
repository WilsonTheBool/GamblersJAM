using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Transitions
{
    public class ManuSoundSliders : MonoBehaviour
    {

        public Slider soundSlider;

        public Slider musicSlider;

       

        private void Start()
        {
            musicSlider.onValueChanged.AddListener(SetMusic);
            soundSlider.onValueChanged.AddListener(SetSound);
        }

        void SetMusic(float value)
        {
            MusicSoundController.instance.SetMusicVolume(value);
        }

        void SetSound(float value)
        {
            MusicSoundController.instance.SetSoundVolume(value);
        }

        private void OnEnable()
        {
            musicSlider.value = MusicSoundController.instance.musicVolume;
            soundSlider.value = MusicSoundController.instance.soundVolume;
        }
    }
}