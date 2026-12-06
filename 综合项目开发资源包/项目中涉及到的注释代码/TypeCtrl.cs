using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TypeCtrl : MonoBehaviour {

	public  Text[] GetText;
	public string GetString;
	
	public Animator GetAnimator;

	// Use this for initialization

	//正如刚刚演示中所示，动画分为两个部分，两部分中间通过  Trigger  “Next”控制流程
	//第一个动画作用： 平拉显示出对话框，并在最后开启  两个带有文字组件的游戏物体

	void OnEnable() {  //而文字组件上挂载着此代码，当物体已开启，就会执行此方法中的代码
       
		//初始化文本框内容
		for (int i = 0; i < GetText.Length; i++)
        {
			GetText[i].text = "";

		}
		//运行协程方法
		StartCoroutine(Typing());
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	
	
	IEnumerator Typing()
    {
		//此时还停留着动画的第一部分
		for (int i = 0; i < GetText.Length; i++)
		{
			GetText[i].text = "";

		}
		for (int i = 0; i < GetString.Length; i++)
        {
			GetText[0].text += GetString[i];
			yield return new WaitForSeconds(0.02f);
		}
		yield return new WaitForSeconds(0.3f);
		for (int i = 0; i < GetString.Length; i++)
		{
			GetText[1].text += GetString[i];
			yield return new WaitForSeconds(0.02f);
		}
		yield return new WaitForSeconds(0.3f);
		//直到这边，说明文字全部显示完毕之后，打开Next进行下一个部分
		GetAnimator.SetTrigger("Next");
		//此时动画第一部分结束
	}
}
