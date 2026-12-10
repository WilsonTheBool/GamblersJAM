using UnityEngine;
using UnityEngine.InputSystem;

public class KnobScript : MonoBehaviour
{
    private float previousAngle;
    [SerializeField] private float minRotation = -135f;
    [SerializeField] private float maxRotation = 135f;
    private float initialRotation;
    private float rotation = 0f;
    private Collider2D knobCollider;

    private bool dragging;

    public float Opening => Mathf.InverseLerp(minRotation, maxRotation, rotation);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dragging = false;
        knobCollider = GetComponent<Collider2D>();
        initialRotation = Random.Range(minRotation, maxRotation);
        rotation = Mathf.Clamp(initialRotation, minRotation, maxRotation);
        transform.localRotation = Quaternion.Euler(0, 0, rotation);
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current == null) return;
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 cursor = Mouse.current.position.ReadValue();
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(cursor);

            if (knobCollider.OverlapPoint(worldPos))
            {
                dragging = true;
                previousAngle = getMouseAngle();
            }
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            dragging = false;
        }
        if (Mouse.current.leftButton.isPressed)
        {
            if (!dragging) return;
            float currentAnlgle = getMouseAngle();
            float delta = Mathf.DeltaAngle(previousAngle, currentAnlgle);

            rotation = Mathf.Clamp(rotation + delta, minRotation, maxRotation);
            Debug.Log($"{name}: Rotation = {rotation}, Delta = {delta}");
            transform.localRotation = Quaternion.Euler(0, 0, rotation);

            previousAngle = currentAnlgle;
        }
    }

    private float getMouseAngle()
    {
        Vector2 cursor = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(cursor);
        return Mathf.Atan2(worldPos.y - transform.position.y, worldPos.x - transform.position.x) * Mathf.Rad2Deg;
    }
}
