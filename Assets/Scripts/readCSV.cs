using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class readCSV : MonoBehaviour {

    private TextAsset jitterData;
    public float[] offsetx;
    public float[] offsety;



   
    private void Awake() {
        
    }
    void Start () {
        TextAsset jitterData = Resources.Load<TextAsset>("error2.5");
        string [] data = jitterData.text.Split(new char [] {'\n'});

        for (int i = 0; i < data.Length -1; i++) {
            string[] row = data[i].Split(new char[] {','});
            //Debug.Log(row[0]);
            offsetx[i] =  float.Parse(row[0]);
            offsety[i] = float.Parse(row[1]);
        }
	}
	
	void Update () {
		
    
	}
}
