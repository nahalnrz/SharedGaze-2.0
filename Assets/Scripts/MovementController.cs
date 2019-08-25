using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementController : MonoBehaviour {

    public float translationSpeed;
    public float rotationSpeed;
    private float translationFactor;
    private float rotationFactor;

	void Start () {
		
	}
	
	
	void Update () {

        translationFactor = Input.GetAxis("Vertical");
        this.gameObject.transform.Translate(0,0,translationFactor*translationSpeed*Time.deltaTime);
        rotationFactor = Input.GetAxis("Horizontal");
        this.gameObject.transform.Rotate(0,rotationFactor*rotationSpeed*Time.deltaTime,0);
	}
}
