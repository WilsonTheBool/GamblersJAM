using System.Collections;
using UnityEngine;

namespace Assets.Toaster_minigame
{
    public class SetToasterNumber : MonoBehaviour
    {
        public SpriteRenderer toasterWindow;

        public Sprite numberSprite;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Slider"))
            {
                toasterWindow.sprite = numberSprite;
            }    
        }


    }
}