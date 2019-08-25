using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class temp : MonoBehaviour {

    public GameObject[] VH;
	
	void Start () {
		
	}
	void Update () {

        if (Input.GetKey(KeyCode.P)) {
            GameObject.Find("q1client").GetComponent<Text>().enabled = true;
            for (int i = 0; i < VH.Length; i++)
            {
                VH[i].SetActive(false);

            }
        }
        if (Input.GetKey(KeyCode.L)) {
            GameObject.Find("q1client").GetComponent<Text>().enabled = false;
            for (int i = 0; i < VH.Length; i++)
            {
                VH[i].SetActive(true);
            }
        }
    }
}
