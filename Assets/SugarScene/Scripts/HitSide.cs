using System.Collections;
using UnityEngine;

namespace Assets.SugarScene.Scripts
{
    public class HitSide : MonoBehaviour
    {
        public CupController controller;

        public bool isRIghtSide;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            
                if (isRIghtSide)
                    controller.Hit_Left();
                else controller.Hit_Right();
            
        }
    }
}