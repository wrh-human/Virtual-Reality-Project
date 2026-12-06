using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCtrl : MonoBehaviour {
	public GameObject CloseGameObject, ButtonGroup;
	public GameObject  ChuanTi;

	//郑和按钮 所需要的三个位置，初始位置+目标位置+设备位置
	private Transform OriPosition, GoalPosition, PicoSDK;

	//郑和按钮  移动所需要的控制变量  isMove向目标位置移动，isBack回到初始位置
	private bool isMove,isBack;

	void Start()
    {
		//代码获取相关实例
		OriPosition = GameObject.Find("原始位置").GetComponent<Transform>();
		GoalPosition = GameObject.Find("郑和位置").GetComponent<Transform>();
		PicoSDK= GameObject.Find("Pvr_UnitySDK").GetComponent<Transform>();
	}
	
	// Use this for initialization
	void OnEnable () {  //自带的生命周期方法，当 游戏物体激活 且 代码可用 的时候 自动调用
        if (gameObject.name == "龙骨交互")
        {
			ChuanTi.SetActive(false);		
        }

		if (gameObject.name == "郑和交互") //判断是否是  郑和按钮
		{
			//关闭动画，项目中所涉及的动画都是当游戏物体开启时自动执行，没有涉及到代码控制
			//不关闭动画组件，文字动画会和移动同步执行  
			GetComponent<Animator>().enabled = false; 
			//开启移动
			isMove = true;
		}
	}

	void OnDisable()//自带的生命周期方法，当游戏物体关闭 或 代码不可用 的时候 自动调用
	{
		if (gameObject.name == "龙骨交互")
		{
			ChuanTi.SetActive(true);
			
		}
	}
	// Update is called once per frame
	void Update () {
		//判断是否进行  朝目标位置  移动
        if (isMove)
        {
			//移动方法
			PicoSDK.position = Vector3.MoveTowards(PicoSDK.position, GoalPosition.position, Time.deltaTime * 3);
			//判断两个位置间距离
            if (Vector3.Distance(PicoSDK.position, GoalPosition.position) < 0.1f)//为真，代表着移动的差不多了，可以停了
            {
				//开启动画，也就是展示说明文字
				GetComponent<Animator>().enabled = true;
				//关闭移动
				isMove = false;
            }
		}

		//开始返回
        if (isBack)
        {
			//移动方法
			PicoSDK.position = Vector3.MoveTowards(PicoSDK.position, OriPosition.position, Time.deltaTime * 3);
			//判断两个位置间距离
			if (Vector3.Distance(PicoSDK.position, OriPosition.position) < 0.1f)
			{
				isBack = false;  //间距合适，停止移动
				ButtonGroup.SetActive(true);  //开启按钮组 
				CloseGameObject.SetActive(false); //关闭对应的说明文字游戏物体
			}
		}
	}
	public void LongGuShow()
    {

    }

	//每个动画的最后一帧都会执行这个方法
	//动画第二部分，关闭两个带有文字组件的游戏物体

	/// <summary>
	/// 同时，依次平推消失对话框，当全部消失结束后，我在上面添加了一个  事件event
	/// 事件绑定的也就是声明类型为  public 的CloseAndOpen方法
	/// 动画的最后一帧会执行此方法中的代码
	/// 
	/// </summary>
	public void CloseAndOpen()
    {
		if (gameObject.name != "郑和交互")
		{
			ButtonGroup.SetActive(true);
			CloseGameObject.SetActive(false);
		}
        else
        {
			//此时动画执行结束，也就是文本说明文字全部消失结束
			//此时打开isBack 开始返回设备初始位置
			isBack = true;
        }
		

	}
}
