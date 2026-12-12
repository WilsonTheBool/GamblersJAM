using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.ClockScene
{
    public class ClockHitController: MonoBehaviour
    {
        [SerializeField] Camera camera;

        [SerializeField] Collider2D PlayerFistCollider;
        [SerializeField] Rigidbody2D PlayerFist;

        [SerializeField] float minimumVelocity = 10f;

        [SerializeField] GameObject clock;

        [SerializeField] Vector3 clockHitMove;
        [SerializeField] float clockHitMoveTime;
        [SerializeField] float clockHitRotZ;

        [SerializeField] float clockHitRotTime;

        public UnityEvent ClockHit;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider == PlayerFistCollider)
            {
                if(collision.rigidbody.linearVelocityX >= minimumVelocity || displayVelocity.x >= minimumVelocity)
                {

                    ClockHit.Invoke();
                    //Hit
                    LeanTween.cancel(clock);
                    LeanTween.move(clock, transform.position + clockHitMove, clockHitMoveTime);
                    LeanTween.rotateZ(clock, clockHitRotZ, clockHitRotTime);
                }
            }
        }

        [SerializeField] Vector2 displayVelocity;

        public float frequency = 5f;   
        public float dampingRatio = 0.7f; 
        public float maxForce = 100f;

        [SerializeField] private TargetJoint2D targetJoint;
        private Camera cam;

        void Awake()
        {
       
            cam = camera;

      
            targetJoint.frequency = frequency;
            targetJoint.dampingRatio = dampingRatio;
            targetJoint.maxForce = maxForce;

           
            targetJoint.autoConfigureTarget = false;
        }

        void FixedUpdate()
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            mousePos.z = -cam.transform.position.z; 
            Vector2 worldMousePos = cam.ScreenToWorldPoint(mousePos);

            targetJoint.target = worldMousePos;

            displayVelocity = PlayerFist.linearVelocity;
        }

    }
}
