using Assets.Transitions;
using UnityEngine;
using UnityEngine.InputSystem;

public class SugarMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 pos1;
    private Vector2 pos2;

    [SerializeField] private ObjectSelector selector;

    [Header("Force Stuff")]
    [SerializeField] private float forceMultiplier = 5;
    [SerializeField] private int maxMagnitude = 100;

    [Header("Line")]
    [SerializeField] private int resolution = 10;
    [SerializeField] private float timeGap = 0.05f;

    private LineRenderer line;

    public PlaySound launchSound;

    void Start()
    {
        rb = selector.SelectedObject;
        line = gameObject.GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (rb == null) return;
        if (Mouse.current == null) return;
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            pos1 = Mouse.current.position.ReadValue();
        }
        if(Mouse.current.leftButton.isPressed)
        {
            Vector2 current = Mouse.current.position.ReadValue();
            Vector2 dir = current - pos1;
            Vector2 force = dir * forceMultiplier * -1;
            if (force.magnitude > maxMagnitude)
            {
                force = force.normalized * maxMagnitude;
            }
            DrawTrayectory(force);
        }
        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            pos2 = Mouse.current.position.ReadValue();
            Vector2 dir = pos2 - pos1;
            Vector2 force = dir * forceMultiplier * -1;
            if (force.magnitude > maxMagnitude)
            {
                force = force.normalized * maxMagnitude;
            }
            rb.AddForce(force, ForceMode2D.Impulse);
            pos1 = Vector2.zero;
            pos2 = Vector2.zero;
            HideTrayectory();

            launchSound.Play();
        }
    }
    private void DrawTrayectory(Vector2 impulse)
    {
        Vector2 x = rb.position;
        Vector2 v = rb.linearVelocity + impulse / rb.mass;
        Vector2 a = Physics2D.gravity * rb.gravityScale;

        line.positionCount = resolution;

        for(int i = 0; i < resolution; i++)
        {
            float t = i*timeGap;
            Vector2 r = x + v*t + 0.5f*a*(t*t);
            line.SetPosition(i, r);
        }
    }

    private void HideTrayectory()
    {
        line.positionCount = 0;
    }

    public void UpdateRB()
    {
        if (selector.SelectedObject == null) return;
        rb = selector.SelectedObject;
    }
}
