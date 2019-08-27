#if UNITY_EDITOR || UNITY_STANDALONE_WIN
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;

public class ExperimentLogger : MonoBehaviour {


    public GameObject playerHead;
    private GameObject Canvas;
    public GameObject[] VH;


    private LineRendererScriptNew lrs;


    private StreamWriter strm;

    private bool isLogging;

    void Start() {
        Application.runInBackground = true;
        Canvas = GameObject.Find("Canvas");
        lrs = GameObject.Find("User").GetComponent<LineRendererScriptNew>();
    }
	
	
	void FixedUpdate () {
        if (Canvas == null) {
            Debug.Log("Canvas is not found");
            Canvas = GameObject.Find("Canvas");
        }
        if (lrs == null) {
            Debug.Log("lrs is not found");
            lrs = GameObject.Find("User").GetComponent<LineRendererScriptNew>();
        }

        if (isLogging) {


                String time = DateTime.Now.Hour.ToString("d2") + ", " + DateTime.Now.Minute.ToString("d2") + ", " + DateTime.Now.Second.ToString("d2") + ", " + DateTime.Now.Millisecond.ToString("d3") + ", ";
                String state = methodState();
                String targetName = lrs.targetName;
                //String startStop = lrs.expInt.ToString();


            //String tran = time + ", " + "partnerHead, " + logTran(partnerHead.transform) + ", " + state + ", " + targetName + ", "  + startStop + ", " + anchorState + ", " + anchorLocated + ", "
            //+ "\r\n" + time + ", " + "playerHead, " + logTran(playerHead.transform) + ", " + state + ", "  + targetName + ", " + startStop + ", " + anchorState + ", " + anchorLocated + ", "
            //+ "\r\n" + time + ", " + "anchorObj, " + logTran(anchorObj.transform) + ", " + state + ", " + targetName + ", " + startStop + ", " + anchorState + ", " + anchorLocated + ", "
            //+ "\r\n" + time + ", " + "targetHead, " + logTran(targetHead.transform) + ", " + state + ", "  + targetName + ", " + startStop + ", " + anchorState + ", " + anchorLocated + ", " + "\r\n";
            //strm.Write(tran);


            //new version of logging June 5th
            String tran =  time + ", " + "playerHead" +", "+ logTran(playerHead.transform) + ", " + state + ", " + targetName + ", " + VH[0].GetComponent<VHPlacement>().newZ + ", "
                + VH[0].GetComponent<Agent>().moveSpeed + ", " + VH[1].GetComponent<VHPlacement>().newZ + ", "+ VH[1].GetComponent<Agent>().moveSpeed + ", " 
                + VH[2].GetComponent<VHPlacement>().newZ + ", " + VH[2].GetComponent<Agent>().moveSpeed + ", " + VH[3].GetComponent<VHPlacement>().newZ + ", " 
                + VH[3].GetComponent<Agent>().moveSpeed + ", " + VH[4].GetComponent<VHPlacement>().newZ + ", " + VH[4].GetComponent<Agent>().moveSpeed + ", "
                + VH[5].GetComponent<VHPlacement>().newZ + ", " + VH[5].GetComponent<Agent>().moveSpeed + ", " + VH[6].GetComponent<VHPlacement>().newZ + ", " 
                + VH[6].GetComponent<Agent>().moveSpeed + ", " + VH[7].GetComponent<VHPlacement>().newZ + ", " + VH[7].GetComponent<Agent>().moveSpeed + ", "
                + VH[8].GetComponent<VHPlacement>().newZ + ", " + VH[8].GetComponent<Agent>().moveSpeed + ", " + "\r\n";
            strm.Write(tran);

        }
	}
    public void writeString() {
       
        String Time = DateTime.Now.Hour.ToString("d2") + "_" + DateTime.Now.Minute.ToString("d2") + "_" + DateTime.Now.Second.ToString("d2") + "_" + DateTime.Now.Millisecond + "_" + DateTime.Now.Date.Day.ToString("d2") + "_" + DateTime.Now.Date.Month.ToString("d2") + "_" +DateTime.Now.Date.Year.ToString("d2");

        if (Canvas) {
            String path = Time + "_" + ".csv";
            strm = new StreamWriter(path);
        }

    }
    public String logTran(Transform tran) {
        String str = tran.position.x.ToString() + ", " + tran.position.y.ToString() + ", " + tran.position.z.ToString() + ", " + tran.rotation.x.ToString() + ", "
            + tran.rotation.y.ToString() + ", " + tran.rotation.z.ToString() + ", " + tran.rotation.w.ToString()  + ", " + tran.eulerAngles.x.ToString() + ", " +
            tran.eulerAngles.y.ToString() + ", " + tran.eulerAngles.z.ToString();
        return str;
    }

    public String methodState() {
        String str = "";
        if (lrs.ray && lrs.follow) {
            str += "rayfollow";
        }
        //else if (lrs.ray && lrs.follow && lrs.acc) {
        //    str += "rayfollowacc";
        //}
        //else if (lrs.ray && lrs.follow && lrs.latency)
        //{
        //    str += "rayfollowlatency";
        //}
        //else if (lrs.ray && lrs.follow && lrs.lagNew)
        //{
        //    str += "rayfollowlag";
        //}
        //else if (lrs.ray && lrs.jitter1) {
        //    str += "rayjitter1";
        //}
        //else if (lrs.ray && lrs.jitter2) {
        //    str += "rayjitter2";
        //}
        //else if (lrs.ray && lrs.jitter3) {
        //    str += "rayjitter3";
        //}
        //else if (lrs.ray && lrs.jitter4) {
        //    str += "rayjitter4";
        //}
        //else if (lrs.ray && lrs.jitter5) {
        //    str += "rayjitter5";
        //}
        //else if (lrs.ray && lrs.latency1) {
        //    str += "raylatency1";
        //}
        //else if (lrs.ray && lrs.latency2)
        //{
        //    str += "raylatency2";
        //}
        //else if (lrs.ray && lrs.latency3)
        //{
        //    str += "raylatency3";
        //}
        //else if (lrs.ray && lrs.latency4)
        //{
        //    str += "raylatency4";
        //}
        //else if (lrs.ray && lrs.latency5)
        //{
        //    str += "raylatency5";
        //}
        else if (lrs.ray && lrs.acc1)
        {
            str += "rayacc1";
        }
        else if (lrs.ray && lrs.acc2)
        {
            str += "rayacc2";
        }
        else if (lrs.ray && lrs.acc3)
        {
            str += "rayacc3";
        }
        else if (lrs.ray && lrs.acc4)
        {
            str += "rayacc4";
        }
        else if (lrs.ray && lrs.acc5)
        {
            str += "rayacc5";
        }
        else if (lrs.ray && lrs.acc6)
        {
            str += "rayacc6";
        }
        else if (lrs.ray && lrs.acc7)
        {
            str += "rayacc7";
        }
        else if (lrs.cursor && lrs.acc1)
        {
            str += "cursoracc1";
        }
        else if (lrs.cursor && lrs.acc1)
        {
            str += "cursoracc1";
        }
        else if (lrs.ray && lrs.depthErr0) {
            str += "rayZ0";
        }
        else if (lrs.ray && lrs.depthErr1)
        {
            str += "rayZ1";
        }
        else if (lrs.ray && lrs.depthErr2)
        {
            str += "rayZ2";
        }
        else if (lrs.ray && lrs.depthErr3)
        {
            str += "rayZ3";
        }
        else if (lrs.ray && lrs.depthErr4)
        {
            str += "rayZ4";
        }
        else if (lrs.ray && lrs.depthErr5)
        {
            str += "rayZ5";
        }
        else if (lrs.ray && lrs.depthErr6)
        {
            str += "rayZ6";
        }
        else if (lrs.cursor && lrs.depthErr0)
        {
            str += "cursorZ0";
        }
        else if (lrs.cursor && lrs.depthErr1)
        {
            str += "cursorZ1";
        }
        else if (lrs.cursor && lrs.depthErr2)
        {
            str += "cursorZ2";
        }
        else if (lrs.cursor && lrs.depthErr3)
        {
            str += "cursorZ3";
        }
        else if (lrs.cursor && lrs.depthErr4)
        {
            str += "cursorZ4";
        }
        else if (lrs.cursor && lrs.depthErr5)
        {
            str += "cursorZ5";
        }
        else if (lrs.cursor && lrs.depthErr6)
        {
            str += "cursorZ6";
        }
        //else if (lrs.ray && lrs.prob1)
        //{
        //    str += "raylag1";
        //}
        //else if (lrs.ray && lrs.prob2)
        //{
        //    str += "raylag2";
        //}
        //else if (lrs.ray && lrs.prob3)
        //{
        //    str += "raylag3";
        //}
        //else if (lrs.ray && lrs.prob4)
        //{
        //    str += "raylag4";
        //}
        //else if (lrs.ray && lrs.prob5)
        //{
        //    str += "raylag5";
        //}
        else {
            str += "NA";
        }
        return str;
    }

    public void setLogTrue() {
        isLogging = true;
        writeString();
    }

    public void setLogFalse() {
        isLogging = false;
        strm.Close();
    }

}
#endif