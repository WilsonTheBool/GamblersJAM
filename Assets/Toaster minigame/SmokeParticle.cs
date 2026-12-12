using System.Collections;
using UnityEngine;

namespace Assets.Toaster_minigame
{
    public class SmokeParticle : MonoBehaviour
    {
        public Vector3 MoveVec;

        public float MoveTime;

        public float DisapearTime;
        public float DisapearDelay;

        public float DestroyTime;

        public SpriteRenderer sr;
        public Sprite[] smokeAnim;

        //public float spriteChangeDelay;

        //private float spriteChange = 0;



        private void Start()
        {
            LeanTween.move(this.gameObject,transform.position + MoveVec, MoveTime);

            if(DisapearTime > 0)
            {
                LeanTween.alpha(this.gameObject, 0, DisapearTime).setDelay(DisapearDelay).setOnComplete(DestroyThis);
                LeanTween.scale(this.gameObject, new Vector3(1.2f,1.2f), DisapearTime).setDelay(DisapearDelay);
            }


            sr.sprite = smokeAnim[Random.Range(0, smokeAnim.Length)];

        }

        void DestroyThis()
        {
            LeanTween.cancel(this.gameObject);
            Destroy(this.gameObject);
        }
    }
}