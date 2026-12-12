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
            Destroy(gameObject);
        }
    }
}
