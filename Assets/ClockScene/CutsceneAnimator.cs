using System.Collections;
using UnityEngine;

namespace Assets.ClockScene
{
    public class CutsceneAnimator : MonoBehaviour
    {
        public SpriteRenderer SpriteRenderer;

        public Sprite[] sprites;

        public float spriteDelay;

        public bool disableOnEnd;

        public void StartAnimation()
        {
            StartCoroutine(BreakAnim());

            LeanTween.rotateZ(gameObject, 1, 0.1f).setLoopPingPong();
        }

        private IEnumerator BreakAnim()
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                SpriteRenderer.sprite = sprites[i];

                yield return new WaitForSeconds(spriteDelay);
            }

            yield return new WaitForSeconds(1f);


            if (disableOnEnd) gameObject.SetActive(false);

            yield return null;
        }
    }
}