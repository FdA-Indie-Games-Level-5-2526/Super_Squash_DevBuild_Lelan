using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine.Rendering;
using UnityEditor.Callbacks;

public class PaddleMouseActions : MonoBehaviour
{
    public GameObject paddle;
    [SerializeField] private float ClickCooldownTime; //used to track time since last click.
    [SerializeField] private float ClickCooldownTimeLimit;
    [SerializeField] private int MouseWheelTurn = 15; //int beause I want specific angles
    //private bool AvailableToClick = true;

    private Vector3 mousePosition;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {

        /*if (Input.GetMouseButtonDown(0)) //&& AvailableToClick = true
        {
            ClickCooldownTime = 0f;
            AvailableToClick = false;
            StartCoroutine(OnClick()); */
            mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, paddle.transform.position.z));
            rb.MovePosition(mousePosition);
            //rb.MoevPositionAndRotation, experiment with this maybe?
        
        /*else
        {
            ClickCooldownTime += Time.deltaTime;
        }

        if (ClickCooldownTime >= ClickCooldownTimeLimit)
        {
            AvailableToClick = true;
        }
        */

        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            paddle.transform.Rotate(0, 0, MouseWheelTurn);
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            paddle.transform.Rotate(0, 0, -MouseWheelTurn);
        }
    }
}

    /*IEnumerator OnClick()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //Mouse position is where the mouse is on the screen.
        Vector3 paddlePosition = paddle.transform.position; //create new Vector3 value to keep z in the same place.
        paddle.transform.position = new Vector3(mousePosition.x, mousePosition.y, paddlePosition.z);
        yield return null;
    }
} */