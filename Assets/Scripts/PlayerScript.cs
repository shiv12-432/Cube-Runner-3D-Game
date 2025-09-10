using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public new Rigidbody rigidbody;
    public float force = 1500f;
    public float increseForce = 50f;
    public float Speed = 10f;
    public float maxX;
    public float minX;
    public bool isMovingLeft=false;
    public bool isMovingRight=false;

    public Score scores;
    

  

    // Update is called once per frame
    void Update()
    {


        Vector3 playerPos = transform.position;

        if (playerPos.x < minX)
        {
            playerPos.x = minX;

        }
        if (playerPos.x > maxX)
        {
            playerPos.x = maxX;

        }

            transform.position = playerPos;
            if (  Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || isMovingRight )
            {

                RightMove();
               // transform.position = transform.position + new Vector3(Speed * Time.deltaTime, 0, 0);  * keyboard code 
            }
            if ( Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || isMovingLeft)
            {
                LeftMove();
                //transform.position = transform.position - new Vector3(Speed * Time.deltaTime, 0, 0); * keyboard code
            }


        }
            private void FixedUpdate()
        {
        if (scores.myScore <= 10)
        {
            rigidbody.AddForce(0,0,force * Time.deltaTime);
        }
        else if (scores.myScore <= 20)
        {
            rigidbody.AddForce(0, 0, (force + increseForce) * Time.deltaTime);
        }
        else if(scores.myScore <= 30)
        {
            rigidbody.AddForce(0, 0, (force + 2*increseForce) * Time.deltaTime);
        }
        else if (scores.myScore <= 40)
        {
            rigidbody.AddForce(0, 0, (force + 2.75f * increseForce) * Time.deltaTime);
        }
        else if(scores.myScore <= 50)
        {
            rigidbody.AddForce(0, 0, (force + (3.5f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 60)
        {
            rigidbody.AddForce(0, 0, (force + (5 * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 75)
        {
            rigidbody.AddForce(0, 0, (force + (5.7f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 95)
        {
            rigidbody.AddForce(0, 0, (force + (6.2f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 110)
        {
            rigidbody.AddForce(0, 0, (force + (6.4f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 125)
        {
            rigidbody.AddForce(0, 0, (force + (6.6f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 150)
        {
            rigidbody.AddForce(0, 0, (force + (7 * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 200)
        {
            rigidbody.AddForce(0, 0, (force + (7.3f * increseForce)) * Time.deltaTime);
        }
        else if (scores.myScore <= 225)
        {
            rigidbody.AddForce(0, 0, (force + (7.6f * increseForce)) * Time.deltaTime);
        }
        else
        {
            rigidbody.AddForce(0, 0, (force + (8 * increseForce)) * Time.deltaTime);
        }

    }
    // for mobile gaming code start here

    public void TriggerLeft(bool canMove)
    {
        isMovingLeft = canMove;
    }
    public void TriggerRight(bool canMove)
    {
        isMovingRight = canMove;
    }

    public void LeftMove()
    {
        transform.position = transform.position - new Vector3(Speed * Time.deltaTime, 0, 0);
    }

    public void RightMove()
    {
        transform.position = transform.position + new Vector3(Speed * Time.deltaTime, 0, 0);
    }

}