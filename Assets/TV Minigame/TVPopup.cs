using UnityEngine;
using UnityEngine.Events;

public class TVPopup : MonoBehaviour
{
    [SerializeField] GameObject left_Select;
    [SerializeField] GameObject right_Select;

    [SerializeField] GameObject leftButton;
    [SerializeField] GameObject rightButton;

    [SerializeField] bool rightIsCorrect;

    public UnityEvent CorrectAnswer;
    public UnityEvent InCorrectAnswer;

    private GameObject CurentlySelected;

    private void Start()
    {
        left_Select.SetActive(false);
        right_Select.SetActive(false);
    }
    public void Input_Left()
    {

        left_Select.SetActive(true);
        right_Select.SetActive(false); 
        
        CurentlySelected = leftButton.gameObject;
    }

    public void Input_Right()
    {
        left_Select.SetActive(false);
        right_Select.SetActive(true);

        CurentlySelected = rightButton.gameObject;
    }

    public void Input_Ok()
    {
        if (CurentlySelected != null)
        {
            if(CurentlySelected == rightButton.gameObject)
            {
                if (rightIsCorrect)
                {
                    CorrectAnswer.Invoke();
                }
                else
                {
                    InCorrectAnswer.Invoke();
                }
            }
            else
            {
                if (!rightIsCorrect)
                {
                    CorrectAnswer.Invoke();
                }
                else
                {
                    InCorrectAnswer.Invoke();
                }
            }
        }
    }
}
