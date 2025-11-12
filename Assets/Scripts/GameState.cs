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

    public GameObject canvas;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //Pausing
        {
            Debug.Log("Main Menu not implemented yet.");
        }
    }

    void OnCollisionEnter2D(Collision2D collision) //Touching the goal/results screen.
    {
        if (collision.gameObject.name == "Ball")
        {
            Time.timeScale = 0;
            canvas.SetActive(true);
            Debug.Log("Finished Level");
        }
    }

    public void StartGame() //Begin game from the main menu.
    {
        SceneManager.LoadScene("TemplateLevel");
    }

    public void NextLevel() //Next level from results screen
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); //Move onto the next scene in build order.
    }

    public void RestartGame() //Restart the game from results screen
    {
        SceneManager.LoadScene("TemplateLevel");
        Debug.Log("Restarted Game");
    }

    public void RestartLevel() //Restart current level from going too fast.
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Reloads current scene
    }

    public void QuitRun() //WQuit to title screen from results screen.
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void ExitGame() //Exit game from main menu.
    {
        Application.Quit();
    }
}