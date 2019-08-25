using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorVisual : MonoBehaviour {

    public GameObject searcher;
    public GameObject target;
    public GameObject cursor;
    private Transform cursorT;
    private Vector3 startPosition;

	// Use this for initialization
	void Start () {
        startPosition.Set(0, 0, 0);
        cursorT = Instantiate(cursor, startPosition, Quaternion.identity, null).transform;
	}
	
	// Update is called once per frame
	void Update () {
	
        // draw the cursor at the distance of the target, but at the position defined by the gaze vector


	}
}
