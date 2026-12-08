
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.ClockScene.Animators
{
    internal class SleepParticlesAnimator: MonoBehaviour
    {
        public GameObject prefab;

        public float ParticleDelay = 3f;

        public bool DEBUG_invokeOnStart = false;

        bool isWorking;

        float delay;

        private void Start()
        {
            if (DEBUG_invokeOnStart)
            {
                StartParticles();
            }
        }

        private void Update()
        {
            if (isWorking)
            {
                if (delay > 0)
                {
                    delay -= Time.deltaTime;
                }
                else
                {
                    delay = ParticleDelay;

                    Instantiate(prefab, this.transform);
                }
            }
        }

        public void StartParticles()
        {
            isWorking = true;
            delay = 0;
        }

        public void StopParticles()
        {
            isWorking = false;

            DestroyAllChildren();
        }

        public void DestroyAllChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }
    }
}
