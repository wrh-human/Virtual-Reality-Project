using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FillCtrl : MonoBehaviour {
	public Image GetImage;
    private RayCtrl Rc;
    public GameObject OpenGameObject, ButtonGroup;
    // Use this for initialization
    void Start () {
        Rc = GameObject.Find("PvrController1").GetComponent<RayCtrl>();
        ButtonGroup = GameObject.Find("按钮组");

    }
	
	// Update is called once per frame
	void Update () {
        if (Rc.HitName == transform.name)
        {
            GetImage.fillAmount += Time.deltaTime * 0.3f;
        }
        else
        {
            
            GetImage.fillAmount = 0;
        }

        
        if(GetImage.fillAmount == 1)
        {
            GetImage.fillAmount = 0;
            OpenGameObject.SetActive(true);
            ButtonGroup.SetActive(false);
        }
	}
}
