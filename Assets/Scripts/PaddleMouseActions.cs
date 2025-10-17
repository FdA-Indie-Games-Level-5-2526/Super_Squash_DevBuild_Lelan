using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class PaddleMouseActions : MonoBehaviour
{
    public GameObject paddle;
    [SerializeField] private float ClickCooldownTime;
    [SerializeField] private float ClickCooldownTimeLimit;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (ClickCooldownTime >= ClickCooldownTimeLimit)
            {
                StartCoroutine(OnClick());
                ClickCooldownTime = 0f;
            }
            else
            {
                ClickCooldownTime += Time.deltaTime;
            }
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