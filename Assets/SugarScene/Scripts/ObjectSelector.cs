using UnityEngine;
using System.Collections.Generic;

public class ObjectSelector : MonoBehaviour
{
    [SerializeField] private List<Rigidbody2D> objects;
    [SerializeField] private int selectedIndex = 0;
    [SerializeField] private SugarMovement movement;

    public int SelectedIndex => selectedIndex;
    public Rigidbody2D SelectedObject => objects[selectedIndex];

    public void IncreaseIndex()
    {
        if(selectedIndex == objects.Count - 1)
        {
            // Win logic
            Debug.Log("Win");
        }
        else selectedIndex++;
    }

    public void UpdateRB()
    {
        movement.UpdateRB();
    }
}
