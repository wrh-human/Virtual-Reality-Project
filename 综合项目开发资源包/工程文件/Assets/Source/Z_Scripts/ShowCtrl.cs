using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCtrl : MonoBehaviour {
	public GameObject CloseGameObject, ButtonGroup;
	public GameObject  ChuanTi;
	private Transform OriPosition, GoalPosition, PicoSDK;

	private bool isMove,isBack;

	void Start()
    {
		
		OriPosition = GameObject.Find("原始位置").GetComponent<Transform>();
		GoalPosition = GameObject.Find("郑和位置").GetComponent<Transform>();
		PicoSDK= GameObject.Find("Pvr_UnitySDK").GetComponent<Transform>();
	}
	// Use this for initialization
	void OnEnable () {
        if (gameObject.name == "龙骨交互")
        {
			ChuanTi.SetActive(false);		
        }
		if (gameObject.name == "郑和交互")
		{
			GetComponent<Animator>().enabled = false;
			isMove = true;
		}
	}

	void OnDisable()
	{
		if (gameObject.name == "龙骨交互")
		{
			ChuanTi.SetActive(true);
			
		}
	}
	// Update is called once per frame
	void Update () {
        if (isMove)
        {
			PicoSDK.position = Vector3.MoveTowards(PicoSDK.position, GoalPosition.position, Time.deltaTime * 3);
            if (Vector3.Distance(PicoSDK.position, GoalPosition.position) < 0.1f)
            {
				GetComponent<Animator>().enabled = true;
				isMove = false;
            }
		}
        if (isBack)
        {
			PicoSDK.position = Vector3.MoveTowards(PicoSDK.position, OriPosition.position, Time.deltaTime * 3);
			if (Vector3.Distance(PicoSDK.position, OriPosition.position) < 0.1f)
			{
				isBack = false;
				ButtonGroup.SetActive(true);
				CloseGameObject.SetActive(false);
			}
		}
	}
	public void LongGuShow()
    {

    }
	public void CloseAndOpen()
    {
		if (gameObject.name != "郑和交互")
		{
			ButtonGroup.SetActive(true);
			CloseGameObject.SetActive(false);
		}
        else
        {
			isBack = true;
        }
		

	}
}
