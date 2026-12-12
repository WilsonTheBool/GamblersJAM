using System.Collections;
using UnityEngine;

namespace Assets.TV_Minigame
{
    public class TVScreen : MonoBehaviour
    {
        public Sprite[] sprites;

        public SpriteRenderer spriteRenderer;

        private int curentINdex = 0;

        public float switchTimer;
        private float delay;

        private void Start()
        {
            delay = switchTimer;
        }

        void Update()
        {
            if(delay <= 0)
            {
                curentINdex++;

                if(curentINdex > 1)
                {
                    curentINdex = 0;
                }

                spriteRenderer.sprite = sprites[curentINdex];

                delay = switchTimer;
            }
            else
            {
                delay -= Time.deltaTime;
            }
        }
    }
}