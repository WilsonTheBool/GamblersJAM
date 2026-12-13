using System.Collections;
using UnityEngine;

namespace Assets.SugarScene.Scripts
{
    public class MovingText : MonoBehaviour
    {

        public Vector3 movingVec;
        public float movingTime;
        public float alphaChangeTIme;

        public void Start()
        {
            LeanTween.move(gameObject, transform.position + movingVec, movingTime).setOnComplete(() => Destroy(gameObject));
            LeanTween.alpha(gameObject, 1, alphaChangeTIme);
        }
    }
}