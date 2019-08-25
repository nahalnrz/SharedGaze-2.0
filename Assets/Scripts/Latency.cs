using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Latency : MonoBehaviour {
    // This class should be added to all agents that are capable of being tracked
    // Specifically, it needs to be attached to the object considered to be the target in the lineRender script

    private float currentTime;// the current time updated each frame
    private float dTime;      // change in time, used for comparisons

    //public int latency1 = 200; // these are the specified values of latency to simulate (in ms)
    //public int latency2 = 500;
    // NOTE - these will be defined when calling the public func below to query positions

    private float wiggleRoom = 0.030f; // how close do we need to be (time) to the correct position
        // the average change in time per frame seems to be between 15-20 ms, we need to set wiggle to 
        // be slightly higher than this.
        // previously 0.021 - noticed some missed positions

    public bool isMoving = false; // if the VH isn't moving, no calculations will be performed
    private bool isTracked = false; // if the VH isnt tracked, no calcs are performed

    private Vector3 latencyPosition; // the position will be found and stored here

    // the DS arrays
    private float[] timeArray;
    private Vector3[] positionArray;
    private int maxLength = 200;
    private int currentLength = 0;


    // reference to attached agent script - we need this to determine if the agent is moving
    private Agent agentscript;

    public Transform gazeP;

	// Use this for initialization
	void Start () {
        agentscript = GetComponent<Agent>();
        if(agentscript.behavior != 1)
        {
            // VH is stationary, return current position
            isMoving = false;
            latencyPosition = transform.position;
        }
        else
        {
            isMoving = true;
            timeArray = new float[maxLength];
            positionArray = new Vector3[maxLength];
        }
	}
	
	// Update is called once per frame
	void Update () {
        // update the behavior from the agent script to look for behavior changes
        if (agentscript.behavior != 1 && isMoving)
        {
            // VH is stationary, return current position
            isMoving = false;
            latencyPosition = gazeP.position;//transform.position;
        }
        else if(agentscript.behavior == 1 && !isMoving)
        {
            isMoving = true;
            timeArray = new float[maxLength];
            positionArray = new Vector3[maxLength];
            // initialize the new arrays
            for(int i=0; i<maxLength; i++)
            {
                timeArray[i] = Time.time;
                positionArray[i] = gazeP.position;//transform.position;
                currentLength = 0;
            }
        }

        if ( isMoving )
        {
            // we are tracking a pacing VH, store current time/position in the DS
            currentTime = Time.time;
            if (currentLength >= maxLength)
            {
                // get rid of the oldest data
                // overwrite oldest data by going back to 0
                currentLength = 0;
            }
            timeArray[currentLength] = currentTime;
            positionArray[currentLength] = gazeP.position;//transform.position;
            currentLength += 1;
            //Debug.Log("Current time.time: " + currentTime.ToString());
        }        
	}

    public Vector3 GetAgentLatencyPosition(float c)
    {
        // assume that c is the amount of latency in ms

        float timeConverted = c / 1000f; // convert time in ms to sec
        float currentT = Time.time;
        bool foundP = false;
        //int minIndex = 0;

        if (isMoving)
        {
            // perform the search
            for (int i = 0; i < maxLength; i++)
            {
                //dTime = currentTime - timeArray[i];
                //if (dTime > timeConverted - wiggleRoom && dTime < timeConverted + wiggleRoom)
                if( currentT - timeConverted - wiggleRoom < timeArray[i] && currentT - timeConverted + wiggleRoom > timeArray[i])
                {
                    //Debug.Log("Found a position.");
                    foundP = true;
                    latencyPosition = positionArray[i];
                    break;
                }
            }
            // what about not finding a position?
            if(!foundP)
            {
                Debug.Log("Error: No correlated position found for specified latency of: " + c.ToString());
                latencyPosition = gazeP.position;
            }
        }
        else
        {
            latencyPosition = gazeP.position;
        }

        return latencyPosition;
    }
}
