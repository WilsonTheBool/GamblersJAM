using Assets.Transitions;
using System.Collections;
using UnityEngine;
using static UnityEngine.InputSystem.Controls.AxisControl;

namespace Assets.SugarScene.Scripts
{
    public class ScoreTextController : MonoBehaviour
    {
        public TMPro.TMP_Text regularText;
        public GameObject elevenText;

        public Transform textHolder;

        public ObjectSelector ObjectSelector;

        public GameObject titleText;
        public GameObject elevenTitleText;

        public ChangeScene ChangeScene;

        public TransitionScreen endScreen;

        public PlaySound shugarScore;
        public PlaySound clapp;

        private void Start()
        {
            ObjectSelector.onUpdate.AddListener(OnScoreUpdate);
        }

        private void OnScoreUpdate(int score)
        {
            if (score == 0) return;

            if(score == 1)
            {
                titleText.gameObject.SetActive(false);
            }

            if(score == 11)
            {
                Instantiate(elevenText, textHolder);

                clapp.Play();

                StartWinAnimation();
            }
            else
            {
                var text = Instantiate(regularText, textHolder);

                
                text.transform.localScale = new Vector3(1f + 0.5f * score / 10, 1f + 0.5f * score / 10, 1);

                text.text = score.ToString();
            }

            shugarScore.Play();
        }

        void StartWinAnimation()
        {
            StartCoroutine(Anim());
        }

        IEnumerator Anim()
        {
            yield return new WaitForSeconds(1);

            elevenTitleText.gameObject.SetActive(true);

            endScreen.Activate();

            yield return new WaitForSeconds(4f);

            ChangeScene.LoadScene();
        }
    }
}