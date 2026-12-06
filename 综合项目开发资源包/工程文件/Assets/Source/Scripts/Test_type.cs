using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Test_type : MonoBehaviour {
    [Header("文本组件-代码赋值")]
    public Text GetText;
    [Header("文本内容")]
    public string Character;
    [Header("是否开始打字")]
    public bool isGet;
    [Header("是否完成")]
    public bool isFinished;
    // Use this for initialization
	void Start () {
        if (GetText == null)
        {
            GetText = GetComponent<Text>();
        }
	}
	
	// Update is called once per frame
	void Update () {
        if (isGet)
        {
            StartCoroutine(TypeCharacter());
            isGet = false;
            isFinished = false;
        }
	}

    IEnumerator TypeCharacter()
    {
        
        GetText.text = "";
        for (int i = 0; i < Character.Length; i++)
        {
            GetText.text += Character[i];
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(2f);
        isFinished = true;
    }
}
