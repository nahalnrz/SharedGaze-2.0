using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRendererScript : MonoBehaviour {

    private LineRenderer lr;

    public float range;
    private float objectfwd;
    public float jitterVal;
    private float timer;
    public float timeCap;
    private float tTimer;
    public float tTimeCap;
    private float ttTimer;
    public float ttTimeCap;

    public GameObject target;
    public GameObject head;
    public GameObject cursorObj;

    public bool follow;
    public bool jitter10;
    public bool jitter20;
    public bool cursor; // set to true for cursor, false for lineRenderer
    private Transform cursorT;

    private int[] jitterArray1 = {-5,5};
    private int[] jitterArray2 = { -10, 10};



	void Start () {
        lr = this.gameObject.GetComponent<LineRenderer>();
        cursorT = Instantiate(cursorObj, Vector3.zero, Quaternion.identity, null).transform;
	}
	

	void FixedUpdate () {

        if (!cursor)
        {
            // this part just covers the basics of the line renderer going out from the head of the VH
            lr.positionCount = 2;
            lr.startWidth = 0.01f;
            lr.endWidth = 0.01f;
            lr.SetPosition(0, this.gameObject.transform.position);

            // ray direction when idle
            if (!follow && !jitter10 && !jitter20)
            {
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }

            //if an object is chosen for the VH to follow with 0 jitter
            if (follow)
            {
                transform.LookAt(target.transform);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            //this controlls the jitter
            //else if (jitter10)
            //{

            //    transform.LookAt(target.transform);
            //    //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            //    timer += Time.deltaTime;
            //    if (timer > timeCap)
            //    {
            //        transform.Rotate(Random.Range(-jitterVal, jitterVal), jitterArray1[Random.Range(0, 2)], 0, Space.Self);
            //        lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            //        timer = 0;
            //    }
            //}

            ///new bit for jitter10
            else if (jitter10)
            {
                timer += Time.deltaTime;
                tTimer += Time.deltaTime;

                if (timer > timeCap) {
                    transform.Rotate(Random.Range(-jitterVal, jitterVal), jitterArray1[Random.Range(0, 2)], 0, Space.Self);
                    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    timer = 0;
                }
                if (tTimer > tTimeCap)
                    {
                        ttTimer += Time.deltaTime;
                        transform.LookAt(target.transform);
                        lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    //tTimer = 0;
                    if (ttTimer>ttTimeCap) {
                        tTimer = 0;
                            ttTimer = 0;
                    }
                    }
            }
            else if (jitter20)
            {

                transform.LookAt(target.transform);
                //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                timer += Time.deltaTime;
                if (timer > timeCap)
                {
                    transform.Rotate(Random.Range(-jitterVal, jitterVal), jitterArray2[Random.Range(0, 2)], 0, Space.Self);
                    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    timer = 0;
                }

            }
        }
        else
        {
            //set linerenderer values to zero
            lr.SetPosition(0, Vector3.zero);
            lr.SetPosition(1, Vector3.zero);
            // render the cursor at the target
            if (follow)
            {
                transform.LookAt(target.transform);
                cursorT.position = target.transform.position - Vector3.forward.normalized*0.5f;
            }
            else if(jitter10)
            {
                transform.LookAt(target.transform);
                timer += Time.deltaTime;
                if (timer > timeCap)
                {
                    transform.Rotate(Random.Range(-jitterVal, jitterVal), jitterArray1[Random.Range(0, 2)], 0, Space.Self);
                    cursorT.position = transform.position + range*this.gameObject.transform.forward;
                    //cursorT.position = cursorT.position - Vector3.forward * 0.5f;
                    cursorT.position = new Vector3(cursorT.position.x, cursorT.position.y, 6.6f);
                    timer = 0;
                }
            }
            else if(jitter20)
            {
                transform.LookAt(target.transform);
                timer += Time.deltaTime;
                if (timer > timeCap)
                {
                    transform.Rotate(Random.Range(-jitterVal, jitterVal), jitterArray2[Random.Range(0, 2)], 0, Space.Self);
                    cursorT.position = transform.position + range * this.gameObject.transform.forward - Vector3.forward.normalized*0.5f;
                    cursorT.position = cursorT.position - Vector3.forward * 0.5f;
                    //cursorT.position.Set(cursorT.position.x, cursorT.position.y, target.transform.position.z - 0.5f);
                    timer = 0;
                }
            }
        }


    }
}
