using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;
using UnityEngine.UIElements;
using System;

public class PaddleMouseActions : MonoBehaviour
{
    public GameObject paddle;
    [SerializeField] private float ClickCooldownTime; //used to track time since last click.
    [SerializeField] private float ClickCooldownTimeLimit;
    [SerializeField] private int MouseWheelTurn = 15; //int beause I want specific angles

    [SerializeField] private float MaxVelocity = 10;
    private float sqrMaxVelocity;
    private Rigidbody2D rb;

    private bool AvailableToClick = true;

    void Awake()
    {
        SetMaxVelocity(MaxVelocity);
    }

    void SetMaxVelocity(float MaxVelocity) //Calculates square of max velocity for performance
    {
        this.MaxVelocity = MaxVelocity;
        sqrMaxVelocity = MaxVelocity * MaxVelocity;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && AvailableToClick == true)
        {
            ClickCooldownTime = 0f;
            AvailableToClick = false;
            StartCoroutine(OnClick());
        }
        else
        {
            ClickCooldownTime += Time.deltaTime;
        }

        if (ClickCooldownTime >= ClickCooldownTimeLimit)
        {
            AvailableToClick = true;
        }

        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            paddle.transform.Rotate(0, 0, MouseWheelTurn);
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            paddle.transform.Rotate(0, 0, -MouseWheelTurn);
        }
    }


    IEnumerator OnClick()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //Mouse position is where the mouse is on the screen.
        Vector3 paddlePosition = paddle.transform.position; //create new Vector3 value to keep z in the same place.
        paddle.transform.position = new Vector3(mousePosition.x, mousePosition.y, paddlePosition.z);
        yield return null;
    }
}