using UnityEngine;

public class UpdateSelection : MonoBehaviour
{
    [SerializeField] private ObjectSelector selector;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger");
        if (collision.gameObject.tag == "Finish")
        {
            // You can implement the cup movement here, before the next cube is selected.
            Debug.Log("Finish");
            selector.IncreaseIndex();
            selector.UpdateRB();

            var rb = gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocityX = Mathf.Min(rb.linearVelocityX, 1);
            rb.linearDamping = 30f;

            LeanTween.scale(gameObject, new Vector3(0.02f, 0.02f, 1), 3).setOnComplete(()=>Destroy(gameObject));
            //Destroy(gameObject);
        }
    }
}
