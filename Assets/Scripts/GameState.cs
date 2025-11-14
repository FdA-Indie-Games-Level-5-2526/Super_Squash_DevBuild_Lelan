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

    public GameObject resultscanvas;
    public GameObject startcanvas;
    public GameObject pausecanvas;


    //void Start()
    //{
        //Time.timeScale = 0; //For the 'press space to start' screen.
    //}
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //Pausing
        {
            pausecanvas.SetActive(true);
            Time.timeScale = 0;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (startcanvas.activeSelf == true) //Starting up the levl
            startcanvas.SetActive(false);
            Time.timeScale = 1;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) //Touching the goal/results screen.
    {
        if (collision.gameObject.name == "Ball")
        {
            Time.timeScale = 0;
            resultscanvas.SetActive(true);
            Debug.Log("Finished Level");
        }
    }

    public void StartGame() //Begin game from the main menu.
    {
        SceneManager.LoadScene("TemplateLevel");
        Time.timeScale = 0; //doesn't work
        Debug.Log("Time should stop");
        startcanvas.SetActive(true);
    }

    public void Resume()
    {
        pausecanvas.SetActive(false);
        Time.timeScale = 1;
    }

    public void NextLevel() //Next level from results screen
    {
        pausecanvas.SetActive(false); //setting pause canvas to false to avoid a bug where the player may come across an already paused level if they enter it again after exiting from it.
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); //Move onto the next scene in build order.
    }

    public void RestartGame() //Restart the game from results screen
    {
        pausecanvas.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene("TemplateLevel");
        Debug.Log("Restarted Game");
    }

    public void RestartLevel() //Restart current level from going too fast.
    {
        pausecanvas.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Reloads current scene
        Time.timeScale = 0;
        startcanvas.SetActive(true); //to reshow start screen
    }

    public void QuitRun() //WQuit to title screen from results screen.
    {
        pausecanvas.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene("TitleScreen");
    }

    public void ExitGame() //Exit game from main menu.
    {
        Application.Quit();
    }
}