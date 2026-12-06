using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tset_RayUi : MonoBehaviour {
    [Header("射线起始点")]
    public Transform StartPoint;
    [Header("射线瞄准目标点")]
    public Transform dot;
    [Header("射线材质球")]
    public Material GetMaterial;

    //绘制射线的组件
    private LineRenderer line;
    //定义碰撞信息
    private RaycastHit hit = new RaycastHit();

    public static Tset_RayUi Instanct;
    private void Awake()
    {
        Instanct = this;
    }
    // Use this for initialization
    void Start () {
        line = GetComponent<LineRenderer>();
        line.material = GetMaterial;
        dot.transform.gameObject.SetActive(true);

	}
	
	// Update is called once per frame
	void Update () {
        //定义射线
        Ray ray = new Ray() { origin = StartPoint.position, direction = StartPoint.forward };
        //给出射线起点
        line.SetPosition(0, ray.origin);


        if(Physics.Raycast(ray,out hit))
        {
            Debug.Log(hit.transform.name);
            //Debug.DrawLine(ray.origin, hit.point, Color.green);
            GetMaterial.color = Color.green;
            dot.position = hit.point;
            line.SetPosition(1, dot.position);
        }

        else
        {
            GetMaterial.color = Color.red;   
            dot.position = ray.origin + ray.direction * 2;
            line.SetPosition(1, dot.position);
        } 


    }
}
