using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class ObjectSelector : MonoBehaviour
{
    [SerializeField] private List<Rigidbody2D> objects;
    [SerializeField] private int selectedIndex = 0;
    [SerializeField] private SugarMovement movement;

    public int SelectedIndex => selectedIndex;
    public Rigidbody2D SelectedObject => objects[selectedIndex];

    public UnityEvent<int> onUpdate = new();

    public void IncreaseIndex()
    {
        if (selectedIndex == objects.Count - 1)
        {
            onUpdate.Invoke(11);
            Debug.Log("Win");
        }
        else
        {
            selectedIndex++;
            onUpdate.Invoke(selectedIndex);
        }

        
    }

    public void UpdateRB()
    {
        movement.UpdateRB();
    }
}
