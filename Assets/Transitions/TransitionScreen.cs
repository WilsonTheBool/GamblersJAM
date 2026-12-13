using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Transitions
{
    public class TransitionScreen : MonoBehaviour
    {

        public float fadeTime = 1.5f;
        public float delayTime = 1.5f;

        public bool fadeIn;

        public CanvasGroup group;

        public bool ActivteOnStart;

        public bool activateBoth;

        private void Start()
        {
            if (ActivteOnStart) Activate();


        }

        public void ActivateBoth()
        {
            LeanTween.alphaCanvas(group, 1, fadeTime).setDelay(delayTime);
            LeanTween.alphaCanvas(group, 0, fadeTime).setDelay(delayTime + fadeTime + delayTime);
        }

        public void Activate()
        {
            if(activateBoth)
            {
                ActivateBoth();
                return;
            }

            if (fadeIn)
            {
                group.alpha = 0;
                LeanTween.alphaCanvas(group, 1, fadeTime).setDelay(delayTime);
            }
            else
                LeanTween.alphaCanvas(group, 0, fadeTime).setDelay(delayTime);
        }
    }
}