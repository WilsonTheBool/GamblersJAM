using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TV_Minigame
{
    public class TVVolume : MonoBehaviour
    {
        public Image image;

        public TMP_Text text;

        public Sprite[] VolumeStates;

        public void UpdateVolume(int value)
        {
            int spriteID = Mathf.Clamp(value, 0, VolumeStates.Length - 1);

            image.sprite = VolumeStates[spriteID];

            if(value == 0)
            {
                text.text = "Muted";
            }
            else
            {
                text.text = "Vol: " + value;
            }

        }
    }
}