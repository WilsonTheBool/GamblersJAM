using Assets.GameFidgets;
using Assets.Transitions;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Toaster_minigame
{
    public class MainToasterSceneControlelr : MonoBehaviour
    {

        public MatchObjectMovement Bread_1;
        public SpriteRenderer Bread_1_Sprite;
        public MatchObjectMovement Bread_2;
        public SpriteRenderer Bread_2_Sprite;
        public MatchObjectMovement powerMeter;

        public Rigidbody2D start_slider;
        public Collider2D start_slider_collider;
        public Rigidbody2D power_slider;
        public Collider2D power_slider_collider;

        [SerializeField] PhysicsArm PhysicsArm;

        public ToasterWall breakableWall;

        public Vector3 sliderBreakMove;
        public float sliderBreakMoveTime;
        public float sliderBreakRotation;
        public float sliderBreakRotationTime;


        public Vector3 breadMove;
        public float breadRotation;
        public float breadMoveTime;

        public GameObject BradFall_1;
        public GameObject BradFall_2;

        public Transform BradFallPos_1;
        public Transform BradFallPos_2;

        public float breadFallTime;
        public float SecondBreadDelayFallTime;

        public SmokeSource SmokeSource;

        public GameObject coockPAnnel;

        public Material spriteDefault;
        public Material outlineMat;

        public GameObject makeToasText;
        public GameObject elevenText;

        public TransitionScreen endScreen;


        private void Start()
        {
            breakableWall.onBreakWall.AddListener(StartPhase_3);
            Start_Phase_1();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Start_Phase_2();
        }

        public void Start_Phase_1()
        {
            power_slider_collider.enabled = false;

            start_slider.GetComponent<SpriteRenderer>().material = outlineMat;


            makeToasText.SetActive(true);

        }

        public void Start_Phase_2()
        {
            start_slider.constraints = RigidbodyConstraints2D.FreezeAll;
            start_slider_collider.enabled=false;

            toaster_Start.Play();

            mouseCOntrolls.gameObject.SetActive(false);

            coockPAnnel.gameObject.SetActive(true);

            power_slider_collider.enabled = true;

            Bread_1.enabled = false;
            Bread_2.enabled = false;

            makeToasText.SetActive(false);

            start_slider.GetComponent<SpriteRenderer>().material = spriteDefault;
            power_slider.GetComponent<SpriteRenderer>().material = outlineMat;
        }

        public SpriteRenderer window;
        public Sprite num;

        public GameObject lastNum;

        public GameObject mouseCOntrolls;

        public PlaySound toaster_Start;
        public PlaySound toaster_Fire;
        public PlaySound toaster_Explode;
        public PlaySound BreadFall;
        public PlaySound clapping;


        public void StartPhase_3()
        {
            breakableWall.onBreakWall.RemoveListener(StartPhase_3);
            PhysicsArm.enabled = false;
            power_slider_collider.enabled = false;
            start_slider_collider.enabled = true;

            toaster_Fire.Play();
            toaster_Explode.Play();

            Bread_1_Sprite.color = new Color(0.05f, 0.05f, 0.05f);
            Bread_2_Sprite.color = new Color(0.05f, 0.05f, 0.05f);

            start_slider.constraints = RigidbodyConstraints2D.None;
            start_slider.AddForceY(5000, ForceMode2D.Force);

            power_slider.GetComponent<SpriteRenderer>().material = spriteDefault;

            window.sprite = num;

            lastNum.SetActive(false);

            //SmokeSource?.StopSmoke();
            SmokeSource.spawnDelay *= 5;

            LeanTween.move(power_slider.gameObject, power_slider.gameObject.transform.position+ sliderBreakMove, sliderBreakMoveTime);
            LeanTween.rotateZ(power_slider.gameObject, sliderBreakRotation, sliderBreakRotationTime);

            LeanTween.move(Bread_1.gameObject, Bread_1.gameObject.transform.position + breadMove, breadMoveTime);
            LeanTween.rotateZ(Bread_1.gameObject, breadRotation, breadMoveTime);
            LeanTween.move(Bread_2.gameObject, Bread_2.gameObject.transform.position + breadMove, breadMoveTime);
            LeanTween.rotateZ(Bread_1.gameObject, breadRotation, breadMoveTime);


            LeanTween.move(BradFall_1, BradFallPos_1, breadFallTime).setDelay(SecondBreadDelayFallTime).setEaseInBack().setOnComplete(BreadFall.Play);
            LeanTween.move(BradFall_2, BradFallPos_2, breadFallTime).setDelay(SecondBreadDelayFallTime + 0.25f).setEaseInBack().setOnComplete(()=> StartCoroutine(EndANim()));
        }

        public ChangeScene ChangeScene;

        IEnumerator EndANim()
        {
            elevenText.SetActive(true);

            BreadFall.Play();

            endScreen.Activate();

            clapping.Play();

            yield return new WaitForSeconds(5f);

            

            ChangeScene?.LoadScene();
        }
    }
}