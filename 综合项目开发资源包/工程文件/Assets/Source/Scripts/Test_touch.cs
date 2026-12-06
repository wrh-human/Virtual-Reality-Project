using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pvr_UnitySDKAPI;
using UnityEngine.UI;

public class Test_touch : MonoBehaviour {
    [Header("放入Pico设备SDK中的Head游戏物体")]
    public Transform CameraObj;  
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {

        Vector2 touchposition = Controller.UPvr_GetAxis2D(1);

        if (touchposition.x != touchposition.y)
        {

            if (Mathf.Abs(touchposition.x) > Mathf.Abs(touchposition.y))
            {
                if (touchposition.x > 0)
                {
                    transform.Translate(CameraObj.right * Time.deltaTime * 3);
                }
                else
                {
                    transform.Translate(-CameraObj.right * Time.deltaTime * 3);
                }
            }
            else
            {
                if (touchposition.y > 0)
                {
                    transform.Translate(CameraObj.forward * Time.deltaTime * 3);
                }
                else
                {
                    transform.Translate(-CameraObj.forward * Time.deltaTime * 3);
                }

            }
        }


    }
}
