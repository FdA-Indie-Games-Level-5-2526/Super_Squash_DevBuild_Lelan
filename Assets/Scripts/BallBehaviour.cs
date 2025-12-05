using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] private float SquashVelocity;
    [SerializeField] private float MaxVelocity;
    [SerializeField] private float MinVelocity;

    [SerializeField] private float MinBounce;

    public int BounceCount;


    public GameObject GameOvercanvas;
    public GameObject TooFastcanvas;
    public bool isGameActive;

    //public int PlayerLives; //public to reference in other scenes?

    public void GameOver()
    {
        //if (int PlayerLives < 2)
        isGameActive = false;
        GameOvercanvas.SetActive(true);
        Time.timeScale = 0;
        //else?
    }
    private float sqrMaxVelocity; //helpful for performance
    private Rigidbody2D rb;

    void Awake()
    {
        SetMaxVelocity(MaxVelocity);
        rb = GetComponent<Rigidbody2D>();
        isGameActive = true;
        //Time.timeScale = 1;
    }

    void SetMaxVelocity(float MaxVelocity) //Calculates square of max velocity
    {
        this.MaxVelocity = MaxVelocity;
        sqrMaxVelocity = MaxVelocity * MaxVelocity;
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
            BounceCount++;
            //Debug.Log("Paddle Bounce!");
            if (rb.linearVelocity.sqrMagnitude < MinVelocity)
            {
                //Debug.Log("Too Slow!");
                rb.AddForce(transform.up * MinBounce);
            }
            if (rb.linearVelocity.sqrMagnitude > SquashVelocity) //make sure this DOESN'T lose a life.
            {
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
            //PlayerLives - 1;
            GameOver();
        }
        if (collision.gameObject.CompareTag("ZeroGrav"))
        {
            rb.gravityScale = 0;
        }
        
    }


} 

/*
void OnCollisionStay2D(Collision2D collided)
    {
        if (collision.gameObject.CompareTag("ZeroGrav"))
        {
            Debug.Log("ZeroGrav activated");
            rb.gravityScale = 0; //doesn't work!
            
        }
    }




*/