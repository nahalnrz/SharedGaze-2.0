using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VHPlacement : MonoBehaviour {

    private Vector3 initPos;
    private Quaternion initRot;
    private Agent agentScript;
    public float newZ;
    

	void Start () {
        initPos = transform.position;
        initRot = transform.rotation;
        agentScript = GetComponent<Agent>();
	}
	
	void Update () {
		
	}

    public void backToStart() {
        // call a variable change in agentScript
        agentScript.ResetPosition();

        //transform.position = new Vector3(transform.position.x, transform.position.y, newZ);
        transform.position = new Vector3(initPos.x,initPos.y, newZ);
        transform.rotation = initRot;
        
    }
    public float returnZ(float zVal) {
        newZ = zVal;
        return newZ;
    }

    public void ResetPacePoints(Vector3 pos)
    {
        initPos = pos;
    }
}
