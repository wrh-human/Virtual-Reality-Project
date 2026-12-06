using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TypeCtrl : MonoBehaviour {
	public  Text[] GetText;
	public string GetString;
	
	public Animator GetAnimator;

	// Use this for initialization
	void OnEnable() {
        for (int i = 0; i < GetText.Length; i++)
        {
			GetText[i].text = "";

		}
		StartCoroutine(Typing());
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	IEnumerator Typing()
    {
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
		GetAnimator.SetTrigger("Next");
	}
}
