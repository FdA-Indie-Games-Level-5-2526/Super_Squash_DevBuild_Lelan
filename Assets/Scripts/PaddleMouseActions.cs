using UnityEngine;

public class PaddleMouseActions : MonoBehaviour
{
    public GameObject Paddle;
    Vector3 offset; //will prevent z position movements
    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //Mouse position is where the mouse is on the screen.
        if (Paddle)
        {
            Debug.Log("hi");
        }
    }
}
