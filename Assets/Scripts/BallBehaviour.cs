using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class BallBehaviour : MonoBehaviour
{
    public GameObject pausecanvas;
    [SerializeField] private float SquashVelocity;
    [SerializeField] private float MaxVelocity;
    [SerializeField] private float MinVelocity;
    private float sqrMaxVelocity; //helpful for performance

    [SerializeField] private float MinBounce;

    public int BounceCount;
    public TMP_Text BounceScore;
    public TMP_Text ResultsBounceScore;
    //public int TotalRank; //For every rank, add a certain number of points to it's total. Certain thresholds give certain end ranks.
    //public TMP_Text TotalBounceScore; //Needs to only be used on the finish screen!

    public int SRankValue; //Number of bounces required to reach s rank
    public int ARankValue;
    public int BRankValue;
    public int CRankValue;
    public int DRankValue;

    public TMP_Text RankText; //The text that shows up on the results screen to show player's rank
    public float TimeBetweenBounces;
    private float TimeSinceBounce;


    public GameObject GameOvercanvas;
    public GameObject TooFastcanvas; //When the ball is squashed or hit too hard
    public GameObject LostLifecanvas;
    public bool isGameActive;

    public static int PlayerLives = 3; //Static so it persists between scenes
    public TMP_Text LivesText;
    private Rigidbody2D rb;

    private AudioSource source; //Setting up source for audio
    public AudioClip bouncesound; //Referencing bounce sound effect
    public AudioClip wallsound; //For bouncing on a wall
    public AudioClip deathsound; //For losing a life
    public AudioClip buttonpresssound; //For the restart button
    public AudioClip toofastsound; //For going too fast
    public float LowPitchRange = 0.9f;
    public float HighPitchRange = 1.1f;

    public void GameOver() //Processes that occur if the player's ball dies, if the player only has 1 life left, the game over sequence occurs.
    {
        if (PlayerLives >= 1)
        {
            LivesText.SetText("Lives: " + PlayerLives);
            isGameActive = false;
            LostLifecanvas.SetActive(true);
            Time.timeScale = 0;
        }
        else if (PlayerLives < 1)
        {
            GameOvercanvas.SetActive(true);
            Time.timeScale = 0;
        }
    }
    public void RestartGame() //Restart the game from results screen. Doesn't work correctly.
    {
        source.PlayOneShot(buttonpresssound, 1.0f);
        source.pitch = Random.Range(0.9f, 1.1f);
        pausecanvas.SetActive(false);
        Time.timeScale = 0;
        SceneManager.LoadScene("Level1");
        Debug.Log("Restarted Game");
        //SpaceToStart();
        PlayerLives = 3; //According to THIS script, PlayerLives is 3, but in BallBehaviour it's still 0.
        LivesText.SetText("Lives: 3");
    }

    void Awake()
    {
        SetMaxVelocity(MaxVelocity);
        rb = GetComponent<Rigidbody2D>();
        isGameActive = true; //Makes sure the game isn't paused when executed.
        //Time.timeScale = 1;
        LivesText.SetText("Lives: " + PlayerLives);
        source = GetComponent<AudioSource>();
    }

    void SetMaxVelocity(float MaxVelocity) //Calculates square of max velocity, for performance
    {
        this.MaxVelocity = MaxVelocity;
        sqrMaxVelocity = MaxVelocity * MaxVelocity;
    }

    void Update()
    {
        TimeSinceBounce += Time.deltaTime; //Makes TimeSinceBounce float based on time.
    }

    void FixedUpdate() //FixedUpdate is apparently better for rigidbody physics
    {
        // v = rb.linearVelocity;
        if (rb.linearVelocity.sqrMagnitude > sqrMaxVelocity) //if velocity is higher than max velocity
        {
            //Debug.Log("Original Velocity =" + rb.linearVelocity);
            rb.linearVelocity = rb.linearVelocity.normalized * MaxVelocity; //normalise velocity, limit to max velocity?
            //Debug.Log("New Velocity =" + rb.linearVelocity);
        }
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Paddle")
        {
            if (TimeSinceBounce > TimeBetweenBounces) //If time beween bounces is less than a certain amount (cooldown to prevent several bounces)
            {
                source.PlayOneShot(bouncesound, 1.0f); //Play bounce sfx
                source.pitch = Random.Range(LowPitchRange, HighPitchRange); //Randomise pitch for variety
                BounceCount++; //Adds 1 to the bounce count.
                BounceScore.SetText("Bounces: " + BounceCount);
                ResultsBounceScore.SetText("Bounces: " + BounceCount);
                TimeSinceBounce = 0;
            }
            //BounceCount++;
            //BounceScore.SetText("Bounces: " + BounceCount);
            //Debug.Log("Paddle Bounce!");
            if (rb.linearVelocity.sqrMagnitude < MinVelocity)
            {
                //Debug.Log("Too Slow!");
                rb.AddForce(transform.up * MinBounce);
            }
            if (rb.linearVelocity.sqrMagnitude > SquashVelocity) //make sure this DOESN'T lose a life.
            {
                source.PlayOneShot(toofastsound, 1.0f); //Play 'too fast' sound effect
                TooFastcanvas.SetActive(true);
                Time.timeScale = 0;
                //Debug.Log("Squashed!");
            }
            //TooFastcanvas.SetActive(true);
                //Time.timeScale = 0;

            //Vector2 velocity = collision.relativeVelocity; //Unsure what this does...
            // rb.linearVelocity = Vector2.Reflect(velocity, Vector2.right); //Allows ball to inherit paddle velocity, not what I want...
        }
        if (collision.gameObject.CompareTag("Death"))
        {
            source.PlayOneShot(deathsound, 1.0f);
            PlayerLives -= 1; //Subtract 1 life when hitting a death zone.
            Debug.Log("Lives left: " + PlayerLives);
            GameOver();
        }
        if (collision.gameObject.CompareTag("ZeroGrav"))
        {
            rb.gravityScale = 0;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            source.PlayOneShot(wallsound, 1.0f);
            source.pitch = Random.Range(LowPitchRange, HighPitchRange);
        }

        if (BounceCount <= SRankValue) //Lower than bounces required to reach S rank limit. This is not in Update() for performance.
        {
            RankText.SetText("RANK: S"); //Change the inactive RankText to show a specific rank every time a bounce occurs.
            //SRankCount += 1;
        }
        if ((BounceCount > SRankValue) && (BounceCount <= ARankValue)) //Lower than S rank limit, higher than A rank limit.
        {
            RankText.SetText("Rank: A");
            //TotalRank += 1; //Add 1 point to total rank score. These need to be added when reaching the goal.
        }
        if ((BounceCount > ARankValue) && (BounceCount <= BRankValue))
        {
            RankText.SetText("Rank: B");
            //TotalRank += 2;
        }
        if ((BounceCount > BRankValue) && (BounceCount <= CRankValue))
        {
            RankText.SetText("Rank: C");
            //TotalRank += 3;
        }
        if ((BounceCount > CRankValue) && (BounceCount <= DRankValue))
        {
            RankText.SetText("Rank: D");
            //TotalRank += 4;
        }
        if (BounceCount > DRankValue)
        {
            RankText.SetText("Rank: F");
            //TotalRank += 5;
        }

        /*if (TotalRank <= 1) //'Total rank score' determines the final rank on final results screen. This needs to happen only once when the player reaches the goal.
        {
            TotalBounceScore.SetText("Final Rank: S");
        }
        if ((TotalRank > 1) && (TotalRank <= 3))
        {
            TotalBounceScore.SetText("Final Rank: A");
        }
        if ((TotalRank > 3) && (TotalRank <= 6))
        {
            TotalBounceScore.SetText("Final Rank: B");
        }
        if ((TotalRank > 6) && (TotalRank <= 10))
        {
            TotalBounceScore.SetText("Final Rank: C");
        }
        if ((TotalRank > 10) && (TotalRank <= 15))
        {
            TotalBounceScore.SetText("Final Rank: D");
        }
        if ((TotalRank > 15))
        {
            TotalBounceScore.SetText("Final Rank: F");
        }
    }

} 


void OnCollisionStay2D(Collision2D collided)
    {
        if (collision.gameObject.CompareTag("ZeroGrav"))
        {
            Debug.Log("ZeroGrav activated");
            rb.gravityScale = 0; //doesn't work!
            
        }
    }
*/
    }
}