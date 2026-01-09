using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using NUnit.Framework;

public class GameState : MonoBehaviour //This script handles pausing and other game states.
{
    private Rigidbody2D rb;
    public GameObject goal;

    public Transform paddle; //paddle, go button and camera is for the go button moving positions.
    //Camera cam;

    public Button GoButton;

    public GameObject resultscanvas;
    public GameObject startcanvas;
    public GameObject pausecanvas;
    //private bool ispaused; //Allows for unpausing with escape key too

    public static int PlayerLives = 3; //Static so it persists between scenes. Need this to restart the game with 3 lives.
    public TMP_Text LivesText;

    private AudioSource source; //Where sound originates from
    public AudioClip goalsound; //For hitting the goal
    public AudioClip buttonpresssound; //For pressing any button
    public AudioClip pausesound; //For pausing the game


    void Start()
    {
        //cam = GetComponent<Camera>();
        //Time.timeScale = 1;
        source = GetComponent<AudioSource>();
        //ispaused = false;
    }

    void Update()
    {
        Vector2 screenPos = Camera.main.WorldToScreenPoint(paddle.position); //Use main camera to create screen coordinates for the paddle position.
        if (Input.GetKeyDown(KeyCode.Escape)/* && ispaused == false */) //Pausing
        {
            //ispaused = true;
            source.PlayOneShot(pausesound, 2.0f);
            pausecanvas.SetActive(true);
            Time.timeScale = 0;
            GoButton.transform.position = new Vector2(screenPos.x, screenPos.y); //Teleports go button to recorded paddle position when pausing. DOESN'T WORK
            Debug.Log("Paddle coordinates are " + screenPos.x + screenPos.y);
        }
        /* if (Input.GetKeyDown(KeyCode.Escape) && ispaused == true) //these occur at exactly the same time!
        {
            //ispaused = false;
            source.PlayOneShot(buttonpresssound);
            pausecanvas.SetActive(false);
            startcanvas.SetActive(true);
            Debug.Log("Unpaused!");
        }
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            Debug.Log("Space Pressed");
            SpaceToStart();
            if (startcanvas.activeSelf == true)  //Starting up the level.
            {
                startcanvas.SetActive(false);
                Time.timeScale = 1;
            }
        }
    } 

    void SpaceToStart()
    {
        startcanvas.setActive = true;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (startcanvas.activeSelf == true)  //Starting up the level.
            {
                startcanvas.SetActive(false);
                Time.timeScale = 1;
            }
        } */
    } 

    void OnCollisionEnter2D(Collision2D collision) //Touching the goal/results screen.
    {
        if (collision.gameObject.name == "Ball")
        {
            source.PlayOneShot(goalsound, 1.0f); //Second parameter is volume.
            source.pitch = Random.Range(0.9f, 1.1f); //Randomise pitch for variety.
            Time.timeScale = 0;
            resultscanvas.SetActive(true);
            Debug.Log("Finished Level");
        }
    }

    public void StartGame() //Begin game from the main menu.
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(1.3f, 1.5f);
        SceneManager.LoadScene("Level1");
        Time.timeScale = 0;
        startcanvas.SetActive(true);
        //SpaceToStart(); //Brings up space to start screen directly after button press.
    }

    public void Resume() //I want this to bring up the start canvas.
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(1.3f, 1.5f);
        pausecanvas.SetActive(false);
        startcanvas.SetActive(true);
        //SpaceToStart();
    }

    public void Go()
    {
        source.PlayOneShot(buttonpresssound, 2.0f);
        source.pitch = Random.Range(1.3f, 1.5f);
        startcanvas.SetActive(false);
        Time.timeScale = 1;
    }

    public void NextLevel() //Next level from results screen
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(1.3f, 1.5f);
        pausecanvas.SetActive(false); //setting pause canvas to false to avoid a bug where the player may come across an already paused level if they enter it again after exiting from it.
        Time.timeScale = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); //Move onto the next scene in build order.
        //SpaceToStart();
    }

    /*public void RestartGame() //Restart the game from results screen. Doesn't work correctly.
    {
        pausecanvas.SetActive(false);
        Time.timeScale = 0;
        SceneManager.LoadScene("Level1");
        Debug.Log("Restarted Game");
        //SpaceToStart();
        PlayerLives = 3; //According to THIS script, PlayerLives is 3, but in BallBehaviour it's still 0.
        LivesText.SetText("Lives: 3");
    } */

    public void RestartLevel() //Restart current level from going too fast. BUG: Level 2 doesn't trigger this for some reason
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(0.9f, 1.1f);
        pausecanvas.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Reloads current scene
        Time.timeScale = 0;
        startcanvas.SetActive(true); //to reshow start screen
        //SpaceToStart();
    }

    public void QuitRun() //WQuit to title screen from results screen.
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(0.6f, 0.8f);
        pausecanvas.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene("TitleScreen");
    }

    public void ExitGame() //Exit game from main menu.
    {
        Application.Quit();
        Debug.Log("Quit!");
    }
}