using Assets.GameFidgets;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent (typeof(SpriteRenderer))]
public class GameButton : MonoBehaviour, IGameClickableObject
{
    SpriteRenderer spriteRenderer;

    [SerializeField]
    Sprite RegularSprite;
    [SerializeField]
    Sprite PressedSprite;

    [UnityEngine.Header("How often will button action fire when hold down")]
    public float HoldPressCycle = 0.35f;

    public UnityAction<GameButton> OnPress;
    public UnityAction<GameButton> OnRelease;
    public UnityAction<GameButton> OnHold;

    bool isHold;
    float curentDelay;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer> ();
        spriteRenderer.sprite = RegularSprite;
    }

    public void OnPressed()
    {
        spriteRenderer.sprite = PressedSprite;
        OnPress.Invoke(this);
        curentDelay = HoldPressCycle;
        isHold = true;
    }

    public void OnReleased()
    {
        spriteRenderer.sprite = RegularSprite;
        isHold = false;
        OnRelease.Invoke(this);
    }

    private void FixedUpdate()
    {
        if (isHold)
        {
            if (curentDelay > 0) curentDelay -= Time.fixedDeltaTime;
            else
            {
                curentDelay = HoldPressCycle;
                OnHold.Invoke(this);
            }
        }
    }
}
