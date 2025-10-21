using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [SerializeField] private float MaxVelocity;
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

}
