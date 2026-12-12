using Assets.Toaster_minigame;
using System.Collections;
using UnityEngine;

namespace Assets.TV_Minigame
{
    public class TVSpeaker : MonoBehaviour
    {

        public float powerMult = 0;

        [SerializeField] Vector3 size;
         Vector3 startSize;

        [SerializeField] float sizeChangeTime;

        [SerializeField] Sprite[] breakSprites;
        [SerializeField] SpriteRenderer sr;

        [SerializeField] SmokeSource smoker;

        [SerializeField] float spriteDelay;

        private void Start()
        {
            startSize = transform.localScale;

            UpdateAnim(0);
        }

        public void BreakDown()
        {
            LeanTween.cancel(this.gameObject);

            StartCoroutine(BreakAnim());
        }

        private IEnumerator BreakAnim()
        {
            for (int i = 0; i < breakSprites.Length; i++)
            {
                sr.sprite = breakSprites[i];

                yield return new WaitForSeconds(spriteDelay);
            }

            smoker.StartSmoke();
        }

        public void UpdateAnim(int volume)
        {
            powerMult = volume;

            if(volume > 7)
            {
                powerMult *= 2f;
            }

            LeanTween.cancel(this.gameObject);

            transform.localScale = startSize;

            LeanTween.scale(this.gameObject, startSize + size * powerMult, sizeChangeTime).setLoopPingPong();

            if(volume > 7)
            LeanTween.rotateZ(this.gameObject, 0.2f * volume, sizeChangeTime).setLoopPingPong();
        }
    }
}