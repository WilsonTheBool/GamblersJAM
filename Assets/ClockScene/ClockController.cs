using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.ClockScene
{
    public class ClockController : MonoBehaviour
    {
        public Camera camera;
        public Collider2D hourGear;
        public Collider2D minuteGear;

        public float hourChangeSpeed = 60f;
        public float minuteChangeSpeed = 1f;

        public float totalMinutes;

        public Transform hourHand;
        public Transform minuteHand;

        public int displayHours;
        public int displayMinutes;

        public UnityEvent NeededTimeSet;

        private void Start()
        {
            UpdateClock();
        }

        public TimeSpan GetTimeSpan()
        {
            return TimeSpan.FromMinutes(totalMinutes);
        }

        private void Update()
        {
            Vector2 scroll = Mouse.current.scroll.ReadValue();
            if (scroll.y != 0)
            {
                var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());

                var hit = Physics2D.Raycast(ray.origin, ray.direction);

                if(hit.collider != null)
                {
                    if(hit.collider == hourGear)
                    {
                        totalMinutes += hourChangeSpeed * Time.deltaTime * Mathf.Sign(scroll.y);
                        hourGear.transform.Rotate(new Vector3(0, 0, Mathf.Sign(scroll.y) * 10f));
                        minuteGear.transform.Rotate(new Vector3(0, 0, Mathf.Sign(scroll.y) * 600f));
                    }
                    else if (hit.collider == minuteGear)
                    {
                        totalMinutes += minuteChangeSpeed * Time.deltaTime * Mathf.Sign(scroll.y);
                        hourGear.transform.Rotate(new Vector3(0, 0, Mathf.Sign(scroll.y) * -2f));
                        minuteGear.transform.Rotate(new Vector3(0, 0, Mathf.Sign(scroll.y) * 10f));
                    }
                }

                UpdateClock();
            }
        }

        void UpdateClock()
        {
            var span = GetTimeSpan();

            //90/4 
            hourHand.eulerAngles = new Vector3(0, 0, (float)span.TotalHours * -30f);

            minuteHand.eulerAngles = new Vector3(0, 0, span.Minutes * -6f + span.Seconds * -0.1f);

            displayHours = span.Hours;
            displayMinutes = span.Minutes;

            
        }

        float waitDelay = 1f;

        bool canInvoke = true;

        private void FixedUpdate()
        {
            if ((displayHours == 11 || displayHours == 23) && (displayMinutes == 10 || displayMinutes == 9 || displayMinutes == 11))
            {
                waitDelay -= Time.fixedDeltaTime;

                if(waitDelay < 0)
                {
                    if (canInvoke)
                    {
                        canInvoke = false;

                        if(hourGear != null && minuteGear != null)
                        {
                            hourGear.enabled = false;
                            minuteGear.enabled = false;
                        }

                        NeededTimeSet.Invoke();
                    }
                    
                }
            }
            else
            {
                waitDelay = 1f;
            }
        }

    }
}