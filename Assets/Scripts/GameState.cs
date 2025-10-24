using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.Callbacks;
using Unity.VisualScripting;

public class GameState : MonoBehaviour
{
    private Rigidbody2D rb;
    public GameObject goal;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Main Menu not implemented yet.");
        }
    }

    void OnCollisionEnter2D(Collision2D collision) //goal isn't goaling
    {
        if (collision.gameObject.name == "Ball")
        {
            SceneManager.LoadScene("TemplateLevel");
            Debug.Log("Finished Level");
        }
    }
}