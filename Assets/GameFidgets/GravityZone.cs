using Assets.Transitions;
using System;
using System.Collections;
using UnityEngine;

namespace Assets.GameFidgets
{
    [RequireComponent(typeof(Collider2D))]
    public class GravityZone : MonoBehaviour
    {
        [SerializeField]PhysicsArm arm;

        Collider2D collider;

        [SerializeField] float linearDumpingIncrease;

        [SerializeField] bool usePush;

        [SerializeField] float linearVelocityChange;

        public PlaySound soundOnTrigger;

        private void Awake()
        {
            collider = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.attachedRigidbody.gameObject.CompareTag("Slider"))
            {
                arm.dragDamping += linearDumpingIncrease;
                
            }
            
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (usePush)
            {
                collision.attachedRigidbody.linearVelocityX += linearVelocityChange;
             }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.attachedRigidbody.gameObject.CompareTag("Slider"))
            {
                arm.dragDamping -= linearDumpingIncrease;
                soundOnTrigger?.Play();
            }
                
        }
    }
}