using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test_Manager : MonoBehaviour {
    public GameObject Button_start;
    public Test_type GetText;

	// Use this for initialization
	void Start () {
        Button_start.SetActive(false);
        GetText.isGet = true;
	}
	
	// Update is called once per frame
	void Update () {
        if (GetText.isFinished)
        {
            GetText.isFinished = false;
            Button_start.SetActive(true);
        }
	}
}
