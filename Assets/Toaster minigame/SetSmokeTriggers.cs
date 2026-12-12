using System.Collections;
using UnityEngine;

namespace Assets.Toaster_minigame
{
    public class SetSmokeTriggers : MonoBehaviour
    {

        public SmokeSource SmokeSource;

        public SmokeParticle Smoke;

        public bool TrunOnSmokeInstead;

        bool alreadyStarted;

        private void OnTriggerEnter2D(Collider2D collision)
        {

            if (!alreadyStarted)
                if (TrunOnSmokeInstead) SmokeSource.StartSmoke();

            alreadyStarted = true;
            SmokeSource.prefab = Smoke;
        }
    }
}