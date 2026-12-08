using System.Collections;
using UnityEngine;

namespace Assets.ClockScene.Animators
{
    public class ClockAnimationsController : MonoBehaviour
    {
        [SerializeField] Transform mainBody;

        [SerializeField] Transform bell1;
        [SerializeField] Transform bell2;

        [SerializeField] float mainBodyZRotation;

        [SerializeField] float mainBodyRotTime;

        [SerializeField] float bellsZRotation;

        [SerializeField] float bellsBodyRotTime;

        [SerializeField] float mainBodyYScale;
        [SerializeField] float mainBodyTimeScale;

        [SerializeField] bool DEBUG_ring_onStart = false;
        public void StartRingingAnim()
        {
            LeanTween.rotateZ(mainBody.gameObject, mainBodyZRotation, mainBodyRotTime).setLoopPingPong();
            LeanTween.scaleY(mainBody.gameObject, mainBodyYScale, mainBodyTimeScale).setLoopPingPong();
            LeanTween.rotateZ(bell1.gameObject, bellsZRotation, bellsBodyRotTime).setLoopPingPong();
            LeanTween.rotateZ(bell2.gameObject, bellsZRotation, bellsBodyRotTime).setLoopPingPong();
        }

        private void Start()
        {
            if (DEBUG_ring_onStart)
            {
                StartRingingAnim();
            }
        }

    }
}