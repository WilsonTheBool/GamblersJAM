using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.TV_Minigame
{
    public class TVButton : MonoBehaviour
    {
        [SerializeField] float heightChange;

        public UnityEvent buttonPressed;

        

        public void OnPress()
        {
            buttonPressed.Invoke();
            transform.Translate(new Vector3(0, heightChange, 0));
        }

        public void OnRelease()
        {
            transform.Translate(new Vector3(0, -heightChange, 0));
        }
    }
}