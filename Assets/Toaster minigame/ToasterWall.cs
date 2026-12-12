using UnityEngine;
using UnityEngine.Events;

public class ToasterWall : MonoBehaviour
{
    public float damagePerFrame;

    public float MaxHp;
    public float curentHp;

    public UnityEvent onBreakWall;
    public UnityEvent onHitWall;

    public GameObject toasterMain;
    public Rigidbody2D holder;

    public float vibrateDegree;
    public float vibrateTime;
    public float breakDegree;
    public float breakTime;

    private void Start()
    {
        curentHp = MaxHp;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Slider"))
        {
            curentHp -= damagePerFrame * Time.fixedDeltaTime;

            if(curentHp <= 0)
            {
                BreakWall();
            }
        }
            
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Slider"))
        {
            LeanTween.rotateZ(toasterMain, vibrateDegree, vibrateTime).setLoopPingPong();
            LeanTween.moveX(toasterMain, toasterMain.transform.position.x + 0.05f, vibrateTime).setLoopPingPong();
            onHitWall.Invoke();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(!isbreak)
        LeanTween.cancel(toasterMain);
    }

    bool isbreak = false;
    public void BreakWall()
    {
        isbreak = true;
        onBreakWall.Invoke();
        LeanTween.cancel(toasterMain);
        LeanTween.rotateZ(toasterMain, breakDegree, breakTime).setLoopPingPong(1);
        LeanTween.moveX(toasterMain, toasterMain.transform.position.x + 0.2f, breakTime).setLoopPingPong(1);
        this.gameObject.SetActive(false);

        
    }
}
