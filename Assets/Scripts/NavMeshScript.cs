using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshScript : MonoBehaviour {

    public GameObject[] walkingTarget;
    private NavMeshAgent nma;
    public bool reached;



	void Start () {
        nma = GetComponent<NavMeshAgent>();
        nma.autoBraking = false;
    }
	

	void Update () {

        if (reached) {
            nma.destination = walkingTarget[0].transform.position;
        }
        else {
            nma.destination = walkingTarget[1].transform.position;
        }
	}
}
