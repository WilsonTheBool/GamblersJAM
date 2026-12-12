using System.Collections;
using UnityEngine;

namespace Assets.Toaster_minigame
{
    public class MatchObjectMovement : MonoBehaviour
    {

        public GameObject objectToMatch;

        public bool Match_X;
        public bool Match_Y;

        public float MatchMult = 1;

        private Vector3 previousPos;

        private void Start()
        {
            previousPos = objectToMatch.transform.position;
        }

        private void Update()
        {
            if (objectToMatch == null) return;

            Vector3 dif = objectToMatch.transform.position - previousPos;

            Vector3 moveVec = dif * MatchMult;

            moveVec.z = 0;
            if (!Match_X) moveVec.x = 0;
            if(!Match_Y) moveVec.y = 0;

            transform.Translate(moveVec);

            previousPos = objectToMatch.transform.position;


        }
    }
}