using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] private float MaxVelocity;
    [SerializeField] private float MinVelocity;

    [SerializeField] private float MinBounce;
    private float sqrMaxVelocity;
    private Rigidbody2D rb;

    void Awake()
    {
        SetMaxVelocity(MaxVelocity);
        rb = GetComponent<Rigidbody2D>();
    }

    void SetMaxVelocity(float MaxVelocity) //Calculates square of max velocity for performance
    {
        this.MaxVelocity = MaxVelocity;
        sqrMaxVelocity = MaxVelocity * MaxVelocity;
    }

    void FixedUpdate() //Apparently better for rigidbody physics
    {
        // v = rb.linearVelocity;
        if (rb.linearVelocity.sqrMagnitude > sqrMaxVelocity) //if velocity is higher than max velocity
        {
            rb.linearVelocity = rb.linearVelocity.normalized * MaxVelocity; //normalise velocity, limit to max velocity?
        }
    }

   // void OnCollisionEnter2D(Collision2D collision)
   // {
   //     
   // }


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
            
       //Vector2 velocity = collision.relativeVelocity; //Unsure what this does...
       // rb.linearVelocity = Vector2.Reflect(velocity, Vector2.right); //Allows ball to inherit paddle velocity, not what I want...
    }
}
} 

/*





*/