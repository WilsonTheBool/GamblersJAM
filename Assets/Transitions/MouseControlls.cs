using System.Collections;
using UnityEngine;

namespace Assets.Transitions
{
    public class MouseControlls : MonoBehaviour
    {
        public float appearDelay;

        public float alphaChangeTime;

        public float minALpha = 0.5f;
        public float maxALpha = 0.9f;

        public bool activateOnStart = true;

        public SpriteRenderer spriteRenderer;

        private void Start()
        {

            if (activateOnStart)
            {
                Activate();


            }
            
        }

        public void Activate()
        {
            LeanTween.alpha(this.gameObject, minALpha, alphaChangeTime).setDelay(appearDelay);
            LeanTween.alpha(this.gameObject, maxALpha, alphaChangeTime).setLoopPingPong().setDelay(appearDelay + alphaChangeTime);
        }
    }
}