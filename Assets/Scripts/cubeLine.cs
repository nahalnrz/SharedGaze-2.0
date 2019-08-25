using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cubeLine : MonoBehaviour {

    public readCSV read;
    public int index;
    public int i = 0;

    public bool move;

    public GameObject target;

    private LineRenderer lr;
    private float range = 10;

	void Start () {
        index = read.offsetx.Length;
        lr = GetComponent<LineRenderer>();
	}

	void FixedUpdate () {
        lr.SetPosition(0, transform.position);
        //lr.SetPosition(1, transform.position + transform.forward * range);
        transform.LookAt(target.transform);

        if (move)
        {
            if (i >= 0 && i != index - 1)
            {
                Debug.Log("init");
                //transform.Rotate(read.offsetx[i++], read.offsety[i++], 0);
                lr.SetPosition(1, transform.position + new Vector3(read.offsetx[i++], read.offsety[i++], 0) + transform.forward * range);
            }
            if (i >= index - 1)
            {
                Debug.Log("end");
                lr.SetPosition(1, transform.position + (transform.forward + new Vector3(read.offsetx[i], read.offsety[i], 0)) * range);
                //transform.Rotate(read.offsetx[i], read.offsety[i], 0);
                i = 0;
            }
        }
        else {
            lr.SetPosition(1, transform.position + transform.forward * range);
        }
    }
}
