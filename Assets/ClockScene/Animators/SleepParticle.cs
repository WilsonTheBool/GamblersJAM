
using UnityEngine;

namespace Assets.ClockScene.Animators
{
    internal class SleepParticle: MonoBehaviour
    {
        public Vector2 moveVec;

        public Vector3 endSize;
        public float endSizeSpeed;

        public float destroyTime = 10f;

        private void Start()
        {
            if(destroyTime != 0)
            Destroy(this.gameObject, destroyTime);

            LeanTween.scale(gameObject, endSize, endSizeSpeed);
            LeanTween.rotateZ(gameObject, 5, 3).setLoopPingPong();
            LeanTween.alpha(gameObject, 0.5f, 5).setDelay(5);
        }

        private void Update()
        {
            transform.Translate(moveVec * Time.deltaTime);
        }
    }
}
