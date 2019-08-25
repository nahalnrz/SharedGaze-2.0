using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class LineRendererScriptNew : MonoBehaviour
{

    private LineRenderer lr;

    public float range; // decides the possible depth of the line rendered
    private float depthRange;
    private float depthInit = -0.4f;
    private float objectfwd;
    private float jitterVal1 = 3; // the maximum value of deviation for jitter on Y axis
    private float jitterVal2 = 6;
    private float jitterVal3 = 9;
    private float jitterVal4 = 12;
    private float jitterVal5 = 15;

    //timer values controlling the back and forths between smooth pursuit and jitter
    private float timer;
    private float timeMin = 0.5f; //the smaller this value is the sooner it starts to jitter each frame
    private float timeMax = 1.0f;
    private float tTimer;
    private float tTimeMin = 0.8f; //the smaller this value is the sooner it starts a pursuit gaze behavior each frame
    private float tTimeMax = 1f;
    private float ttTimer;
    private float ttTimeMin = 0.5f; // the bigger this value is the longer the gaze stays in pursuit mode
    private float ttTimeMax = 0.8f;

    private GameObject target;
    public GameObject cursorObj;
    private GameObject hitObj;


    //Logging variables
    public string targetName;
    public int expInt;
    public AudioSource[] aud;
    public Transform targetTransform;

    // ERROR MODES
    //jitter variables
    public bool follow;     // control, with no error
    public bool jitter1;   // 10% jitter
    public bool jitter2;   // 20% jitter
    public bool jitter3;
    public bool jitter4;
    public bool jitter5;

    //latency variables
    public bool latency1;   // 200 ms latency
    public bool latency2;   // 500 ms latency
    public bool latency3;
    public bool latency4;
    public bool latency5;
    private float latencyAmt1 = 200f;
    private float latencyAmt2 = 400;
    private float latencyAmt3 = 600;
    private float latencyAmt4 = 800;
    private float latencyAmt5 = 1000;
    public float zAdjustment = 0.25f; // adjust this so cursor is outside the mesh of the agent
    //accuracy variables
    public bool acc1;      // accuracy at 0.5 degrees
    public bool acc2;      // accuracy at 1.0 degrees
    public bool acc3;      // accuracy at 1.5 degrees
    public bool acc4;      // accuracy at 2.0 degrees
    public bool acc5;      // accuracy at 2.5 degrees


    //variables for lag
    public bool lag;
    private bool isActive = false;
    private float lagSwitchMin = 0f;
    private float lagSwitchMax = 1f;
    private float lagSwitch;
    private float lagStayMin = 2f;
    private float lagStayMax = 2.5f;
    private float lagStay;
    public Vector3 lastPos;

    // VISUALIZATION MODES - Consider changing this to an int if we use more than 2 visualization modes
    public bool ray;
    public bool cursor; // set to true for cursor
    public bool spotlight;

    private Transform cursorT;
    private int[] jitterArray1 = { -3, 3 };
    private int[] jitterArray2 = { -6, 6 };
    private int[] jitterArray3 = { -9, 9 };
    private int[] jitterArray4 = { -12, 12 };
    private int[] jitterArray5 = { -15, 15 };
    private float depth; // used in the cursor code to mark the depth of a target
    private Latency latencyScript; // this is set to the latency script on the tracked VH
    private Vector3 latencyPosition; // this gets set by the latency script

    public GameObject[] VH;
    public GameObject VHParent;
    public GameObject anchorObj;
    public RandomFromDistribution.ConfidenceLevel_e conf_level = RandomFromDistribution.ConfidenceLevel_e._95;

    // variables for Randomized selection and no repeating of VHs
    private int nSelections = 0;
    private int[] pastVH; // stores the past selections

    // variable for Spotlight object
    public GameObject highlighter;

    //variables used for the networking bits
    public int index;
    private bool isClient;

    private NetworkManager_Custom nmc;

    public Vector3 eyeOffset;
    private Vector3 posVector;
    private Vector3 rotVector;
    private Vector3 temp;

    public InputField posText;
    public InputField rotText;

    private int inputPos;

    private float heightScanOffset = 0; // this value will be added to the height of the agent to simulate a scanning up and down effect.
    private float scaleScan = 0.445f;   // this will be the amount in meters to scan up and down.
    private Vector3 scanVec1;
    private Vector3 scanVec2;


    public float[] zArray = new float[9]; // this array stores the depth values of all the virtual human bystanders in the scene
    private float shuffleTemp;
    private bool arrayCheck;
    private float ind;
    private int rnd;
    private float rndTemp;
    private float[] originalZ = { 6.88f, 7.58f, 8.28f, 8.98f, 9.68f, 10.38f, 11.08f, 11.78f, 12.48f };


    // AE: variables for reading from file 
    // if framerate is an issue, we need to create an array in memory that holds the SimGazePoints...
    private string SimGazeFile = "D:/Nahal/Lab/GitHub/SharedGaze/SimGazeData/normalizedSimGaze.csv";
    //public List<double> SimGazeTimes;   // stored in the first column of the file
    //public List<double> SimGazeXPos;    // stored in the second column of the file
    //public List<double> SimGazeYPos;    // stored in the third column of the file
    private int SimGazeIndex = 0;
    private int SimGazeScanDirection = 0; // 0 for increasing, 1 for decreasing (this lets us look through the array)
    private int arrayLength = 0; // stores the total length of the simGaze Array
    private Vector3 gaze1;
    private Vector3 gaze2;
    private Vector3 gazeOffset;
    private float distTargetToAgent;
    private float scaleX;
    private float scaleY;
    private float accuracyOffset;

    //lag's new varibales based on the frame drop idea
    public bool lagNew;
    public bool prob1;
    public bool prob2;
    public bool prob3;
    public bool prob4;
    public bool prob5;


    private float probVal;
    private float probRnd;
    private bool isProb;
    private bool stayInLag;
    private float timeCap;
    private float timerCap;


    //variables for the speed array and changes to the array

    private float[] speedArr1 = { 0.6f, 0.65f, 0.7f, 0.75f, 0.8f, 0.85f, 0.9f, 0.95f, 1.0f };
    private float[] speedArr2 = {1.0f, 0.95f, 0.9f, 0.85f, 0.8f, 0.75f, 0.7f, 0.65f, 0.6f };
    public float[] speedArrNew = new float[9];
    public int rndDir;
    public int accept;
    public int rndHolder;
    private int startInd;
    private int k = 2; // k indicates the distance between two neighbors

    //varibles added for depth error level
    public bool depthErr1;
    public bool depthErr2;
    public bool depthErr3;
    public bool depthErr4;
    public bool depthErr5;
    public bool depthErr6;

    public float depthValue;

    //Block varibles, these are probably only useful for example, to distinguish between the follow from jitter and follow from lag

    public bool jitter;
    public bool acc;
    public bool latency;

    private BigMess messyArrays;

    private bool expTimer = false;
    private float expT;
    public Text timeSlot;

    // new scan behavior variables
    private float poi;
    private float scanTime = 0f;
    private string currentGazePoint = "GazePoint";

    private void Awake()
    {
        nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
    }
    void Start()
    {
        messyArrays = GetComponent<BigMess>();
        arrayLength = 684;

        lr = this.gameObject.GetComponent<LineRenderer>();
        cursorT = Instantiate(cursorObj, Vector3.zero, Quaternion.identity, null).transform;

        //initializing target to always start with dummyObject in front of the VH partner
        target = GameObject.Find("dummyObject");
        if (target)
        {
            targetName = target.name;
            if (targetName != null && !checkState())
            {
                GameObject.Find("name").GetComponent<Text>().text = targetName;
            }
        }

        // NOTE - if we change targets during runtime, we also need to reassign the latencyScript
        if (target != null)
            latencyScript = target.GetComponent<Latency>();

        //nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();

        // create an array that holds all previously chosen agents and set it to 0
        // selected agents will be marked as 1 later
        pastVH = new int[VH.Length];
        for (int i = 0; i < VH.Length; i++)
            pastVH[i] = 0;

        highlighter.SetActive(false);

        //The zArray is initialized here
        for (int i = 0; i < zArray.Length; i++)
        {
            zArray[i] = VH[i + 1].transform.position.z;
        }

        //SimGazeTimes = messyArrays.Times;
        //// AE: initialize the array of SimGaze positions from file
        //// THIS ASSUMES WE HAVE A FILE OF NORMALIZED DATA 
        //StreamReader fileReader = new StreamReader(SimGazeFile);
        //if (fileReader == null)
        //{
        //    Debug.LogError("Error: Invalid filename for simGaze data input.");
        //    this.enabled = false;
        //}

        //Debug.Log("Opened SimGaze datafile.");

        //// init the arrays?
        //SimGazeTimes = new List<float>();
        //SimGazeXPos = new List<float>();
        //SimGazeYPos = new List<float>();

        //// read the variable titles first
        //string line = fileReader.ReadLine();
        //string[] words;
        //arrayLength = 0;
        //bool doneInFile = false;
        //while (!doneInFile)
        //{
        //    // loop through the contents of the file, save everything to an array
        //    line = fileReader.ReadLine();
        //    if (line == null)
        //    {
        //        doneInFile = true;
        //        Debug.Log("Finished loading SimGaze data from file");
        //        fileReader.Close();
        //        break;
        //    }
        //    words = line.Split(',');
        //    if (words.Length == 3)
        //    {
        //        SimGazeTimes.Add(float.Parse(words[0]));
        //        SimGazeXPos.Add(float.Parse(words[1]));
        //        SimGazeYPos.Add(float.Parse(words[2]));
        //        arrayLength += 1;
        //    }
        //    else
        //    {
        //        doneInFile = true;
        //        Debug.Log("Finished loading SimGaze data from file");
        //        fileReader.Close();
        //    }
        //}
        //if (!checkState())
        //{
        //    GameObject networkObj = GameObject.FindWithTag("player");
        //    networkObj.GetComponent<NetworkSharedObject>().RpcSendCSV(SimGazeTimes, SimGazeXPos, SimGazeYPos);
        //}
        //GameObject.Find("speed0").GetComponent<Text>().text = speed0;
    }


    void FixedUpdate()
    {
        //Debug.Log("VH partner's z value: " +transform.position.z);
        //Debug.Log("Dummy object's z value: "+ VH[1].transform.position.z);
        targetTransform = target.transform.Find(currentGazePoint);

        // calculate the new scan height
        // CalculateScan(); USE THIS ONLY FOR UP AND DOWN SCANNING BEHAVIOR

        // New Scan behavior - AE
        scanTime += Time.deltaTime;
        if (scanTime >= 0.75f)
        {
            scanTime = 0f;
            poi = Random.Range(0f, 1f);
            if (poi <= 1f)//0.5f)
            {
                // choose the head position
                currentGazePoint = "GazePoint";
            }
            //else if (poi < 0.75f)
            //{
            //    // choose mid pos
            //    currentGazePoint = "GazePoint2";
            //}
            //else
            //{
            //    // choose lower position
            //    currentGazePoint = "GazePoint3";
            //}
        }

        // GUI Timer Control - NN
        if (expTimer) {
            expT += Time.deltaTime;
            timeSlot.text = expT.ToString();

            if (expT>=55) {
                GameObject.Find("guessServer").GetComponent<Toggle>().isOn = true;
            }
            if (expT>=60)
            {
                GameObject.Find("guessServer").GetComponent<Toggle>().isOn = false;
                expT = 0;
                expTimer = false;
            }
        }

        if (!expTimer) {
            expT = 0;
        }

        //Debug.Log("inputPos is: "+ inputPos);
        if (!nmc)
        {
            nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
        }

        //check if zArray is not empty
        if (zArray == null)
        {
            for (int i = 0; i < zArray.Length; i++)
            {
                zArray[i] = VH[i + 1].transform.position.z;
            }
        }

        //raycast hit section
        RaycastHit hit;
        //Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * range, Color.yellow);
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, range)) {
            //Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * range, Color.yellow);
            hitObj = GameObject.Find(hit.collider.name);
            range = Vector3.Distance(transform.position, hitObj.transform.position) - depthValue + depthInit;
        }
        else {

            range = Vector3.Distance(transform.position, target.transform.position) - depthValue + depthInit;
            //Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * range, Color.yellow);
        }

        //----------------------------------------------------------------------------------------------------------------------------------
        // RAY VISUALIZATION
        //----------------------------------------------------------------------------------------------------------------------------------
        if (ray)
        {
            // this part just covers the basics of the line renderer going out from the head of the VH
            lr.positionCount = 2;
            lr.startWidth = 0.01f;
            lr.endWidth = 0.01f;
            Vector3 zOffset = new Vector3(0, 0, -0.5f);
            lr.SetPosition(0, this.gameObject.transform.position + eyeOffset);

            // AE: this asets up the vectors for calculating the gaze position using SimGaze
            SimGazeIndex = GetSimGazeIndex();
            // get the gaze position from the SimGaze Array

            // SimGaze Calculation --------------------------------------------------------------------------
            // gaze1 originally uses plain simGazeXpos and Ypos with no calculations - 
            // -- The new calculation scales down the simGaze viewport coords based on distance to target.
            //    This is desirable as the small distance changes due to eye behavior should be constant 
            //    as depth from the target increases.
            distTargetToAgent = target.transform.position.z - transform.position.z;
            scaleX = ((float)messyArrays.xPos[SimGazeIndex] - 0.5f) / distTargetToAgent;
            //scaleX = (SimGazeXPos[SimGazeIndex] - 0.5f) / distTargetToAgent;
            scaleX += 0.5f;
            scaleY = ((float)messyArrays.yPos[SimGazeIndex] - 0.5f) / distTargetToAgent;
            //scaleY = (SimGazeYPos[SimGazeIndex] - 0.5f) / distTargetToAgent;
            scaleY += 0.5f;
            //gaze1 = Camera.main.ViewportToWorldPoint(new Vector3(SimGazeXPos[SimGazeIndex], 
            //    SimGazeYPos[SimGazeIndex], target.transform.position.z)); // from the data array
            gaze1 = Camera.main.ViewportToWorldPoint(new Vector3(scaleX, scaleY, distTargetToAgent));
            gaze2 = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, distTargetToAgent));
            gazeOffset = new Vector3(gaze1.x - gaze2.x, gaze1.y - gaze2.y, 0);

            ///**************************NEW START*************************************/
            ////defining that range is going to be the distance between the spotter and the target
            //range = Vector3.Distance(transform.position,target.transform.position) - depthValue + depthInit;
            ///**************************NEW END*************************************/
            // ray direction when idle
            if (!follow && !jitter1 && !jitter2 && !jitter3 && !jitter4 && !jitter5)
            {
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            /**************************NEW START*************************************/
            //This section is for the depth error conditions
            if (depthErr1) {
                depthValue = 0.35f;
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            if (depthErr2) {
                depthValue = 0.7f;
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            if (depthErr3) {
                depthValue = -0.35f;
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            if (depthErr4) {
                depthValue = -0.7f;
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }

            /**************************NEW END*************************************/
            //if an object is chosen for the VH to follow with 0 jitter
            // AE: updated to use the SimGaze Data
            if (follow)
            {
                depthValue = 0;
                //Debug.Log("target name" + target.name);
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            //this controls the jitter

            if (jitter1)
            {
                // scan feature affects gaze prior to looking at target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset * 6.25f); // 12.5 represents 1 degree of precision
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //timer += Time.deltaTime;
                //if (timer > GetRandomNumber(timeMin, timeMax)) {
                //    transform.Rotate(GetRandomNumber(-jitterVal1, jitterVal1), GetRandomNumber(jitterArray1[0], jitterArray1[1]), 0, Space.Self);
                //    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //    timer = 0;
                //}
            }
            else if (jitter2)
            {
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                transform.LookAt(scanVec2 + gazeOffset * 12.5f); // 25 represents 2 degrees of precision, new 0.2
                //timer += Time.deltaTime;
                //if (timer > GetRandomNumber(timeMin, timeMax)) {
                //    transform.Rotate(GetRandomNumber(-jitterVal2, jitterVal2), GetRandomNumber(jitterArray2[0], jitterArray2[1]), 0, Space.Self);
                //    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //    timer = 0;
                //}
            }
            else if (jitter3)
            {
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset * 18.75f); //(37.5) 3 degrees of precision, new 0.4
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //timer += Time.deltaTime;
                //if (timer > GetRandomNumber(timeMin, timeMax)) {
                //    transform.Rotate(GetRandomNumber(-jitterVal3, jitterVal3), GetRandomNumber(jitterArray3[0], jitterArray3[1]), 0, Space.Self);
                //    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //    timer = 0;
                //}
            }
            else if (jitter4)
            {
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset * 25f); //(50) 4 degrees of precision, new 0.8
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //timer += Time.deltaTime;
                //if (timer > GetRandomNumber(timeMin, timeMax)) {
                //    transform.Rotate(GetRandomNumber(-jitterVal4, jitterVal4), GetRandomNumber(jitterArray4[0], jitterArray4[1]), 0, Space.Self);
                //    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //    timer = 0;
                //}
            }
            else if (jitter5)
            {
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                transform.LookAt(scanVec2 + gazeOffset * 31.25f); //(62.5) 5 degrees of precision, new 1.6
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //timer += Time.deltaTime;
                //if (timer > GetRandomNumber(timeMin, timeMax)) {
                //    transform.Rotate(GetRandomNumber(-jitterVal5, jitterVal5), GetRandomNumber(jitterArray5[0], jitterArray5[1]), 0, Space.Self);
                //    lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                //    timer = 0;
                //}
            }
            // ------------------------------------------------------------------------------------------------------------------------------
            // ACCURACY CONDITIONS ----------------------------------------------------------------------------------------------------------
            // ------------------------------------------------------------------------------------------------------------------------------
            else if (acc1)
            {
                // this makes a 0.5 degree accuracy shift to the right of the target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x + accuracyOffset, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec2 = Quaternion.Euler(0, 1f, 0) * scanVec2;
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            else if (acc2)
            {
                // this makes a 1 degree accuracy shift to the right of the target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x + accuracyOffset, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec2 = Quaternion.Euler(0, 2f, 0) * scanVec2;
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            else if (acc3)
            {
                // this makes a 1.5 degree accuracy shift to the right of the target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x + accuracyOffset, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec2 = Quaternion.Euler(0, 3f, 0) * scanVec2;
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            else if (acc4)
            {
                // this makes a 2 degree accuracy shift to the right of the target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x + accuracyOffset, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec2 = Quaternion.Euler(0, 4f, 0) * scanVec2;
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }
            else if (acc5)
            {
                // this makes a 2.5 degree accuracy shift to the right of the target
                scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec2 = new Vector3(scanVec1.x + accuracyOffset, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec2 = Quaternion.Euler(0, 5.0f, 0) * scanVec2;
                transform.LookAt(scanVec2 + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.transform.forward);
            }

            // ------------------------------------------------------------------------------------------------------------------------------
            // Latency CONDITIONS ----------------------------------------------------------------------------------------------------------
            // ------------------------------------------------------------------------------------------------------------------------------

            if (latency1)
            {
                //scanVec1 = target.transform.Find(currentGazePoint).transform.position;
                scanVec1 = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt1);
                latencyPosition.Set(scanVec1.x, target.transform.Find(currentGazePoint).transform.position.y, scanVec1.z);
                transform.LookAt(latencyPosition + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            }
            else if (latency2)
            {
                //scanVec1 = target.transform.Find("GazePoint").transform.position;
                //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec1 = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt2);
                latencyPosition.Set(scanVec1.x, target.transform.Find(currentGazePoint).transform.position.y, scanVec1.z);
                transform.LookAt(latencyPosition + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            }
            else if (latency3)
            {
                //scanVec1 = target.transform.Find("GazePoint").transform.position;
                //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec1 = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt3);
                latencyPosition.Set(scanVec1.x, target.transform.Find(currentGazePoint).transform.position.y, scanVec1.z);
                transform.LookAt(latencyPosition + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            }
            else if (latency4)
            {
                //scanVec1 = target.transform.Find("GazePoint").transform.position;
                //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec1 = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt4);
                latencyPosition.Set(scanVec1.x, target.transform.Find(currentGazePoint).transform.position.y, scanVec1.z);
                transform.LookAt(latencyPosition + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            }
            else if (latency5)
            {
                //scanVec1 = target.transform.Find("GazePoint").transform.position;
                //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                scanVec1 = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt5);
                latencyPosition.Set(scanVec1.x, target.transform.Find(currentGazePoint).transform.position.y, scanVec1.z);
                transform.LookAt(latencyPosition + gazeOffset);
                lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
            }

            if (lagNew) {
                if (prob1)
                {
                    probVal = 0.1f;
                }
                else if (prob2)
                {
                    probVal = 0.3f;
                }
                else if (prob3)
                {
                    probVal = 0.5f;
                }
                else if (prob4)
                {
                    probVal = 0.7f;
                }
                else if (prob5)
                {
                    probVal = 0.9f;
                }
                else {
                    isProb = false;
                }
                if (!isProb)
                {
                    //scanVec1 = target.transform.Find("GazePoint").transform.position;
                    //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                    //scanVec2 = new Vector3(0, 0 - heightScanOffset, 0);
                    transform.LookAt(target.transform.Find(currentGazePoint).position + gazeOffset);
                    lr.SetPosition(1, transform.position + range * this.transform.forward);
                    lastPos = transform.position + range * this.transform.forward;
                }
                else
                {
                    //scanVec1 = target.transform.Find("GazePoint").transform.position;
                    //scanVec2 = new Vector3(scanVec1.x, scanVec1.y - heightScanOffset, scanVec1.z);
                    //scanVec2 = new Vector3(0, 0 - heightScanOffset, 0);
                    transform.LookAt(target.transform.Find(currentGazePoint).position + gazeOffset);
                    lr.SetPosition(1, lastPos);
                }
            }

            // ensure cursor stays out of the way
            cursorT.transform.position = new Vector3(0, 0, 0);
            // ensure that highlight is off
            highlighter.SetActive(false);
        }
        //----------------------------------------------------------------------------------------------------------------------------------
        // CURSOR VISUALIZATION
        //----------------------------------------------------------------------------------------------------------------------------------
        else if (cursor)
        {
            // render the cursor at the target
            if (follow)
            {
                transform.LookAt(target.transform);
                cursorT.position = target.transform.position - Vector3.forward.normalized * 0.5f;
            }
            else if (jitter1)
            {
                timer += Time.deltaTime;
                tTimer += Time.deltaTime;
                if (timer > Random.Range(timeMin, timeMax))
                {
                    transform.Rotate(Random.Range(-jitterVal1, jitterVal1), jitterArray1[Random.Range(0, 2)], 0, Space.Self);
                    depth = Vector3.Distance(target.transform.position, transform.position);
                    cursorT.position = new Vector3((transform.position + transform.forward * depth).x, (transform.position + transform.forward * depth).y, target.transform.position.z - zAdjustment);
                    timer = 0;
                }
                if (tTimer > Random.Range(tTimeMin, tTimeMax))
                {
                    ttTimer += Time.deltaTime;
                    transform.LookAt(target.transform);
                    depth = Vector3.Distance(target.transform.position, transform.position);
                    cursorT.position = new Vector3((transform.position + transform.forward * depth).x, (transform.position + transform.forward * depth).y, target.transform.position.z - zAdjustment);
                    //tTimer = 0;
                    if (ttTimer > Random.Range(ttTimeMin, ttTimeMax))
                    {
                        tTimer = 0;
                        ttTimer = 0;
                    }
                }
            }
            else if (jitter2)
            {
                timer += Time.deltaTime;
                tTimer += Time.deltaTime;

                if (timer > Random.Range(timeMin, timeMax))
                {
                    transform.Rotate(Random.Range(-jitterVal2, jitterVal2), jitterArray2[Random.Range(0, 2)], 0, Space.Self);
                    depth = Vector3.Distance(target.transform.position, transform.position);
                    cursorT.position = new Vector3((transform.position + transform.forward * depth).x, (transform.position + transform.forward * depth).y, target.transform.position.z - zAdjustment);
                    timer = 0;
                }
                if (tTimer > Random.Range(tTimeMin, tTimeMax))
                {
                    ttTimer += Time.deltaTime;
                    transform.LookAt(target.transform);
                    depth = Vector3.Distance(target.transform.position, transform.position);
                    cursorT.position = new Vector3((transform.position + transform.forward * depth).x, (transform.position + transform.forward * depth).y, target.transform.position.z - zAdjustment);
                    //tTimer = 0;
                    if (ttTimer > Random.Range(ttTimeMin, ttTimeMax))
                    {
                        tTimer = 0;
                        ttTimer = 0;
                    }
                }
            }
            else if (latency1)
            {
                latencyPosition = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt1);
                transform.LookAt(target.transform);
                cursorT.position = latencyPosition;
                // move the cursor slightly toward the VH partner so we are not overlapping with its model
                latencyPosition.Set(cursorT.position.x, cursorT.position.y, cursorT.position.z - zAdjustment);
                cursorT.position = latencyPosition;
            }
            else if (latency2)
            {
                latencyPosition = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt2);
                transform.LookAt(target.transform);
                cursorT.position = latencyPosition;
                // move the cursor slightly toward the VH partner so we are not overlapping with its model
                latencyPosition.Set(cursorT.position.x, cursorT.position.y, cursorT.position.z - zAdjustment);
                cursorT.position = latencyPosition;
            }
            else if (lag)
            {
                if (!isActive)
                {
                    transform.LookAt(target.transform);
                    //lr.SetPosition(1, transform.position + range * this.transform.forward);
                    cursorT.position = target.transform.position;
                    // move the cursor slightly toward the VH partner so we are not overlapping with its model
                    latencyPosition.Set(cursorT.position.x, cursorT.position.y, cursorT.position.z - zAdjustment); // use latency position as a dummy variable
                    cursorT.position = latencyPosition;
                    lastPos = target.transform.position;// + range * this.transform.forward;
                    //this part switches between sets isActive to true by choosing a random number from a predefined range
                    lagSwitch += Time.deltaTime;
                    if (lagSwitch > Random.Range(lagSwitchMin, lagSwitchMax))
                    {
                        isActive = true;
                    }
                }
                else
                {
                    transform.LookAt(target.transform);
                    //lr.SetPosition(1, lastPos);
                    cursorT.position = lastPos;
                    // move the cursor slightly toward the VH partner so we are not overlapping with its model
                    latencyPosition.Set(cursorT.position.x, cursorT.position.y, cursorT.position.z - zAdjustment); // use latency position as a dummy variable
                    cursorT.position = latencyPosition;
                    lagStay += Time.deltaTime;
                    if (lagStay > Random.Range(lagStayMin, lagStayMax))
                    {
                        lagSwitch = 0;
                        lagStay = 0;
                        isActive = false;

                    }
                }
            }
            else
            {
                cursorT.transform.position = new Vector3(0, 0, 0);
            }



            // ensure that the line renderer is out of the way
            lr.positionCount = 0;
            // ensure that highlight is off
            highlighter.SetActive(false);
        }
        //----------------------------------------------------------------------------------------------------------------------------------
        // SPOTLIGHT VISUALIZATION
        //----------------------------------------------------------------------------------------------------------------------------------
        else if (spotlight)
        {
            // ensure that highlight is on
            highlighter.SetActive(true);

            // here is the code for the highlight display type
            if (follow)
            {
                transform.LookAt(target.transform);
            }
            else if (jitter1)
            {
                timer += Time.deltaTime;
                tTimer += Time.deltaTime;

                if (timer > Random.Range(timeMin, timeMax))
                {
                    transform.Rotate(Random.Range(-jitterVal1, jitterVal1), jitterArray1[Random.Range(0, 2)], 0, Space.Self);
                    //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    timer = 0;
                }
                if (tTimer > Random.Range(tTimeMin, tTimeMax))
                {
                    ttTimer += Time.deltaTime;
                    transform.LookAt(target.transform);
                    //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    //tTimer = 0;
                    if (ttTimer > Random.Range(ttTimeMin, ttTimeMax))
                    {
                        tTimer = 0;
                        ttTimer = 0;
                    }
                }
            }
            else if (jitter2)
            {
                timer += Time.deltaTime;
                tTimer += Time.deltaTime;

                if (timer > Random.Range(timeMin, timeMax))
                {
                    transform.Rotate(Random.Range(-jitterVal2, jitterVal2), jitterArray2[Random.Range(0, 2)], 0, Space.Self);
                    //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    timer = 0;
                }
                if (tTimer > Random.Range(tTimeMin, tTimeMax))
                {
                    ttTimer += Time.deltaTime;
                    transform.LookAt(target.transform);
                    //lr.SetPosition(1, transform.position + range * this.gameObject.transform.forward);
                    //tTimer = 0;
                    if (ttTimer > Random.Range(ttTimeMin, ttTimeMax))
                    {
                        tTimer = 0;
                        ttTimer = 0;
                    }
                }
            }
            else if (latency1)
            {
                latencyPosition = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt1);
                transform.LookAt(latencyPosition);
            }
            else if (latency2)
            {
                latencyPosition = target.GetComponent<Latency>().GetAgentLatencyPosition(latencyAmt2);
                transform.LookAt(latencyPosition);
            }
            else if (lag)
            {
                if (!isActive)
                {
                    transform.LookAt(target.transform.position);// + range * this.transform.forward);
                    //lr.SetPosition(1, transform.position + range * this.transform.forward);
                    lastPos = target.transform.position; // + range * this.transform.forward;
                    //this part switches between sets isActive to true by choosing a random number from a predefined range
                    lagSwitch += Time.deltaTime;
                    if (lagSwitch > Random.Range(lagSwitchMin, lagSwitchMax))
                    {
                        isActive = true;
                    }
                }
                else
                {
                    transform.LookAt(lastPos);
                    //lr.SetPosition(1, lastPos);
                    lagStay += Time.deltaTime;
                    if (lagStay > Random.Range(lagStayMin, lagStayMax))
                    {
                        lagSwitch = 0;
                        lagStay = 0;
                        isActive = false;

                    }
                }
            }

            // ensure that the line renderer is out of the way
            lr.positionCount = 0;
            // ensure cursor stays out of the way
            cursorT.transform.position = new Vector3(0, 0, 0);
        }


    }
  
    public void LateUpdate()
    {
        probRnd = Random.Range(0f,1f);
        //if (probRnd <= probVal && !stayInLag)
        //{
        //    isProb = true;
        //    stayInLag = true;
        //}
        //else if(probRnd> probVal && !stayInLag) {

        //    isProb = false;
        //}

        //if (stayInLag) {
        //    timerCap += Time.deltaTime;
        //    if (timerCap>timeCap) {

        //        timerCap = 0;
        //        stayInLag = false;
        //        isProb = false;
        //    }
        //}
        if (probRnd <= probVal)
        {
            isProb = true;
            stayInLag = true;
        }
        else if (probRnd > probVal)
        {

            isProb = false;
        }
    }

    // AE: This function returns the index to the array for the next values needed,
    // it takes the current time as a parameter and converts this time to the appropriate time
    // in the array
    // While this appears to be a scary while loop, it should only loop a few times (dependant on framerate)
    private int GetSimGazeIndex()
    {
        //Debug.Log("1 simIndex: " + messyArrays.Times[20].ToString());

        float timeOfLastIndex = (float)messyArrays.Times[SimGazeIndex];
        //Debug.Log("2");
        float desiredTime;
        int nextIndex;
        float threshold = 0.034f; // based on the max Time interval in the SimGaze data
        bool stillGreater = true;

        if (SimGazeScanDirection == 0)
            desiredTime = timeOfLastIndex + Time.deltaTime;
        else
            desiredTime = timeOfLastIndex - Time.deltaTime;

        nextIndex = SimGazeIndex;
        while (stillGreater)
        {
            // adjust the next index
            nextIndex = (SimGazeScanDirection == 0) ? (nextIndex + 1) : (nextIndex - 1);
            //Debug.Log(nextIndex.ToString());
            // check if we reached the end of the array, if so reverse scan
            if (nextIndex > arrayLength - 1)
            {
                // preserve time when reaching end
                desiredTime = (float)messyArrays.Times[arrayLength - 1] -
                    Mathf.Abs(desiredTime - (float)messyArrays.Times[arrayLength - 1]);

                //Debug.Log("Switching");
                SimGazeScanDirection = 1;
                nextIndex = arrayLength - 1;
                //Debug.Log("Switched mode from incremental to decremental.");
            }
            else if (nextIndex < 0)
            {
                // preserve time when reaching beginning
                desiredTime = (float)messyArrays.Times[0] + Mathf.Abs(desiredTime - (float)messyArrays.Times[0]);

                //Debug.Log("Switching");
                SimGazeScanDirection = 0;
                nextIndex = 0;
                //Debug.Log("Switched mode from decremental to incremental.");
            }
            else
            {
                // check the difference in times to find the closest element
                stillGreater = (Mathf.Abs(desiredTime - (float)messyArrays.Times[nextIndex]) > threshold) ? true : false;
            }
        }

        // now nextIndex should be set to the index of the array with the needed values
        return nextIndex;
    }

    // scan calculation function
    // this assumes we are by default looking at the VHs head
    private void CalculateScan()
    {
        // calculation is a simple sin function over time
        // the first term sets the midpoint height to around the VHs chest
        heightScanOffset = scaleScan - Mathf.Cos(Time.time) * scaleScan;//1.385f - Mathf.Cos(Time.time) * scaleScan;
    }


    //Networking Bit


    /// <summary>
    /// this section controlls the choosing the target, choosing the dummy object, and sending the info from server to client
    /// </summary>
    /// 

    //this function activates the agent script on all the pacing virtual humans
    public void walkingEanbled()
    {

        for (int i = 0; i < VH.Length; i++)
        {
            VH[i].GetComponent<Agent>().behavior = 1;
            VH[i].GetComponent<Agent>().ResetPacePoints();
        }
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "setWalkingTrue");
        }
    }
    public void setWalkingTrue()
    {
        for (int i = 0; i < VH.Length; i++)
        {
            VH[i].GetComponent<Agent>().behavior = 1;
            VH[i].GetComponent<Agent>().ResetPacePoints();
        }
    }

    //This funtion stops the VHs but they will still be walking in place
    public void walkingStopped()
    {
        expTimer = false;
        for (int i = 0; i < VH.Length; i++)
        {
            VH[i].GetComponent<Agent>().behavior = 0;
        }
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "setWalkingFalse");
        }

    }

    public void setWalkingFalse()
    {
        for (int i = 0; i < VH.Length; i++)
        {
            VH[i].GetComponent<Agent>().behavior = 0;
        }
    }

    //Shuffle and set to initial position
    public void shuffle()
    {
        expTimer = false;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].GetComponent<VHPlacement>().returnZ(zArray[i - 1]);
            VH[i].GetComponent<Agent>().ResetPacePoints();
            VH[i].GetComponent<VHPlacement>().backToStart();
            //VH[i].GetComponent<Agent>().setSpeed();
        }
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            networkObj.GetComponent<NetworkSharedObject>().RpcSendZarray(zArray);
            networkObj.SendMessage("MessageToClient", "setShuffleTrue");
        }
    }

    public void ShuffleZ()
    {
        expTimer = false;
        for (int i = 0; i < zArray.Length; i++)
        {
            ind = i;
            do
            {
                rnd = Random.Range(0, zArray.Length);
            }
            while (rnd == rndTemp);
            if (rnd != rndTemp) {
                shuffleTemp = zArray[rnd];
                zArray[rnd] = zArray[i];
                zArray[rnd] = zArray[i];
                zArray[i] = shuffleTemp;
            }
        }
    }

    public void setShuffleTrue()
    {
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].GetComponent<VHPlacement>().returnZ(zArray[i - 1]);
            VH[i].GetComponent<Agent>().ResetPacePoints();
            VH[i].GetComponent<VHPlacement>().backToStart();
            //VH[i].GetComponent<Agent>().setSpeed();
        }
    }

    // this function is supposed to create the new speed array based on the idea that it chooses an index from the array to start with, then it randomly choose either to go left from that index or right
    // and then chooses the next elemnet of the array based on the set distance. For example if the array is {0,1,2,3,4}, and the set distance is k=2 and the first random index is 0 and the direction is to
    // move to the right, then the resulting array would be: {0,3,1,4,2}
    public void updateSpeed() {
  
       rndDir = Random.Range(0,2);
        if (rndDir == 0)
        {
            startInd = Random.Range(0, speedArr1.Length + 1);
            rndHolder = startInd;
            for (int i = 0; i <speedArrNew.Length; i++) {

                speedArrNew[i] = speedArr1[(startInd % speedArr1.Length)];
                startInd = startInd + k;
            }
            for (int j = 0; j<VH.Length-1; j++) {
                VH[j+1].GetComponent<Agent>().moveSpeed = speedArrNew[j];
            }
        }
        else if (rndDir == 1)
        {
            startInd = Random.Range(0, speedArr2.Length + 1);
            rndHolder = startInd;
            for (int i = 0; i < speedArrNew.Length; i++)
            {
                speedArrNew[i] = speedArr2[(startInd % speedArr2.Length)];
                startInd = startInd + k;
            }
            for (int j = 0; j < VH.Length-1; j++)
            {
                VH[j+1].GetComponent<Agent>().moveSpeed = speedArrNew[j];
            }
        }
        else {
            Debug.Log("there is an error in the assignment of rndDir");
        }
        for (int m = 0; m<speedArrNew.Length; m++) {
            if (speedArrNew[m]!=0) {
                accept++;
            }
        }

        if (accept==9) {
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            //speedNewArray should be computed on the server side

            if (!checkState())
            {
                networkObj.GetComponent<NetworkSharedObject>().RpcSendSpeedVals(rndDir, rndHolder);
                //networkObj.SendMessage("MessageToClient", "updateSpeedClient");
            }
        }

    }
    //speed update function for the client side
    public void updateSpeedClient(int rndDir, int rndHolder) {
        float prevValue = -1;
        startInd = rndHolder;
        if (rndDir == 0)
        {
            for (int i = 0; i < speedArrNew.Length; i++)
            {
                speedArrNew[i] = speedArr1[(startInd % speedArr1.Length)];
                prevValue = speedArr1[(startInd % speedArr1.Length)];
                startInd = startInd + k;
            }
            for (int j = 0; j < VH.Length-1; j++)
            {
                VH[j + 1].GetComponent<Agent>().moveSpeed = speedArrNew[j];
            }
        }
        else if (rndDir == 1)
        {
            for (int i = 0; i < speedArrNew.Length; i++)
            {
                speedArrNew[i] = speedArr2[(startInd % speedArr2.Length)];
                startInd = startInd + k;
            }
            for (int j = 0; j < VH.Length-1; j++)
            {
                VH[j + 1].GetComponent<Agent>().moveSpeed = speedArrNew[j];
            }
        }
    }

    /// <summary>
    /// New choose target functions the same chooseTArget should be added for the rest of the letters from A to F
    /// </summary>
    /// 
    public void chooseTargetA()
    {
        index = findVH(1);
        targetName = target.name;
        GameObject.Find("name").GetComponent<Text>().text = targetName;
        expInt = 1;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            aud[0].Play();
            expTimer = true;
            Debug.Log("server index:" + index);
            networkObj.GetComponent<NetworkSharedObject>().RpcSendVHIndex(index);
        }
    }
    public void chooseTargetB()
    {
        index = findVH(4);
        targetName = target.name;
        GameObject.Find("name").GetComponent<Text>().text = targetName;
        expInt = 1;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            aud[0].Play();
            expTimer = true;
            networkObj.GetComponent<NetworkSharedObject>().RpcSendVHIndex(index);
        }
    }
    public void chooseTargetC()
    {
        index = findVH(7);
        targetName = target.name;
        GameObject.Find("name").GetComponent<Text>().text = targetName;
        expInt = 1;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            aud[0].Play();
            expTimer = true;
            networkObj.GetComponent<NetworkSharedObject>().RpcSendVHIndex(index);
        }
    }

    public int findVH(int num)
    {
        int arrInd = -1;
        for (int i = 1; i < VH.Length; i++)
        {
            if (Mathf.Abs(VH[i].transform.position.z - originalZ[num])<0.1)
            {
                arrInd = i;
                target = VH[arrInd];
                return arrInd;
            }
        }
        return arrInd;
    }

    //This fucntion assigns a random VH as the target everytime a button associated with it is pressed and excludes dummyObject during this assignment
    public void chooseTarget()
    {
        setTargetServer();
        targetName = target.name;
        GameObject.Find("name").GetComponent<Text>().text = targetName;
        expInt = 1;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            aud[0].Play();
            networkObj.GetComponent<NetworkSharedObject>().RpcSendVHIndex(index);
        }
    }

    //This fucntion is called from the the network object
    public void setTargetClient(int index)
    {
        aud[0].Play();
        target = VH[index];
        //Debug.Log("target is set");
        //Debug.Log("client target is: "+target.name);
    }

    public int setTargetServer()
    {
        //index = Random.Range(1, VH.Length);
        //target = VH[index];
        bool repeat = false;

        if (nSelections + 1 >= pastVH.Length)
        {
            Debug.Log("In SetTargetServer(), all agents have been selected, reseting agents...");
            ResetPriorSelections();
            nSelections = 0;
        }
        // loop until we find a new index
        do
        {
            repeat = false;
            // randomly select an agent in the array
            index = Random.Range(1, VH.Length);
            target = VH[index];

            // check if agent has already been selected
            if (pastVH[index] == 1)
                repeat = true;

        } while (repeat);
        // at this point we have a never before selected agent

        pastVH[index] = 1;
        nSelections += 1;
        Debug.Log("Selected Agent number: " + index.ToString());
        aud[0].Play();
        return index;
    }

    // this function resets the selected agents array 
    // it can be used when starting a new trial
    public void ResetPriorSelections()
    {
        for (int i = 0; i < pastVH.Length; i++)
            pastVH[i] = 0;
    }

    //this functions sets the target to the dummy object for the beginning of each trial and/or condition
    public void setDummyServer()
    {
        expTimer = false;
        target = VH[0];
        aud[1].Play();
        expInt = -1;
        targetName = target.name;
        GameObject.Find("name").GetComponent<Text>().text = targetName;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
        {
            networkObj.SendMessage("MessageToClient", "setDummyClient");
        }
    }
    public void setDummyClient()
    {
        target = VH[0];
        aud[1].Play();
        targetName = target.name;
        GameObject.Find("name").GetComponentInChildren<Text>().text = targetName;
    }

    /// <summary>
    /// This section controls the sending the UI toggle values from server to the client
    /// </summary>
    //activate follow
    public void followEnabled()
    {
        if (GameObject.Find("follow").GetComponent<Toggle>().isOn)
        {
            follow = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setFollowTrue");
            }
        }
        else
        {
            follow = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setFollowFalse");
            }
        }
    }

    public void setFollowTrue()
    {
        follow = true;
    }
    public void setFollowFalse()
    {
        follow = false;
    }

    //activate ray
    public void rayEnabled()
    {
        if (GameObject.Find("ray").GetComponent<Toggle>().isOn)
        {
            ray = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setRayTrue");
            }
        }
        else
        {
            ray = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setRayFalse");
            }
        }
    }
    public void setRayTrue()
    {
        ray = true;
    }
    public void setRayFalse()
    {
        ray = false;
    }

    //activate cursor
    public void cursorEnabled()
    {
        if (GameObject.Find("cursor").GetComponent<Toggle>().isOn)
        {
            cursor = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setCursorTrue");
            }
        }
        else
        {
            cursor = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setCursorFalse");
            }
        }
    }

    public void setCursorTrue()
    {
        cursor = true;
    }

    public void setCursorFalse()
    {
        cursor = false;
    }

    //activate spotlight
    public void spotlightEnabled()
    {
        if (GameObject.Find("spotlight").GetComponent<Toggle>().isOn)
        {
            spotlight = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setSpotlightTrue");
            }
        }
        else
        {
            spotlight = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setSpotlightFalse");
            }
        }
    }
    public void setSpotlightTrue()
    {
        spotlight = true;
    }
    public void setSpotlightFalse()
    {
        spotlight = false;
    }
    //activate jitter 1
    public void jitter1Enabled()
    {
        if (GameObject.Find("jitter1").GetComponent<Toggle>().isOn)
        {
            jitter1 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter1True");
            }
        }
        else
        {
            jitter1 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter1False");
            }
        }
    }

    public void setJitter1True()
    {
        jitter1 = true;
    }
    public void setJitter1False()
    {
        jitter1 = false;
    }
    //activate jitter 2
    public void jitter2Enabled()
    {
        if (GameObject.Find("jitter2").GetComponent<Toggle>().isOn)
        {
            jitter2 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter2True");
            }
        }
        else
        {
            jitter2 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter2False");
            }
        }
    }
    public void setJitter2True()
    {
        jitter2 = true;
    }
    public void setJitter2False()
    {
        jitter2 = false;
    }
    //activate jitter 3
    public void jitter3Enabled()
    {
        if (GameObject.Find("jitter3").GetComponent<Toggle>().isOn)
        {
            jitter3 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter3True");
            }
        }
        else
        {
            jitter3 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter3False");
            }
        }
    }
    public void setJitter3True()
    {
        jitter3 = true;
    }
    public void setJitter3False()
    {
        jitter3 = false;
    }

    //activate jitter 4
    public void jitter4Enabled()
    {
        if (GameObject.Find("jitter4").GetComponent<Toggle>().isOn)
        {
            jitter4 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter4True");
            }
        }
        else
        {
            jitter4 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter4False");
            }
        }
    }
    public void setJitter4True()
    {
        jitter4 = true;
    }
    public void setJitter4False()
    {
        jitter4 = false;
    }

    //activate jitter 5
    public void jitter5Enabled()
    {
        if (GameObject.Find("jitter5").GetComponent<Toggle>().isOn)
        {
            jitter5 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter5True");
            }
        }
        else
        {
            jitter5 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitter5False");
            }
        }
    }
    public void setJitter5True()
    {
        jitter5 = true;
    }
    public void setJitter5False()
    {
        jitter5 = false;
    }

    //activate latency1
    public void latency1Enabled()
    {
        if (GameObject.Find("latency1").GetComponent<Toggle>().isOn)
        {
            latency1 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency1True");
            }
        }
        else
        {
            latency1 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency1False");
            }
        }
    }
    public void setLatency1True()
    {
        latency1 = true;
    }
    public void setLatency1False()
    {
        latency1 = false;
    }

    //activate latency 2
    public void latency2Enabled()
    {
        if (GameObject.Find("latency2").GetComponent<Toggle>().isOn)
        {
            latency2 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency2True");
            }
        }
        else
        {
            latency2 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency2False");
            }
        }
    }
    public void setLatency2True()
    {
        latency2 = true;
    }
    public void setLatency2False()
    {
        latency2 = false;
    }
    //activate latency3
    public void latency3Enabled()
    {
        if (GameObject.Find("latency3").GetComponent<Toggle>().isOn)
        {
            latency3 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency3True");
            }
        }
        else
        {
            latency3 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency3False");
            }
        }
    }
    public void setLatency3True()
    {
        latency3 = true;
    }
    public void setLatency3False()
    {
        latency3 = false;
    }
    //activate latency 3
    public void latency4Enabled()
    {
        if (GameObject.Find("latency4").GetComponent<Toggle>().isOn)
        {
            latency4 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency4True");
            }
        }
        else
        {
            latency4 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency4False");
            }
        }
    }
    public void setLatency4True()
    {
        latency4 = true;
    }
    public void setLatency4False()
    {
        latency4 = false;
    }
    //activate latency5
    public void latency5Enabled()
    {
        if (GameObject.Find("latency5").GetComponent<Toggle>().isOn)
        {
            latency5 = true;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency5True");
            }
        }
        else
        {
            latency5 = false;
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatency5False");
            }
        }
    }
    public void setLatency5True()
    {
        latency5 = true;
    }
    public void setLatency5False()
    {
        latency5 = false;
    }


    //checking for server vs client
    public bool checkState()
    {
        isClient = nmc.isClient;
        return isClient;
    }

    /// <summary>
    /// this section focuses on the setting the anchor and placing te virtual humans to that position
    /// this section covers 3 functionalities in the UI, either we want to manually change the position of either anchor or the VirtualHumanObject,
    /// set or remove the anchor, or after placing the anchor in the ideal position we would set the transform of the VirtualHumanObject to the 
    /// transform of the anchor.
    /// </summary>



    //public int readString(InputField val) {
    //    value = val.text;
    //    return parseVal(value);
    //}
    //public int parseVal(string val) {
    //    int inputPos;
    //    inputPos = int.Parse(val);
    //    return inputPos;
    //}
/************************ The Anchor/Placement part**************************
 * *************************************************************************/
  
        //This fuction reads the values from the position and rotation text inputs
    public void changeValue(InputField IF)
    {
        inputPos = int.Parse(IF.text);
    }

//This is attached to the X button under the Position group in the GUI to change the position of an object on the x axis using the changeValue()
// to read the value and changePos() function to move the object
    public void ChangePosX()
    {

        if (posText.text != "")
        {
            changeValue(posText);
            posVector = new Vector3(inputPos / 1000f, 0, 0);
            Debug.Log(posVector);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    //This is attached to the Y button under the Position group in the GUI to change the position of an object on the y axis using the changeValue()
    // to read the value and changePos() function to move the object
    public void ChangePosY()
    {

        if (posText.text != "")
        {
            changeValue(posText);
            posVector = new Vector3(0, inputPos / 1000f, 0);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    //This is attached to the Z button under the Position group in the GUI to change the position of an object on the z axis using the changeValue()
    // to read the value and changePos() function to move the object
    public void ChangePosZ()
    {

        if (posText.text != "")
        {
            changeValue(posText);
            posVector = new Vector3(0, 0, inputPos / 1000f);
            changePos(posVector);

        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    // this function is called internally and does the changing of the position of a chosen object on both server and client side 
    public void changePos(Vector3 vect)
    {
        vect = posVector;
        if (GameObject.Find("VHs").GetComponent<Toggle>().isOn)
        {
            VHParent.transform.Translate(vect);
            if (!checkState())
            {
                GameObject networkObj = GameObject.FindGameObjectWithTag("player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangePos(posVector);
            }
        }
        if (GameObject.Find("Anchor").GetComponent<Toggle>().isOn)
        {
            anchorObj.transform.Translate(vect);
            if (!checkState())
            {
                GameObject networkObj = GameObject.FindGameObjectWithTag("player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangePosAnchor(posVector);
            }
        }
    }
    //This is attached to the X button under the Rotation group in the GUI to change the rotation of an object on the x axis using the changeValue()
    // to read the value and changeRot() function to move the object
    public void ChangeRotX()
    {

        if (rotText.text != "")
        {
            changeValue(rotText);
            rotVector = new Vector3(inputPos, 0, 0);
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    //This is attached to the Y button under the Rotation group in the GUI to change the rotation of an object on the y axis using the changeValue()
    // to read the value and changeRot() function to move the object
    public void ChangeRotY()
    {

        if (rotText.text != "")
        {
            changeValue(rotText);
            rotVector = new Vector3(0, inputPos, 0);
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    //This is attached to the Z button under the Rotation group in the GUI to change the rotation of an object on the z axis using the changeValue()
    // to read the value and changeRot() function to move the object
    public void ChangeRotZ()
    {

        if (rotText.text != "")
        {
            changeValue(rotText);
            rotVector = new Vector3(0, 0, inputPos);
            changeRot(rotVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }
    // this function is called internally and does the changing of the rotation of a chosen object on both server and client side 
    public void changeRot(Vector3 vect)
    {
        vect = rotVector;
        if (GameObject.Find("VHs").GetComponent<Toggle>().isOn)
        {
            VHParent.transform.Rotate(vect);
            if (!checkState())
            {
                GameObject networkObj = GameObject.FindGameObjectWithTag("player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangeRot(rotVector);
            }
        }
        if (GameObject.Find("Anchor Object").GetComponent<Toggle>().isOn)
        {
            anchorObj.transform.Rotate(vect);
            if (!checkState())
            {
                GameObject networkObj = GameObject.FindGameObjectWithTag("player");
                networkObj.GetComponent<NetworkSharedObject>().RpcChangeRotAnchor(rotVector);
            }
        }
    }

// Since the anchor code is technically only compiled on the client side, server sends the message to the client to save the transform of the anchor, this function is linked to the Set button
    public void addAnchor()
    {

        if (!checkState())
        {
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            networkObj.GetComponent<NetworkSharedObject>().RpcAddAnchor();
        }
    }
    // Server sends the message to the client to remove the saved transform of the anchor, this function is linked to the Set button
    public void deleteAnchor()
    {

        if (!checkState())
        {
            GameObject networkObj = GameObject.FindGameObjectWithTag("player");
            networkObj.GetComponent<NetworkSharedObject>().RpcRemoveAnchor();
        }
    }

    //In this code the anchor is not the same object as our target game object that's why this function is attached to the Set to Anchor button to set the transfrom of the target object to the transform of the anchor
    //this function happens on the server side and tells the clied to run the next function setToAnchor() (which is technically the same) on the client side
    public void setToAnchorEnabled()
    {
        VHParent.transform.position = anchorObj.transform.position;
        VHParent.transform.rotation = anchorObj.transform.rotation;
        GameObject networkObj = GameObject.FindGameObjectWithTag("player");
        if (!checkState())
            networkObj.SendMessage("MessageToClient", "setToAnchor");

    }
    //This is the similar to above but only runs on the client
    public void setToAnchor()
    {
        VHParent.transform.position = anchorObj.transform.position;
        VHParent.transform.rotation = anchorObj.transform.rotation;
        for (int i = 0; i < zArray.Length; i++)
        {
            zArray[i] = VH[i + 1].transform.position.z;
            VH[i].GetComponent<VHPlacement>().returnZ(zArray[i]);
        }
    }
    public float GetRandomNumber(float min, float max)
    {

        return RandomFromDistribution.RandomRangeNormalDistribution(min, max, conf_level);
    }

    ///*************************************
    ///activating the text in the questions on the client side
    ///*************************************
    ///Q1
    public void activateQ1()
    {
        if (GameObject.Find("q1server").GetComponent<Toggle>().isOn)
        {
            //Debug.Log("Found q1 server");
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ1True");
                //Debug.Log("sent msg to client");
            }
        }
        else
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ1False");
            }
        }
    }

    public void setQ1True()
    {
        GameObject.Find("q1client").GetComponent<Text>().enabled = true;
        for (int i = 1; i < VH.Length; i++)
        {
                VH[i].SetActive(false);
        }
    }
    public void setQ1False()
    {
        GameObject.Find("q1client").GetComponent<Text>().enabled = false;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(true);
        }
    }
    //Q2
    public void activateQ2()
    {
        if (GameObject.Find("q2server").GetComponent<Toggle>().isOn)
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ2True");
            }
        }
        else
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ2False");
            }
        }
    }

    public void setQ2True()
    {
        GameObject.Find("q2client").GetComponent<Text>().enabled = true;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(false);
        }
    }
    public void setQ2False()
    {
        GameObject.Find("q2client").GetComponent<Text>().enabled = false;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(true);
        }
    }
    //Q3
    public void activateQ3()
    {
        if (GameObject.Find("q3server").GetComponent<Toggle>().isOn)
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ3True");
            }
        }
        else
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ3False");
            }
        }
    }

    public void setQ3True()
    {
        GameObject.Find("q3client").GetComponent<Text>().enabled = true;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(false);
        }
    }
    public void setQ3False()
    {
        GameObject.Find("q3client").GetComponent<Text>().enabled = false;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(true);
        }
    }
    //Q4
    public void activateQ4()
    {
        if (GameObject.Find("q4server").GetComponent<Toggle>().isOn)
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ4True");
            }
        }
        else
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setQ4False");
            }
        }
    }

    public void setQ4True()
    {
        GameObject.Find("q4client").GetComponent<Text>().enabled = true;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(false);
        }
    }
    public void setQ4False()
    {
        GameObject.Find("q4client").GetComponent<Text>().enabled = false;
        for (int i = 1; i < VH.Length; i++)
        {
            VH[i].SetActive(true);
        }
    }
    //Final Guess
    public void finalGuess() {
        if (GameObject.Find("guessServer").GetComponent<Toggle>().isOn == true)
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setGuessTrue");
            }
        }
        else
        {
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setGuessFalse");
            }

        }
    }
    public void setGuessTrue()
    {
        //GameObject.Find("guessClient").GetComponent<Text>().enabled = true;
        GameObject.Find("redPanel").GetComponent<Image>().enabled = true;
        //for (int i = 1; i < VH.Length; i++)
        //{
        //    VH[i].SetActive(false);
        //}
    }
    public void setGuessFalse() {
        //GameObject.Find("guessClient").GetComponent<Text>().enabled = false;
        GameObject.Find("redPanel").GetComponent<Image>().enabled = false;
        //for (int i = 1; i < VH.Length; i++)
        //{
        //    VH[i].SetActive(true);
        //}
    }
    //***************************************************************
    ///fucntion calls for the new version of lag
    ///**************************************************************
    ///
    //lag 1
    public void lag1Enabled() {

        if (GameObject.Find("lag1").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            prob1 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag1True");
            }
        }
        else {
            lagNew = false;
            prob1 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag1False");
            }
        }

    }
    public void setLag1True() {
        lagNew = true;
        prob1 = true;
    }
    public void setLag1False() {
        lagNew = false;
        prob1 = false;
    }
    //lag2
    public void lag2Enabled()
    {

        if (GameObject.Find("lag2").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            prob2 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag2True");
            }
        }
        else
        {
           // lagNew = false;
            prob2 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag2False");
            }
        }

    }
    public void setLag2True()
    {
        lagNew = true;
        prob2 = true;
    }
    public void setLag2False()
    {
        //lagNew = false;
        prob2 = false;
    }

    //lag3
    public void lag3Enabled()
    {

        if (GameObject.Find("lag3").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            prob3 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag3True");
            }
        }
        else
        {
            //lagNew = false;
            prob3 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag3False");
            }
        }

    }
    public void setLag3True()
    {
        lagNew = true;
        prob3 = true;
    }
    public void setLag3False()
    {
        //lagNew = false;
        prob3 = false;
    }

    //lag 4
    public void lag4Enabled()
    {

        if (GameObject.Find("lag4").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            prob4 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag4True");
            }
        }
        else
        {
            //lagNew = false;
            prob4 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag4False");
            }
        }

    }
    public void setLag4True()
    {
        lagNew = true;
        prob4 = true;
    }
    public void setLag4False()
    {
        //lagNew = false;
        prob4 = false;
    }
    //lag 5
    public void lag5Enabled()
    {

        if (GameObject.Find("lag5").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            prob5 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag5True");
            }
        }
        else
        {
            lagNew = false;
            prob5 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLag5False");
            }
        }

    }
    public void setLag5True()
    {
        lagNew = true;
        prob5 = true;
    }
    public void setLag5False()
    {
        //lagNew = false;
        prob5 = false;
    }
    //***************************************************************
    ///fucntion calls for accuracy
    ///**************************************************************
    ///
    //acc 1
    public void acc1Enabled()
    {

        if (GameObject.Find("accuracy1").GetComponent<Toggle>().isOn == true)
        {
            acc1 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc1True");
            }
        }
        else
        {
            acc1 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc1False");
            }
        }

    }
    public void setAcc1True()
    {
        acc1 = true;
    }
    public void setAcc1False()
    {
        acc1 = false;
    }
    //acc2
    public void acc2Enabled()
    {

        if (GameObject.Find("accuracy2").GetComponent<Toggle>().isOn == true)
        {
            acc2 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc2True");
            }
        }
        else
        {
            acc2 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc2False");
            }
        }

    }
    public void setAcc2True()
    {
        acc2 = true;
    }
    public void setAcc2False()
    {
        acc2 = false;
    }
    //acc3
    public void acc3Enabled()
    {

        if (GameObject.Find("accuracy3").GetComponent<Toggle>().isOn == true)
        {
            acc3 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc3True");
            }
        }
        else
        {
            acc3 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc3False");
            }
        }

    }
    public void setAcc3True()
    {
        acc3 = true;
    }
    public void setAcc3False()
    {
        acc3 = false;
    }
    //acc4
    public void acc4Enabled()
    {

        if (GameObject.Find("accuracy4").GetComponent<Toggle>().isOn == true)
        {
            acc4 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc4True");
            }
        }
        else
        {
            acc4 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc4False");
            }
        }

    }
    public void setAcc4True()
    {
        acc4 = true;
    }
    public void setAcc4False()
    {
        acc4 = false;
    }
    //acc5
    public void acc5Enabled()
    {
        if (GameObject.Find("accuracy5").GetComponent<Toggle>().isOn == true)
        {
            acc5 = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc5True");
            }
        }
        else
        {
            acc5 = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAcc5False");
            }
        }
    }
    public void setAcc5True()
    {
        acc5 = true;
    }
    public void setAcc5False()
    {
        acc5 = false;
    }

    //Mangaing error modes

        //Jitter error
    public void errorJitter()
    {
        if (GameObject.Find("jitterMode").GetComponent<Toggle>().isOn == true)
        {
            jitter = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitterModeTrue");
            }
        }
        else
        {
            jitter = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setJitterModeFalse");
            }
        }
    }
    public void setJitterModeTrue()
    {
        jitter = true;
    }
    public void setJitterModeFalse()
    {
        jitter = false;
    }

    //acc error
    public void errorAcc()
    {
        if (GameObject.Find("accMode").GetComponent<Toggle>().isOn == true)
        {
            acc = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAccModeTrue");
            }
        }
        else
        {
            acc = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setAccModeFalse");
            }
        }
    }
    public void setAccModeTrue()
    {
        acc = true;
    }
    public void setAccModeFalse()
    {
        acc = false;
    }
    //error latency

    public void errorLatency()
    {
        if (GameObject.Find("latencyMode").GetComponent<Toggle>().isOn == true)
        {
            latency = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatencyModeTrue");
            }
        }
        else
        {
            latency = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLatencyModeFalse");
            }
        }
    }
    public void setLatencyModeTrue()
    {
        latency = true;
    }
    public void setLatencyModeFalse()
    {
        latency = false;
    }
    //lag
    public void errorLag()
    {
        if (GameObject.Find("lagMode").GetComponent<Toggle>().isOn == true)
        {
            lagNew = true;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLagModeTrue");
            }
        }
        else
        {
            lagNew = false;
            GameObject networkObj = GameObject.FindWithTag("player");
            if (!checkState())
            {
                networkObj.SendMessage("MessageToClient", "setLagModeFalse");
            }
        }
    }
    public void setLagModeTrue()
    {
        lagNew = true;
    }
    public void setLagModeFalse()
    {
        lagNew = false;
    }
    /////////////////New Error Type Network Calls
   
    public void zErr1() {
        if (GameObject.Find("ray").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus1").GetComponent<Toggle>().isOn == true) {
                depthErr1 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1True");
                }
            }
            else {
                depthErr1 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1False");
                }
            }
        }
        if (GameObject.Find("cursor").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus1").GetComponent<Toggle>().isOn == true) {
                depthErr1 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1True");
                }
            }
            else {
                depthErr1 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1False");
                }
            }
        }
        if (GameObject.Find("spotlight").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus1").GetComponent<Toggle>().isOn == true) {
                depthErr1 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1True");
                }
            }
            else {
                depthErr1 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr1False");
                }
            }
        }
    }
    public void setZErr1True() {
        depthErr1 = true;
        prob1 = true;
    }
    public void setZErr1False() {
        depthErr1 = false;
        prob1 = false;
    }

    public void zErr2() {
        if (GameObject.Find("ray").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus2").GetComponent<Toggle>().isOn == true) {
                depthErr2 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2True");
                }
            }
            else {
                depthErr2 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2False");
                }
            }
        }
        if (GameObject.Find("cursor").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus2").GetComponent<Toggle>().isOn == true) {
                depthErr2 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2True");
                }
            }
            else {
                depthErr2 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2False");
                }
            }
        }
        if (GameObject.Find("spotlight").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zPlus2").GetComponent<Toggle>().isOn == true) {
                depthErr2 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2True");
                }
            }
            else {
                depthErr2 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr2False");
                }
            }
        }
    }
    public void setZErr2True() {
        depthErr2 = true;
        prob1 = true;
    }
    public void setZErr2False() {
        depthErr2 = false;
        prob1 = false;
    }
    public void zErr3() {
        if (GameObject.Find("ray").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus1").GetComponent<Toggle>().isOn == true) {
                depthErr3 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3True");
                }
            }
            else {
                depthErr3 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3False");
                }
            }
        }
        if (GameObject.Find("cursor").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus1").GetComponent<Toggle>().isOn == true) {
                depthErr3 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3True");
                }
            }
            else {
                depthErr3 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3False");
                }
            }
        }
        if (GameObject.Find("spotlight").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus1").GetComponent<Toggle>().isOn == true) {
                depthErr3 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3True");
                }
            }
            else {
                depthErr3 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr3False");
                }
            }
        }
    }
    public void setZErr3True() {
        depthErr3 = true;
        prob1 = true;
    }
    public void setZErr3False() {
        depthErr3 = false;
        prob1 = false;
    }
    public void zErr4() {
        if (GameObject.Find("ray").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus2").GetComponent<Toggle>().isOn == true) {
                depthErr4 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4True");
                }
            }
            else {
                depthErr4 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4False");
                }
            }
        }
        if (GameObject.Find("cursor").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus2").GetComponent<Toggle>().isOn == true) {
                depthErr4 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4True");
                }
            }
            else {
                depthErr4 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4False");
                }
            }
        }
        if (GameObject.Find("spotlight").GetComponent<Toggle>().isOn == true) {
            if (GameObject.Find("zMinus2").GetComponent<Toggle>().isOn == true) {
                depthErr4 = true;
                prob1 = true;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4True");
                }
            }
            else {
                depthErr4 = false;
                prob1 = false;
                GameObject networkObj = GameObject.FindWithTag("player");
                if (!checkState()) {
                    networkObj.SendMessage("MessageToClient", "setZErr4False");
                }
            }
        }
    }
    public void setZErr4True() {
        depthErr4 = true;
        prob1 = true;
    }
    public void setZErr4False() {
        depthErr4 = false;
        prob1 = false;
    }

}
