using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Animator))]
public class animController : MonoBehaviour {

    private Animator anim;
    public bool reachedEnd;


	void Start () {
        anim = GetComponent<Animator>();
	}
	

	void Update () {
        AnimatorStateInfo animInfo = anim.GetCurrentAnimatorStateInfo(0);

        //this turns off the turn animation automatically 
        //if (animInfo.IsName("turn"))
        //{
        //    anim.SetBool("turn", false);
        //}

        //if VH hasn't reached the boundary (i.e., the reachedEnd boolean) keep walking, otherwise 
        //VH should turn around
        if (reachedEnd)
        {
            this.gameObject.transform.Rotate(0, 180, 0);
            anim.SetBool("walk", false);
            reachedEnd = false;
        }
        else
        {
            anim.SetBool("walk", true);
        }

    }
}
