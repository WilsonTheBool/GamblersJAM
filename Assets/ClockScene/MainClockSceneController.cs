using Assets.ClockScene.Animators;
using Assets.Transitions;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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

        public CutsceneAnimator MainCutscene;

        public Vector3 cutsceneMoveVec;
        public float cutsceneMoveTIme;


        public Vector3 menuVecExit;
        public float menuTimeExit;

        public float ClockRingDelaySeconds;
        public float FistAppearDelaySeconds;


        public GameObject WakeUpText;
        public GameObject FixClockText;
        public GameObject ElevenText;
        public GameObject ElevenText2;

        public Material defaultMat;
        public Material selectedMat;
        public Material GolddMat;

        public ChangeScene ChangeScene;

        public TransitionScreen clockScreen;
        public TransitionScreen endScreen;


        public GameObject mouse_1;
        public GameObject mouse_2;

        public GameObject cutscene2;

        public PlaySound alarm;
        public PlaySound hitClock;

        public PlaySound Clapping;

        public PlayMusicTrack musicTrack;

        public void Start()
        {
            ClockHitController.gameObject.SetActive(false);
            HandFollowMouse.ShowHand();
        }

        public void StartGame()
        {
            LeanTween.move(mainMenuUI, mainMenuUI.transform.position + menuVecExit, menuTimeExit).setOnComplete(EndSleepPhase);
            LeanTween.alpha(cutscene2, 1, 0.25f);

            MusicSoundController.instance.StopMusic();
        }


        public void EndSleepPhase()
        {
            HandFollowMouse.HideHand();

            LeanTween.move(MainCutscene.gameObject, cutsceneMoveVec, cutsceneMoveTIme);


            StartCoroutine(GameAnim_Ph1());
        }

        IEnumerator GameAnim_Ph1()
        {


            yield return new WaitForSeconds(ClockRingDelaySeconds);

            alarm.Play();
            WakeUpText.gameObject.SetActive(true);
            sleepParticlesAnimator.StopParticles();
            ClockAnimationsController.StartRingingAnim(); 
            ClockAnimationsController.GetComponentInParent<SpriteRenderer>().material = selectedMat;

            MainCutscene.StartAnimation();

            yield return new WaitForSeconds(FistAppearDelaySeconds);
            ClockHitController.gameObject.SetActive(true);
            ClockHitController.ClockHit.AddListener(StartFixPhase);

            mouse_1.SetActive(true);
        }

        public void StartFixPhase()
        {
            

            mouse_1.SetActive(false);

            MusicSoundController.instance.StopSound();

            hitClock.Play();

           

            

            WakeUpText.gameObject.SetActive(false);

            ElevenText.gameObject.SetActive(true);

            ClockHitController.ClockHit.RemoveListener(StartFixPhase);

            StartCoroutine(GameAnim_Ph2());
        }

        public float transitionDelay = 2f;

        IEnumerator GameAnim_Ph2()
        {
            yield return new WaitForEndOfFrame();

            Clapping.Play();

            musicTrack.Play();

           // MusicSoundController.instance.PlayMusic();

            clockScreen.Activate();

            ClockHitController.gameObject.SetActive(false);

            ClockAnimationsController.GetComponent<SpriteRenderer>().material = defaultMat;

            yield return new WaitForSeconds(transitionDelay + 2);

            firstClockScene.SetActive(false);
            secondClockScene.SetActive(true);
            ElevenText.SetActive(false);
            FixClockText.SetActive(true);

            HandFollowMouse.ShowHand();

            mouse_2.gameObject.SetActive(true);

            ClockController.NeededTimeSet.AddListener(()=>StartCoroutine(EndFix()));
        }

        IEnumerator EndFix()
        {
            //ClockController.GetComponentInParent<SpriteRenderer>().material = GolddMat;
            FixClockText.SetActive(false);
            ElevenText2.gameObject.SetActive(true);

            

            endScreen.Activate();

            MusicSoundController.instance.StopSound();
            Clapping.Play();
            yield return new WaitForSeconds(6f);

            //EndScene
            ChangeScene.LoadScene();
        }


    }
}