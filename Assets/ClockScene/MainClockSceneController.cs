using Assets.ClockScene.Animators;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.ClockScene
{
    public class MainClockSceneController : MonoBehaviour
    {
        public GameObject fistSceneObject;
        public GameObject secondSceneObject;

        public GameObject mainMenuUI;

        public GameObject firstClockScene;
        public GameObject secondClockScene;


        public ClockAnimationsController ClockAnimationsController;

        public SleepParticlesAnimator sleepParticlesAnimator;

        public ClockHitController ClockHitController;

        public ClockController ClockController;


        public Vector3 menuVecExit;
        public float menuTimeExit;

        public float ClockRingDelaySeconds;
        public float FistAppearDelaySeconds;


        public GameObject WakeUpText;
        public GameObject FixClockText;
        public GameObject ElevenText;
        public GameObject ElevenText2;

        public void Start()
        {
            ClockHitController.gameObject.SetActive(false);
            HandFollowMouse.ShowHand();
        }

        public void StartGame()
        {
            LeanTween.move(mainMenuUI, mainMenuUI.transform.position + menuVecExit, menuTimeExit).setOnComplete(EndSleepPhase);
            
        }


        public void EndSleepPhase()
        {
            HandFollowMouse.HideHand();
            StartCoroutine(GameAnim_Ph1());
        }

        IEnumerator GameAnim_Ph1()
        {


            yield return new WaitForSeconds(ClockRingDelaySeconds);
            WakeUpText.gameObject.SetActive(true);
            sleepParticlesAnimator.StopParticles();
            ClockAnimationsController.StartRingingAnim();

            yield return new WaitForSeconds(FistAppearDelaySeconds);
            ClockHitController.gameObject.SetActive(true);
            ClockHitController.ClockHit.AddListener(StartFixPhase);
        }

        public void StartFixPhase()
        {
            WakeUpText.gameObject.SetActive(false);

            ElevenText.gameObject.SetActive(true);

            ClockHitController.ClockHit.RemoveListener(StartFixPhase);

            StartCoroutine(GameAnim_Ph2());
        }

        public float transitionDelay = 2f;

        IEnumerator GameAnim_Ph2()
        {
            ClockHitController.gameObject.SetActive(false);

            yield return new WaitForSeconds(transitionDelay);

            firstClockScene.SetActive(false);
            secondClockScene.SetActive(true);
            ElevenText.SetActive(false);
            FixClockText.SetActive(true);

            HandFollowMouse.ShowHand();

            ClockController.NeededTimeSet.AddListener(()=>StartCoroutine(EndFix()));
        }

        IEnumerator EndFix()
        {
            FixClockText.SetActive(false);
            ElevenText2.gameObject.SetActive(true);

            yield return new WaitForSeconds(transitionDelay);

            //EndScene
        }
    }
}