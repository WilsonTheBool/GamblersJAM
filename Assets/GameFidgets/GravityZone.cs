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

        private void Awake()
        {
            collider = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            arm.dragDamping += linearDumpingIncrease;
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
           
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            arm.dragDamping -= linearDumpingIncrease;
        }
    }
}