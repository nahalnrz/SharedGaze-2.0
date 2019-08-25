using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Agent : MonoBehaviour {

    public int behavior = 0; // 0 for stand still, 1 for pace
    public float pacePosition1 = 0f;
    public float pacePosition2 = 1f;
    private Vector3 p1;
    private Vector3 p2;
    public bool reachedP1 = true;
    public bool reachedP2 = false;
    private float distanceToP = 0.5f;
    private float moveSpeedMin = 1f;// variable defined to set movespeed randomly for each VH
    private float moveSpeedMax = 2f;
    public float moveSpeed;
    private Rigidbody rb;
    private Vector3 dummy;

    public bool turn1;
    public bool turn2;
    public bool init = true;

    //variables for locking the speed to a depth value
    private float[] speedArr = { 0.5f, 0.6f, 0.7f, 0.8f, 0.9f, 1.0f, 1.1f, 1.2f, 1.3f };
    private float[] originalZ = { 6.88f, 7.58f, 8.28f, 8.98f, 9.68f, 10.38f, 11.08f, 11.78f, 12.48f };
    //public float[] originalZ = new float[9];

    //private Vector3 offset;

    // im assuming the grid positions are 1x1 meter
    // use float to avoid casting
    //private float gridX; // the agents position on the grid
    //private float gridY;

    // Use this for initialization
    void Start () {
        // initialize the gridx and gridy based on closest position
        p1.Set(pacePosition1, transform.position.y, transform.position.z);
        p2.Set(pacePosition2, transform.position.y, transform.position.z);
        rb = GetComponent<Rigidbody>();
        //moveSpeed = Random.Range(moveSpeedMin,moveSpeedMax);
	}
	
	// Update is called once per frame
	void Update () {


        if (behavior == 1)
        {
            // pace behavior
            // check if we reached the edge of the environment
            if(Vector3.Distance(transform.position,p1) < distanceToP && !reachedP1)
            {
                reachedP1 = true;
                reachedP2 = false;
            }
            else if(Vector3.Distance(transform.position, p2) < distanceToP && !reachedP2)
            {
                reachedP1 = false;
                reachedP2 = true;
            }
            // move toward the specified point
            if (reachedP2)
            {
                init = false;
                //this part activates the turning around once the VH has reached this end of the path
                if (!turn1)
                {
                    this.gameObject.transform.Rotate(0, 180, 0);
                    turn2 = false;
                    turn1 = true;
                }
                // move toward p1
                dummy.Set(transform.position.x - moveSpeed * Time.deltaTime, transform.position.y, transform.position.z);
                rb.MovePosition(dummy);
            }
            else
            {
                //this part activates the turning around once the VH has reached this end of the path
                if (!turn2 && !init)
                {
                    this.gameObject.transform.Rotate(0, 180, 0);
                    turn1 = false;
                    turn2 = true;
                }
                // move toward p2
                dummy.Set(transform.position.x + moveSpeed * Time.deltaTime, transform.position.y, transform.position.z);
                rb.MovePosition(dummy);
            }
        }
	}

    public void ResetPosition()
    {
        behavior = 0;
        reachedP1 = true;
        reachedP2 = false;
        init = true;
        turn1 = false;
        turn2 = false;

    }

    public void setSpeed()
    {
        if (Mathf.Abs(transform.position.z - originalZ[0])<0.05)
        {
            moveSpeed = speedArr[0];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[1]) < 0.05)
        {
            moveSpeed = speedArr[1];
       
        }
        else if (Mathf.Abs(transform.position.z - originalZ[2]) < 0.05)
        {
            moveSpeed = speedArr[2];
  
        }
        else if (Mathf.Abs(transform.position.z - originalZ[3]) < 0.05)
        {
            moveSpeed = speedArr[3];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[4]) < 0.05)
        {
            moveSpeed = speedArr[4];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[5]) < 0.05)
        {
            moveSpeed = speedArr[5];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[6]) < 0.05)
        {
            moveSpeed = speedArr[6];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[7]) < 0.05)
        {
            moveSpeed = speedArr[7];

        }
        else if (Mathf.Abs(transform.position.z - originalZ[8]) < 0.05)
        {
            moveSpeed = speedArr[8];

        }
        else {
            moveSpeed = 0;
            Debug.Log("in 0");
        }

    }

    public void ResetPacePoints()
    {
        p1.Set(pacePosition1, transform.position.y, transform.position.z);
        p2.Set(pacePosition2, transform.position.y, transform.position.z);
        Vector3 halfway = new Vector3((pacePosition2 + pacePosition1) / 2, transform.position.y, transform.position.z);
        GetComponent<VHPlacement>().ResetPacePoints(halfway);
    }
}
