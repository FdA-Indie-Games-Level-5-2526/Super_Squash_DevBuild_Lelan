using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.Callbacks;
using Unity.VisualScripting;
using TMPro;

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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ball")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Debug.Log("Finished Level");
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("TemplateLevel");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("Restarted Game");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}