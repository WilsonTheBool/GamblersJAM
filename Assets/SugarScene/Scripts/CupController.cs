using System.Collections;
using UnityEngine;

namespace Assets.SugarScene.Scripts
{
    public class CupController : MonoBehaviour
    {
        public GameObject startState;
        public GameObject State_0;
        public GameObject State_1;
        public GameObject State_2;
        public GameObject State_3;

        private GameObject curentState;

        public ObjectSelector ObjectSelector;

        private void Start()
        {
            ObjectSelector.onUpdate.AddListener(OnScoreUpdate);
        }

        void OnScoreUpdate(int score)
        {
            if(score > 10)
            {
                StartTransition(State_3);
            }
            else if(score >= 8)
            {
                StartTransition(State_2);
            }
            else if (score >= 4)
            {
                StartTransition(State_1);
            }
            else if (score >= 2)
            {
                StartTransition(State_0);
            }
            else
            {
                StartTransition(startState);
                
            }
        }

        void StartTransition(GameObject newGM)
        {
            if (curentState != null && curentState != newGM) curentState.gameObject.SetActive(false);

            newGM.SetActive(true);

            curentState = newGM;

            //

            //LeanTween.alpha(newGM, 1, 1).setOnComplete(() =>
            //{
            //    curentState?.SetActive(false);
            //    curentState = newGM;
            //});
        }

        public void Hit_Right()
        {
            LeanTween.moveX(this.gameObject, this.gameObject.transform.position.x - 0.05f, 0.1f).setLoopPingPong(1);
        }

        public void Hit_Left()
        {
            LeanTween.moveX(this.gameObject, this.gameObject.transform.position.x+0.05f, 0.1f).setLoopPingPong(1);
        }
    }
}