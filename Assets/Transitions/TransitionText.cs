using System.Collections;
using TMPro;
using UnityEngine;

namespace Assets.Transitions
{
    [RequireComponent(typeof(TMP_Text))]
    public class TransitionText : MonoBehaviour
    {
       [SerializeField] bool switchBold;

        [SerializeField] bool switchCursvie;

        [SerializeField] float delay;

        TMP_Text text;

        private float d;

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
            d = delay;
        }

        private void FixedUpdate()
        {
            if(d > 0)
            {
                d -= Time.fixedDeltaTime;
            }
            else
            {
                d = delay;

                if (switchBold)
                {
                    if (text.fontStyle != FontStyles.Bold)
                        text.fontStyle = FontStyles.Bold;
                    else
                        text.fontStyle = FontStyles.Normal;
                }
                else
                {
                    if (switchCursvie)
                    {
                        if(text.fontStyle != FontStyles.Italic)
                            text.fontStyle = FontStyles.Italic;
                        else
                            text.fontStyle = FontStyles.Normal;
                    }
                }
            }
        }
    }
}