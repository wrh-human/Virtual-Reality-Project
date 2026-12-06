using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FillCtrl : MonoBehaviour {
	public Image GetRing; //获取填充环
    private RayCtrl Rc;  //声明全局唯一射线代码，也可以public  这需要拖动

    //获取对应的  文字提示  用以开启，获取唯一 按钮组 用以关闭
    public GameObject MateTip, ButtonGroup;
    // Use this for initialization
    void Start () {

        //代码获取RayCtrl代码组件，用以得到里面的 碰撞标签信息
        //也可以将RayCtrl代码声明为公开的静态实例
        //声明为实例后可通过实例调用  RayCtrl.intance.HitName
        Rc = GameObject.Find("PvrController1").GetComponent<RayCtrl>();
        
        ButtonGroup = GameObject.Find("按钮组");

    }
	
	// Update is called once per frame
	void Update () {
        //实时判断是否是击中自己
        if (Rc.HitName == transform.name)
        {
            GetRing.fillAmount += Time.deltaTime * 0.3f;
        }
        else
        {
            
            GetRing.fillAmount = 0;
        }

        //如果环填空满，打开对应文字说明，关闭按钮组
        if(GetRing.fillAmount == 1)
        {
            GetRing.fillAmount = 0;
            MateTip.SetActive(true);
            ButtonGroup.SetActive(false);
        }
	}
}
