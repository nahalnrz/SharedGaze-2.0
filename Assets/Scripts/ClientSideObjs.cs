using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientSideObjs : MonoBehaviour {

	// Use this for initialization
	void Start () {
        if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient)
            Destroy(gameObject);
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
