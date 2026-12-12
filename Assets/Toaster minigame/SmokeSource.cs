using System;
using System.Collections;
using UnityEngine;

namespace Assets.Toaster_minigame
{
    public class SmokeSource : MonoBehaviour
    {

        public SmokeParticle prefab;

        public float spawnDelay;

        bool isWorking;

        float curentDelay;

        [SerializeField] bool workOnStart;

        [SerializeField] Transform curentSource;

        private void Start()
        {
            if (workOnStart)
            {
                isWorking = true;

                if (curentSource == null)
                    curentSource = this.transform;
            }
        }

        public void StartSmoke(Transform source)
        {
            if(source != null)
            curentSource = source;


            isWorking = true;
        }

        public void StartSmoke()
        {

            curentSource = this.transform;

            isWorking = true;
        }

        public void StopSmoke()
        {
            isWorking = false;
        }

        private void FixedUpdate()
        {
            if (isWorking)
            {
                if (curentDelay > 0)
                {
                    curentDelay -= Time.fixedDeltaTime;
                }
                else
                {
                    curentDelay = spawnDelay;

                    Instantiate(prefab, curentSource.transform.position, Quaternion.identity);
                }
            }

        }
    }
}