using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] private float SquashVelocity;
    [SerializeField] private float MaxVelocity;
    [SerializeField] private float MinVelocity;

    [SerializeField] private float MinBounce;
    private float sqrMaxVelocity; //helpful for performance
    private Rigidbody2D rb;

    void Awake()
    {
        SetMaxVelocity(MaxVelocity);
        rb = GetComponent<Rigidbody2D>();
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
            Debug.Log("Original Velocity =" + rb.linearVelocity);
            rb.linearVelocity = rb.linearVelocity.normalized * MaxVelocity; //normalise velocity, limit to max velocity?
            Debug.Log("New Velocity =" + rb.linearVelocity);
        }
    }

void OnCollisionEnter2D(Collision2D collision)
{
        if (collision.gameObject.name == "Paddle")
        {
            Debug.Log("Paddle Bounce!");
            if (rb.linearVelocity.sqrMagnitude < MinVelocity)
            {
                Debug.Log("Too Slow!");
                rb.AddForce(transform.up * MinBounce);
            }
            if (rb.linearVelocity.sqrMagnitude > SquashVelocity)
            {
                SceneManager.LoadScene("TemplateLevel"); //hi
                Debug.Log("Squashed!");
            }

            //Vector2 velocity = collision.relativeVelocity; //Unsure what this does...
            // rb.linearVelocity = Vector2.Reflect(velocity, Vector2.right); //Allows ball to inherit paddle velocity, not what I want...
        }
}
} 

/*





*/