using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateLetters : MonoBehaviour {

    private Quaternion initialRotation;

	// Use this for initialization
	void Start () {
        initialRotation = transform.rotation;
	}
	
	// Update is called once per frame
	void Update () {
        transform.rotation = initialRotation;
	}
}
